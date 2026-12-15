@echo off
setlocal
 title PUBLICAR NEXUS v2.0
 echo ==========================================
 echo       PUBLICAR NEXUS v2.0 - WINDOWS x64
 echo ==========================================
 dotnet --version
 if errorlevel 1 (
   echo No se encontro .NET SDK. Instala .NET 8 SDK y vuelve a ejecutar.
   pause
   exit /b 1
 )
 dotnet restore
 if errorlevel 1 goto error
 dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true
 if errorlevel 1 goto error
 echo.
 echo Publicacion completada:
 echo bin\Release\net8.0\win-x64\publish\NEXUS.exe
 pause
 exit /b 0
:error
 echo.
 echo Ocurrio un error durante la publicacion.
 pause
 exit /b 1
