@echo off
setlocal

set "APP_DIR=%~dp0"
set "APP_URL=http://localhost:5095"

cd /d "%APP_DIR%"

start "ControleFinanceiroMEI - Servidor" /min dotnet run --project ControleFinanceiroMEI.csproj --urls %APP_URL%

timeout /t 5 /nobreak >nul
start "" "%APP_URL%"

endlocal
