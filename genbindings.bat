@echo off
mkdir Bindgen
dotnet run --project QGLBindingsGen --configuration Release
dotnet build QuickGL
dotnet test
echo.
pause