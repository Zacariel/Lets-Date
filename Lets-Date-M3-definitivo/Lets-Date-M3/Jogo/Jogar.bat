@echo off
rem Abre o Let's Date! (de dois cliques neste arquivo)
chcp 65001 >nul
cd /d "%~dp0"
title Let's Date!
where dotnet >nul 2>nul
if errorlevel 1 (
  echo Para jogar, e preciso instalar o ".NET Runtime" (versao 9 ou mais nova^).
  echo Vou abrir a pagina de download. Depois de instalar, abra o Jogar.bat de novo.
  start "" "https://dotnet.microsoft.com/download/dotnet/9.0"
  pause
  exit /b 1
)
dotnet LetsDate.dll
echo.
pause
