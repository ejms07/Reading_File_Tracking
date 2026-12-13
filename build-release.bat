@echo off
echo ========================================
echo Reading File Tracker - Build Script
echo ========================================
echo.

REM Clean previous builds
echo [1/3] Cleaning previous builds...
dotnet clean -c Release
if %errorlevel% neq 0 (
    echo ERROR: Clean failed!
    pause
    exit /b %errorlevel%
)
echo.

REM Restore dependencies
echo [2/3] Restoring dependencies...
dotnet restore
if %errorlevel% neq 0 (
    echo ERROR: Restore failed!
  pause
    exit /b %errorlevel%
)
echo.

REM Publish the application
echo [3/3] Publishing application...
dotnet publish -c Release -r win-x64 --self-contained true
if %errorlevel% neq 0 (
    echo ERROR: Publish failed!
    pause
    exit /b %errorlevel%
)
echo.

echo ========================================
echo BUILD SUCCESSFUL!
echo ========================================
echo.
echo Output location:
echo bin\Release\net8.0-windows\win-x64\publish\
echo.
echo The standalone executable is ready for distribution!
echo.

REM Open the publish folder
explorer bin\Release\net8.0-windows\win-x64\publish\

pause
