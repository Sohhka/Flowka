using System.Text.Json;
using Flowka.Core.Models;
using Flowka.Core.Services.Interfaces;
using Flowka.Data.Context;

namespace Flowka.App.Services;

/// <summary>
/// Service pour gerer les images attachees
/// </summary>
public class ImageService : IImageService
{
    private readonly FlowkaDatabase _database;
    private readonly string _imagesDirectory;

    public ImageService(FlowkaDatabase database)
    {
        _database = database;
        _imagesDirectory = Path.Combine(FileSystem.AppDataDirectory, "Images");

        // Creer le dossier images s'il n'existe pas
        if (!Directory.Exists(_imagesDirectory))
        {
            Directory.CreateDirectory(_imagesDirectory);
        }
    }

    public async Task<ImageAttachment?> PickAndSaveImageAsync()
    {
        try
        {
            var result = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Selectionner une image",
                FileTypes = FilePickerFileType.Images
            });

            if (result == null)
                return null;

            return await SaveImageAsync(result);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error picking image: {ex.Message}");
            return null;
        }
    }

    public async Task<IEnumerable<ImageAttachment>> PickAndSaveMultipleImagesAsync()
    {
        try
        {
            var results = await FilePicker.Default.PickMultipleAsync(new PickOptions
            {
                PickerTitle = "Selectionner des images",
                FileTypes = FilePickerFileType.Images
            });

            if (results == null || !results.Any())
                return Enumerable.Empty<ImageAttachment>();

            var images = new List<ImageAttachment>();
            foreach (var result in results)
            {
                var image = await SaveImageAsync(result);
                if (image != null)
                {
                    images.Add(image);
                }
            }

            return images;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error picking images: {ex.Message}");
            return Enumerable.Empty<ImageAttachment>();
        }
    }

    private async Task<ImageAttachment?> SaveImageAsync(FileResult fileResult)
    {
        try
        {
            var imageId = Guid.NewGuid().ToString();
            var extension = Path.GetExtension(fileResult.FileName);
            var newFileName = $"{imageId}{extension}";
            var destinationPath = Path.Combine(_imagesDirectory, newFileName);

            // Copier le fichier vers le stockage de l'application
            using (var sourceStream = await fileResult.OpenReadAsync())
            using (var destinationStream = File.Create(destinationPath))
            {
                await sourceStream.CopyToAsync(destinationStream);
            }

            // Obtenir les informations sur le fichier
            var fileInfo = new FileInfo(destinationPath);

            var attachment = new ImageAttachment
            {
                Id = imageId,
                FileName = fileResult.FileName,
                FilePath = destinationPath,
                FileSize = fileInfo.Length,
                MimeType = GetMimeType(extension)
            };

            // Sauvegarder dans la base de donnees
            var entity = MapToEntity(attachment);
            await _database.Database.InsertAsync(entity);

            return attachment;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error saving image: {ex.Message}");
            return null;
        }
    }

    public async Task<ImageAttachment?> GetImageAsync(string imageId)
    {
        var entity = await _database.Database.Table<ImageAttachmentEntity>()
            .FirstOrDefaultAsync(i => i.Id == imageId && !i.IsDeleted);

        return entity != null ? MapToModel(entity) : null;
    }

    public async Task<IEnumerable<ImageAttachment>> GetImagesForNoteAsync(string noteId)
    {
        var entities = await _database.Database.Table<ImageAttachmentEntity>()
            .Where(i => i.ParentNoteId == noteId && !i.IsDeleted)
            .OrderBy(i => i.OrderIndex)
            .ToListAsync();

        return entities.Select(MapToModel);
    }

    public async Task<IEnumerable<ImageAttachment>> GetImagesForTaskAsync(string taskId)
    {
        var entities = await _database.Database.Table<ImageAttachmentEntity>()
            .Where(i => i.ParentTaskId == taskId && !i.IsDeleted)
            .OrderBy(i => i.OrderIndex)
            .ToListAsync();

        return entities.Select(MapToModel);
    }

    public async Task DeleteImageAsync(string imageId)
    {
        var entity = await _database.Database.Table<ImageAttachmentEntity>()
            .FirstOrDefaultAsync(i => i.Id == imageId);

        if (entity != null)
        {
            // Supprimer le fichier physique
            if (File.Exists(entity.FilePath))
            {
                try
                {
                    File.Delete(entity.FilePath);
                }
                catch { /* Ignorer les erreurs de suppression */ }
            }

            // Supprimer la miniature si elle existe
            if (!string.IsNullOrEmpty(entity.ThumbnailPath) && File.Exists(entity.ThumbnailPath))
            {
                try
                {
                    File.Delete(entity.ThumbnailPath);
                }
                catch { /* Ignorer les erreurs de suppression */ }
            }

            // Soft delete dans la base de donnees
            entity.IsDeleted = true;
            entity.DeletedAt = DateTime.UtcNow;
            entity.UpdatedAt = DateTime.UtcNow;
            await _database.Database.UpdateAsync(entity);
        }
    }

    public async Task AttachImageToNoteAsync(string imageId, string noteId)
    {
        var entity = await _database.Database.Table<ImageAttachmentEntity>()
            .FirstOrDefaultAsync(i => i.Id == imageId);

        if (entity != null)
        {
            entity.ParentNoteId = noteId;
            entity.UpdatedAt = DateTime.UtcNow;
            await _database.Database.UpdateAsync(entity);
        }
    }

    public async Task AttachImageToTaskAsync(string imageId, string taskId)
    {
        var entity = await _database.Database.Table<ImageAttachmentEntity>()
            .FirstOrDefaultAsync(i => i.Id == imageId);

        if (entity != null)
        {
            entity.ParentTaskId = taskId;
            entity.UpdatedAt = DateTime.UtcNow;
            await _database.Database.UpdateAsync(entity);
        }
    }

    public async Task DetachImageFromNoteAsync(string imageId, string noteId)
    {
        var entity = await _database.Database.Table<ImageAttachmentEntity>()
            .FirstOrDefaultAsync(i => i.Id == imageId && i.ParentNoteId == noteId);

        if (entity != null)
        {
            entity.ParentNoteId = null;
            entity.UpdatedAt = DateTime.UtcNow;
            await _database.Database.UpdateAsync(entity);
        }
    }

    public async Task DetachImageFromTaskAsync(string imageId, string taskId)
    {
        var entity = await _database.Database.Table<ImageAttachmentEntity>()
            .FirstOrDefaultAsync(i => i.Id == imageId && i.ParentTaskId == taskId);

        if (entity != null)
        {
            entity.ParentTaskId = null;
            entity.UpdatedAt = DateTime.UtcNow;
            await _database.Database.UpdateAsync(entity);
        }
    }

    #region Helpers

    private static string GetMimeType(string extension)
    {
        return extension.ToLowerInvariant() switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".gif" => "image/gif",
            ".webp" => "image/webp",
            ".bmp" => "image/bmp",
            _ => "image/jpeg"
        };
    }

    private static ImageAttachment MapToModel(ImageAttachmentEntity entity)
    {
        return new ImageAttachment
        {
            Id = entity.Id,
            FileName = entity.FileName,
            FilePath = entity.FilePath,
            ThumbnailPath = entity.ThumbnailPath,
            FileSize = entity.FileSize,
            Width = entity.Width,
            Height = entity.Height,
            MimeType = entity.MimeType,
            Caption = entity.Caption,
            ParentNoteId = entity.ParentNoteId,
            ParentTaskId = entity.ParentTaskId,
            OrderIndex = entity.OrderIndex,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt,
            IsDeleted = entity.IsDeleted,
            DeletedAt = entity.DeletedAt
        };
    }

    private static ImageAttachmentEntity MapToEntity(ImageAttachment model)
    {
        return new ImageAttachmentEntity
        {
            Id = model.Id,
            FileName = model.FileName,
            FilePath = model.FilePath,
            ThumbnailPath = model.ThumbnailPath,
            FileSize = model.FileSize,
            Width = model.Width,
            Height = model.Height,
            MimeType = model.MimeType,
            Caption = model.Caption,
            ParentNoteId = model.ParentNoteId,
            ParentTaskId = model.ParentTaskId,
            OrderIndex = model.OrderIndex,
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt,
            IsDeleted = model.IsDeleted,
            DeletedAt = model.DeletedAt
        };
    }

    #endregion
}
