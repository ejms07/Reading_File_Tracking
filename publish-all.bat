@echo off
echo ========================================
echo Reading File Tracker - Multi-Platform Publisher
echo ========================================
echo.
echo This will build for all Windows platforms:
echo   - x64 (64-bit)
echo   - x86 (32-bit)
echo   - ARM64 (ARM processors)
echo.
pause

echo.
echo [1/3] Publishing for x64 (64-bit Windows)...
echo ========================================
dotnet publish -c Release -r win-x64 --self-contained true -o publish\win-x64
if %ERRORLEVEL% NEQ 0 (
    echo ERROR: x64 build failed!
    pause
    exit /b 1
)

echo.
echo [2/3] Publishing for x86 (32-bit Windows)...
echo ========================================
dotnet publish -c Release -r win-x86 --self-contained true -o publish\win-x86
if %ERRORLEVEL% NEQ 0 (
    echo ERROR: x86 build failed!
    pause
    exit /b 1
)

echo.
echo [3/3] Publishing for ARM64 (ARM Windows)...
echo ========================================
dotnet publish -c Release -r win-arm64 --self-contained true -o publish\win-arm64
if %ERRORLEVEL% NEQ 0 (
    echo ERROR: ARM64 build failed!
    pause
    exit /b 1
)

echo.
echo ========================================
echo Publishing COMPLETE!
echo ========================================
echo.
echo Output folders:
dir /b publish
echo.
echo Files created:
echo   publish\win-x64\Reading_File_Tracking.exe
echo   publish\win-x86\Reading_File_Tracking.exe
echo   publish\win-arm64\Reading_File_Tracking.exe
echo.
echo All versions ready for distribution!
echo.
pause
