# NEXUS v1.4 — Exploración dinámica y supervivencia

Estudiante: **Carla Valentina Arévalo Escalante**

Aplicación de consola C# / .NET 8 que integra los módulos del proyecto y organiza su funcionamiento mediante clases, objetos, constructores, encapsulamiento y relaciones entre objetos.

## Menú principal
1. Misión 01 — Protocolo de Inmersión.
2. Misión 02 — Rastro Anómalo.
3. IRIS — Comunicación cliente-servidor TCP/IP.
4. Mapas de realidades.
5. IRIS — Protocolo de expedición doble.
0. Salida controlada.

## Arquitectura y responsabilidades
- `Program.cs`: punto de entrada; crea `NexusApp`.
- `NexusApp.cs`: coordina el menú y conecta los módulos.
- `Mision01.cs`: registra al cadete como objeto `Cadete` durante el protocolo inicial.
- `Cadete.cs`: entidad del explorador, con propiedades encapsuladas, constructor validado y métodos para administrar energía, estabilidad y realidad.
- `SistemaMision02.cs`: recibe un objeto `Cadete` por constructor y administra la misión y sus registros.
- `RegistroEscaneo.cs`: representa cada lectura de un sector mediante un objeto inmutable después de su creación.
- `RealidadMapa.cs`: representa una realidad; valida sus datos, protege la matriz y coordina el movimiento de enemigos.
- `Zombie.cs`: entidad enemiga con vida, posición, movimiento y recepción de daño.
- `SistemaMapas.cs`: mantiene una colección de objetos `RealidadMapa` y presenta sus mapas.
- `NexusServer.cs`: objeto servidor TCP que recibe un `SistemaMision02` por constructor.
- `NexusClient.cs`: objeto cliente TCP configurado con IP y puerto.
- `ProtocoloExpedicion.cs`: crea y coordina dos objetos `Cadete` independientes.

## Relaciones entre objetos
- `NexusApp` coordina los módulos principales de NEXUS.
- `Mision01` crea y conserva el objeto `Cadete` registrado.
- `SistemaMision02` tiene una referencia a un `Cadete` y administra una colección de `RegistroEscaneo`.
- `NexusServer` utiliza un `SistemaMision02` para procesar los comandos que llegan por TCP.
- `SistemaMapas` contiene una colección de objetos `RealidadMapa`.
- Cada `RealidadMapa` mantiene una colección de objetos `Zombie`; el mapa controla su movimiento y los combates.
- `ProtocoloExpedicion` trabaja con dos objetos `Cadete` diferentes, cada uno con su propio estado.

## POO aplicada
### Clases y objetos
Las clases definen las entidades y servicios del sistema. Los objetos son instancias concretas creadas durante la ejecución, por ejemplo Ariadna y Kael.

### Atributos y métodos
Los atributos almacenan el estado de cada entidad. Los métodos implementan sus comportamientos, por ejemplo consumir energía, recuperar energía, analizar una anomalía o calcular la cobertura cartográfica.

### Constructores
Los constructores reciben los datos necesarios y validan que los objetos nazcan en un estado coherente. Ejemplos: `Cadete`, `RegistroEscaneo`, `RealidadMapa`, `SistemaMision02`, `NexusServer` y `NexusClient`.

### Encapsulamiento
- `Cadete` usa propiedades con `private set`; los cambios pasan por métodos que mantienen energía y estabilidad entre 0 y 100.
- `SistemaMision02` mantiene privadas sus listas y banderas internas; expone consultas controladas.
- `RealidadMapa` mantiene privada su matriz y permite consultar símbolos mediante `ObtenerSimbolo`.
- `RegistroEscaneo` protege sus datos después de la creación.

## Ejecución desde Visual Studio
1. Extraer el ZIP.
2. Abrir `NEXUS.csproj` con Visual Studio 2022 o posterior.
3. Seleccionar configuración `Release`.
4. Ejecutar con Ctrl+F5 o F5.

## Ejecutar desde terminal
Instalar .NET 8 SDK y, dentro de la carpeta del proyecto, ejecutar:
```bash
dotnet restore
dotnet run
```

## Crear ejecutable para Windows x64
Con .NET 8 SDK instalado:
```powershell
dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true
```
El ejecutable se genera en `bin/Release/net8.0/win-x64/publish/NEXUS.exe`.

## Comunicación IRIS
- Ejecutar una instancia como servidor y otra como cliente.
- En el mismo equipo, usar `127.0.0.1`.
- En dos equipos de la misma LAN, usar la IPv4 del equipo servidor y permitir el puerto TCP elegido en el firewall.

## Mapas
Se incluyen IRIS-07, IRIS-12 e IRIS-21. Cada mapa utiliza una matriz bidimensional de símbolos y calcula su porcentaje cartografiado.

## Versión
NEXUS v1.3 amplía la v1.1: además de encapsular `Cadete`, convierte los módulos principales en objetos coordinados por `NexusApp`, introduce constructores y relaciones explícitas entre servicios y entidades, y protege la matriz de cada realidad.

## Nota de validación
El proyecto requiere .NET 8 SDK para compilar y ejecutar. Antes de la entrega, abrirlo en Visual Studio y comprobar las opciones del menú, especialmente las misiones, mapas, expedición doble y comunicación TCP/IP.


## NEXUS v1.3 — Exploración dinámica de mapas

El módulo de mapas ahora permite explorar cada realidad de forma interactiva:
- Movimiento del explorador con W/A/S/D.
- Marcador `@` para mostrar la posición actual.
- Revelado progresivo de sectores cercanos al moverse (niebla de exploración).
- Escaneo de la casilla actual con E para recibir información contextual.
- Las ruinas (`▓`) bloquean el movimiento.
- La cobertura cartográfica y los sectores descubiertos se actualizan durante la exploración.
- El progreso de cada mapa se conserva mientras la aplicación permanece abierta.

Controles: W/A/S/D mover, E escanear, H ayuda, 0 salir del mapa.


## NEXUS v1.4 — Amenazas zombie en los mapas
Los mapas incorporan enemigos representados por objetos `Zombie`:
- Cada realidad contiene zombies con nombre, vida y coordenadas propias.
- Los zombies permanecen ocultos hasta que el sector se revela.
- Se desplazan hacia el explorador cada dos turnos.
- Si alcanzan al explorador, le restan 15 puntos de vida.
- El control `F` permite atacar a un zombie adyacente e inflige 35 puntos de daño.
- Los zombies derrotados desaparecen del mapa y dejan de perseguir.
- La interfaz muestra vida del explorador y amenazas activas.

Controles del mapa: W/A/S/D mover, E escanear, F atacar, H ayuda, 0 salir.
