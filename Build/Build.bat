@echo off
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0Build.ps1"
if errorlevel 1 (
  echo.
  echo Build failed. Copy the error text and send it to ChatGPT.
)
pause
