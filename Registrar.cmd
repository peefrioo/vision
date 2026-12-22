@echo off
cd /d "%~dp0"
powershell.exe -NoProfile -Command "$ErrorActionPreference='Stop'; Add-AppxPackage -Register (Resolve-Path '.\App\AppxManifest.xml').Path; Write-Host 'Abra Vision pelo menu Iniciar.'"
pause
