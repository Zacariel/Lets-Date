@echo off
rem Abre o Let's Date! (de dois cliques neste arquivo)
chcp 65001 >nul
title Let's Date!
if not exist "%~dp0Lets-Date-M3\Jogo\LetsDate.dll" (
  echo Nao achei o jogo. Este arquivo precisa ficar na mesma pasta que a pasta Lets-Date-M3.
  pause
  exit /b 1
)
cd /d "%~dp0Lets-Date-M3\Jogo"
where dotnet >nul 2>nul
if errorlevel 1 (
  echo Para jogar, e preciso instalar o ".NET Runtime" (versao 9 ou mais nova^).
  echo Vou abrir a pagina de download. Depois de instalar, abra o Jogar.bat de novo.
  start "" "https://dotnet.microsoft.com/download/dotnet/9.0"
  pause
  exit /b 1
)
rem Os dados do jogo ficam em src\JogoTextual\Dados; copia os mais novos antes de abrir
if exist "..\src\JogoTextual\Dados\npcs.json" (
  if not exist "Dados" mkdir "Dados"
  copy /Y "..\src\JogoTextual\Dados\*.json" "Dados\" >nul
)
if not exist "Dados\npcs.json" (
  echo Nao achei os dados do jogo.
  echo Baixe o projeto inteiro (Code ^> Download ZIP^) e abra o Jogar.bat de dentro dele.
  pause
  exit /b 1
)
dotnet LetsDate.dll
echo.
pause
