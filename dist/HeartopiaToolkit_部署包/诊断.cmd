@echo off
chcp 65001 >nul
cd /d "%~dp0"
echo.
echo   HeartopiaToolkit diagnostic collector
echo   Collects MelonLoader logs and file checks into one text file.
echo.
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0diagnose.ps1" %*
echo.
pause
