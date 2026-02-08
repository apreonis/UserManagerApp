@echo off
cd /d "%~dp0"
echo Запуск User Management App...
dotnet run --urls "http://0.0.0.0:5031"
pause