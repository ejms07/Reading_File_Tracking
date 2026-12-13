# Reading File Tracker - Build and Publish Script
# This script builds a self-contained executable for distribution

param(
    [Parameter(Mandatory=$false)]
    [ValidateSet('win-x64', 'win-x86', 'win-arm64')]
    [string]$Runtime = 'win-x64',
    
    [Parameter(Mandatory=$false)]
    [switch]$FrameworkDependent
)

$ErrorActionPreference = "Stop"

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Reading File Tracker - Build Script" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Configuration
$projectName = "Reading_File_Tracking"
$configuration = "Release"
$outputPath = "bin\$configuration\net8.0-windows\$Runtime\publish"

Write-Host "Configuration:" -ForegroundColor Yellow
Write-Host "  Runtime: $Runtime" -ForegroundColor White
Write-Host "  Self-Contained: $(-not $FrameworkDependent)" -ForegroundColor White
Write-Host "  Output Path: $outputPath" -ForegroundColor White
Write-Host ""

try {
    # Step 1: Clean
    Write-Host "[1/4] Cleaning previous builds..." -ForegroundColor Green
dotnet clean -c $configuration
    if ($LASTEXITCODE -ne 0) { throw "Clean failed" }
    Write-Host "  ? Clean completed" -ForegroundColor Gray
    Write-Host ""

    # Step 2: Restore
    Write-Host "[2/4] Restoring dependencies..." -ForegroundColor Green
    dotnet restore
    if ($LASTEXITCODE -ne 0) { throw "Restore failed" }
    Write-Host "  ? Restore completed" -ForegroundColor Gray
 Write-Host ""

    # Step 3: Build
    Write-Host "[3/4] Building project..." -ForegroundColor Green
    dotnet build -c $configuration --no-restore
    if ($LASTEXITCODE -ne 0) { throw "Build failed" }
Write-Host "  ? Build completed" -ForegroundColor Gray
    Write-Host ""

  # Step 4: Publish
    Write-Host "[4/4] Publishing application..." -ForegroundColor Green
    
    $publishArgs = @(
        'publish',
        '-c', $configuration,
        '-r', $Runtime,
        '--no-build',
        '-p:PublishSingleFile=true'
    )
    
    if (-not $FrameworkDependent) {
        $publishArgs += '--self-contained', 'true'
    } else {
        $publishArgs += '--self-contained', 'false'
    }
    
    & dotnet @publishArgs
 if ($LASTEXITCODE -ne 0) { throw "Publish failed" }
    Write-Host "  ? Publish completed" -ForegroundColor Gray
    Write-Host ""

    # Success message
    Write-Host "========================================" -ForegroundColor Green
    Write-Host "BUILD SUCCESSFUL!" -ForegroundColor Green
    Write-Host "========================================" -ForegroundColor Green
    Write-Host ""
    
Write-Host "Output Details:" -ForegroundColor Yellow
  Write-Host "  Location: $outputPath" -ForegroundColor White
    Write-Host "  Executable: $projectName.exe" -ForegroundColor White
    
    # Get file size
    $exePath = Join-Path $outputPath "$projectName.exe"
    if (Test-Path $exePath) {
  $fileSize = (Get-Item $exePath).Length / 1MB
        Write-Host "  File Size: $([math]::Round($fileSize, 2)) MB" -ForegroundColor White
 }
    Write-Host ""
    
    Write-Host "The standalone executable is ready for distribution!" -ForegroundColor Cyan
    Write-Host ""
    
    # Ask to open folder
  $openFolder = Read-Host "Open the publish folder? (Y/N)"
    if ($openFolder -eq 'Y' -or $openFolder -eq 'y') {
        Start-Process explorer.exe -ArgumentList $outputPath
    }
    
} catch {
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Red
    Write-Host "BUILD FAILED!" -ForegroundColor Red
    Write-Host "========================================" -ForegroundColor Red
    Write-Host ""
    Write-Host "Error: $_" -ForegroundColor Red
    Write-Host ""
    exit 1
}

Write-Host "Press any key to continue..."
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
