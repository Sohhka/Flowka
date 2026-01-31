using System.Text.Json;
using Flowka.Core.Services.Interfaces;

namespace Flowka.App.Services;

/// <summary>
/// Service de gestion des paramètres utilisateur via Preferences
/// </summary>
public class SettingsService : ISettingsService
{
    public T? Get<T>(string key, T? defaultValue = default)
    {
        try
        {
            if (typeof(T) == typeof(string))
            {
                var value = Preferences.Get(key, defaultValue as string);
                return (T?)(object?)value;
            }

            if (typeof(T) == typeof(int))
            {
                var value = Preferences.Get(key, defaultValue is int intDefault ? intDefault : 0);
                return (T)(object)value;
            }

            if (typeof(T) == typeof(bool))
            {
                var value = Preferences.Get(key, defaultValue is bool boolDefault && boolDefault);
                return (T)(object)value;
            }

            if (typeof(T) == typeof(double))
            {
                var value = Preferences.Get(key, defaultValue is double doubleDefault ? doubleDefault : 0.0);
                return (T)(object)value;
            }

            if (typeof(T) == typeof(DateTime))
            {
                var value = Preferences.Get(key, defaultValue is DateTime dateDefault ? dateDefault : DateTime.MinValue);
                return (T)(object)value;
            }

            // Pour les types complexes, utiliser JSON
            var json = Preferences.Get(key, string.Empty);
            if (string.IsNullOrEmpty(json))
                return defaultValue;

            return JsonSerializer.Deserialize<T>(json);
        }
        catch
        {
            return defaultValue;
        }
    }

    public Task SetAsync<T>(string key, T value)
    {
        if (value == null)
        {
            Preferences.Remove(key);
            return Task.CompletedTask;
        }

        if (typeof(T) == typeof(string))
        {
            Preferences.Set(key, value as string);
        }
        else if (typeof(T) == typeof(int))
        {
            Preferences.Set(key, (int)(object)value);
        }
        else if (typeof(T) == typeof(bool))
        {
            Preferences.Set(key, (bool)(object)value);
        }
        else if (typeof(T) == typeof(double))
        {
            Preferences.Set(key, (double)(object)value);
        }
        else if (typeof(T) == typeof(DateTime))
        {
            Preferences.Set(key, (DateTime)(object)value);
        }
        else
        {
            // Pour les types complexes, utiliser JSON
            var json = JsonSerializer.Serialize(value);
            Preferences.Set(key, json);
        }

        return Task.CompletedTask;
    }

    public Task<bool> ContainsKeyAsync(string key)
    {
        return Task.FromResult(Preferences.ContainsKey(key));
    }

    public Task RemoveAsync(string key)
    {
        Preferences.Remove(key);
        return Task.CompletedTask;
    }

    public Task ClearAsync()
    {
        Preferences.Clear();
        return Task.CompletedTask;
    }
}
