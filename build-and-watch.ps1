# Flowka - Build & Auto-Update Script
# Ce script compile Flowka et surveille les changements pour recompiler automatiquement.
#
# Usage:
#   .\build-and-watch.ps1           -> Build + watch (auto-rebuild on changes)
#   .\build-and-watch.ps1 -BuildOnly -> Build only (no watch)
#
# L'application se lance avec:
#   .\build-and-watch.ps1 -Run       -> Build + lance l'app
#   dotnet run --project src\Flowka.App\Flowka.App.csproj -f net9.0-windows10.0.19041.0

param(
    [switch]$BuildOnly,
    [switch]$Run
)

$ProjectPath = "$PSScriptRoot\src\Flowka.App\Flowka.App.csproj"
$TargetFramework = "net9.0-windows10.0.19041.0"
$WatchPath = "$PSScriptRoot\src"
$Configuration = "Debug"

function Build-Flowka {
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Cyan
    Write-Host " Compilation de Flowka ($Configuration)..." -ForegroundColor Cyan
    Write-Host "========================================" -ForegroundColor Cyan
    Write-Host ""

    $buildStart = Get-Date

    dotnet build $ProjectPath `
        -f $TargetFramework `
        -c $Configuration `
        --nologo

    $buildEnd = Get-Date
    $duration = ($buildEnd - $buildStart).TotalSeconds

    if ($LASTEXITCODE -eq 0) {
        $binDir = "$PSScriptRoot\src\Flowka.App\bin\$Configuration\$TargetFramework\win10-x64"
        $exePath = Join-Path $binDir "Flowka.App.exe"
        if (Test-Path $exePath) {
            $size = [math]::Round((Get-Item $exePath).Length / 1MB, 1)
            Write-Host ""
            Write-Host " BUILD OK ($([math]::Round($duration, 1))s)" -ForegroundColor Green
            Write-Host " -> $exePath ($size MB)" -ForegroundColor Green
        } else {
            Write-Host ""
            Write-Host " BUILD OK ($([math]::Round($duration, 1))s)" -ForegroundColor Green
        }
    } else {
        Write-Host ""
        Write-Host " BUILD ECHOUE" -ForegroundColor Red
    }

    Write-Host ""
    return $LASTEXITCODE -eq 0
}

function Run-Flowka {
    $binDir = "$PSScriptRoot\src\Flowka.App\bin\$Configuration\$TargetFramework\win10-x64"
    $exePath = Join-Path $binDir "Flowka.App.exe"

    if (Test-Path $exePath) {
        Write-Host " Lancement de Flowka..." -ForegroundColor Cyan
        & $exePath
    } else {
        Write-Host " Exe introuvable, lancement via dotnet run..." -ForegroundColor Yellow
        dotnet run --project $ProjectPath -f $TargetFramework -c $Configuration --no-build
    }
}

# Initial build
$success = Build-Flowka

if ($Run -and $success) {
    Run-Flowka
    exit
}

if ($BuildOnly) {
    if ($success) {
        $binDir = "$PSScriptRoot\src\Flowka.App\bin\$Configuration\$TargetFramework\win10-x64"
        Write-Host "Flowka est compile. Lancez-le avec:" -ForegroundColor Green
        Write-Host "  .\build-and-watch.ps1 -Run" -ForegroundColor Yellow
        Write-Host ""
        Write-Host "Ou directement:" -ForegroundColor Green
        Write-Host "  $binDir\Flowka.App.exe" -ForegroundColor Yellow
    }
    exit
}

if (-not $success) {
    Write-Host "La compilation initiale a echoue. Correction necessaire avant de lancer le watch." -ForegroundColor Yellow
}

# Watch mode
Write-Host "========================================" -ForegroundColor Magenta
Write-Host " MODE WATCH ACTIF" -ForegroundColor Magenta
Write-Host " Surveillance de: $WatchPath" -ForegroundColor Magenta
Write-Host " Extensions: .cs, .xaml, .csproj" -ForegroundColor Magenta
Write-Host " Appuyez sur Ctrl+C pour arreter" -ForegroundColor Magenta
Write-Host "========================================" -ForegroundColor Magenta
Write-Host ""

$watcher = New-Object System.IO.FileSystemWatcher
$watcher.Path = $WatchPath
$watcher.IncludeSubdirectories = $true
$watcher.EnableRaisingEvents = $true
$watcher.NotifyFilter = [System.IO.NotifyFilters]::LastWrite -bor [System.IO.NotifyFilters]::FileName

# Debounce: attendre 2s apres le dernier changement avant de rebuild
$lastChange = [DateTime]::MinValue
$debounceMs = 2000

try {
    while ($true) {
        $result = $watcher.WaitForChanged([System.IO.WatcherChangeTypes]::Changed -bor [System.IO.WatcherChangeTypes]::Created -bor [System.IO.WatcherChangeTypes]::Renamed, 1000)

        if (-not $result.TimedOut) {
            $ext = [System.IO.Path]::GetExtension($result.Name)
            if ($ext -in @('.cs', '.xaml', '.csproj', '.resx')) {
                $now = [DateTime]::Now
                if (($now - $lastChange).TotalMilliseconds -gt $debounceMs) {
                    $lastChange = $now
                    Write-Host "[$(Get-Date -Format 'HH:mm:ss')] Changement detecte: $($result.Name)" -ForegroundColor Yellow
                    Start-Sleep -Seconds 2  # debounce
                    Build-Flowka | Out-Null
                }
            }
        }
    }
} finally {
    $watcher.Dispose()
    Write-Host "Watch arrete." -ForegroundColor Gray
}
