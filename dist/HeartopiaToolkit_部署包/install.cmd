@echo off
chcp 65001 >nul
cd /d "%~dp0"
echo.
echo   HeartopiaToolkit v1.0 installer (MelonLoader 0.7.2 + portable .NET 6)
echo   Close the game and TapTap first. No admin rights required.
echo.
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0deploy.ps1" %*
echo.
pause
