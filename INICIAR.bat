@echo off
cd /d "%~dp0GameGear.Web"
where dotnet >nul 2>nul || (echo Instala el SDK de .NET 8: https://dotnet.microsoft.com/download/dotnet/8.0 & pause & exit /b 1)
set ASPNETCORE_ENVIRONMENT=Development
echo Cuando diga "Now listening", abre http://localhost:50650
start "" cmd /c "timeout /t 20 >nul & start http://localhost:50650"
dotnet run --no-launch-profile --urls http://localhost:50650
pause
