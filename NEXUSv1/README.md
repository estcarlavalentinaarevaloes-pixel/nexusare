# NEXUS v1.0 — Proyecto integrado

Aplicación de consola C# / .NET 8 que reúne los módulos desarrollados durante el Hito 2.

## Menú principal
1. Misión 01 — Protocolo de Inmersión.
2. Misión 02 — Rastro Anómalo.
3. IRIS — Comunicación cliente-servidor TCP/IP.
4. Mapas de realidades.
0. Salida controlada.

## Estructura
- `Program.cs`: menú principal y navegación entre módulos.
- `Mision01.cs`: narrativa, identificación del cadete y decisión inicial.
- `SistemaMision02.cs`: comandos, energía, estabilidad, escaneos y análisis.
- `Cadete.cs`, `RegistroEscaneo.cs`: clases de datos de Misión 02.
- `NexusServer.cs`, `NexusClient.cs`: comunicación TCP/IP entre instancias.
- `RealidadMapa.cs`, `SistemaMapas.cs`: realidades y cartografía basada en matrices.
- `NEXUS.csproj`: proyecto .NET 8.

## Ejecución desde Visual Studio
1. Extraer el ZIP.
2. Abrir `NEXUS.csproj` con Visual Studio 2022 o posterior.
3. Seleccionar configuración `Release`.
4. Ejecutar con Ctrl+F5 o F5.

## Ejecutar desde terminal
Instalar .NET 8 SDK y, dentro de esta carpeta, ejecutar:
```bash
dotnet restore
dotnet run
```

## Crear ejecutable para Windows x64
Con .NET 8 SDK instalado:
```powershell
dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true
```
El ejecutable se genera en:
`bin/Release/net8.0/win-x64/publish/NEXUS.exe`

La publicación self-contained incluye el runtime .NET, por lo que el usuario final no necesita instalar .NET.

## Comunicación IRIS
- Ejecutar una instancia como servidor.
- Ejecutar otra instancia como cliente.
- En el mismo equipo, usar `127.0.0.1`.
- En dos equipos de la misma LAN, usar la IPv4 del equipo servidor y permitir TCP 5050 en el firewall.

## Mapas
Se incluyen IRIS-07, IRIS-12 e IRIS-21. Los mapas utilizan arreglos de realidades, matrices `char[,]`, ciclos anidados, condiciones y cálculo del porcentaje cartografiado.

## Nota de compilación
El código fuente se entrega como proyecto .NET 8. La compilación/publicación debe realizarse con el SDK .NET 8 instalado en Windows o Visual Studio.
