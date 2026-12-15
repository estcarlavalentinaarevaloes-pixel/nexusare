# NEXUS — Exploración de realidades

## Propósito
NEXUS es un proyecto de exploración y supervivencia ambientado en el año 2297. El jugador controla a un cadete que investiga realidades desconocidas, administra energía y estabilidad, descubre sectores y afronta amenazas.

Este repositorio documenta dos momentos distintos del proyecto:

- **Base existente (H3):** aplicación de consola desarrollada en C# y .NET 8. Incluye misiones, cadetes, mapas explorables, zombies, escaneos y comunicación TCP/IP.
- **Evolución propuesta:** videojuego de escritorio con interfaz gráfica en Windows Forms y persistencia de partidas en SQL Server. Esta interfaz y la base de datos son una propuesta de diseño; no se afirma que ya estén implementadas en el código H3.

## Funcionalidades que sí existen en la base H3
- Registro del cadete en la Misión 01.
- Misión 02 con escaneo de tres sectores, análisis de anomalía, recuperación de energía y consulta de estado.
- Mapas de realidades con movimiento W/A/S/D, revelado progresivo, escaneo de casilla y porcentaje cartografiado.
- Zombies con vida y posición, persecución por turnos, daño al explorador y ataque con F.
- Comunicación entre instancias mediante cliente y servidor TCP.
- Protocolo de expedición doble con dos objetos `Cadete` independientes.

## Tecnologías de la base actual
- C#.
- .NET 8 (`net8.0`).
- Aplicación de consola.
- Sockets TCP/IP para comunicación entre instancias.

## Tecnologías propuestas para la evolución
- C# con Windows Forms para la interfaz de escritorio.
- SQL Server para guardar perfiles, partidas, progreso, misiones, escaneos e inventario.
- ADO.NET o Entity Framework Core como alternativa de acceso a datos. La decisión y sus motivos se explican en `docs/analisis-tecnico.md`.

## Cómo ejecutar la versión actual
1. Instalar el SDK de .NET 8.
2. Abrir `NEXUS.csproj` en Visual Studio o una terminal en la carpeta del proyecto.
3. Ejecutar `dotnet restore`.
4. Ejecutar `dotnet run`.

En Visual Studio se puede iniciar con F5 o Ctrl+F5. Para la comunicación TCP, ejecutar una instancia como servidor y otra como cliente, configurando IP y puerto compatibles.

## Documentación
- [Diseño del juego y experiencia gráfica futura](docs/diseno-del-juego.md)
- [Arquitectura real de H3](docs/arquitectura-actual.md)
- [Arquitectura propuesta para Windows Forms](docs/arquitectura-propuesta.md)
- [Modelo de datos propuesto para SQL Server](docs/modelo-de-datos-propuesto.md)
- [Análisis técnico, decisiones y fuentes](docs/analisis-tecnico.md)
- [Diagramas y wireframes](docs/evidencias/diagramas-y-wireframes.md)

## Estado y alcance
La documentación distingue expresamente entre lo que ya está en el código y lo que se plantea construir en etapas posteriores. Los diagramas de interfaz son wireframes conceptuales, no capturas de formularios funcionales.
