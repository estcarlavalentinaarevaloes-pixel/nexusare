# NEXUS v2.0 — La anomalía perdida

**Tipo de aplicación:** videojuego de consola  
**Lenguaje:** C#  
**Plataforma:** .NET 8  
**Año narrativo:** 2297

## 1. Descripción

NEXUS es una aplicación de exploración y supervivencia en la que el jugador se identifica como cadete, ingresa a una realidad desconocida, explora zonas, recoge objetos, administra su inventario, afronta encuentros y debe regresar al punto de extracción con vida.

La versión 2.0 conserva los módulos anteriores del proyecto (Misión 01, comunicación TCP/IP, mapas y expedición doble) e incorpora una nueva experiencia jugable para la Misión 02: **La anomalía perdida**.

## 2. Cómo ejecutar

### Desde Visual Studio
1. Extraer el archivo ZIP.
2. Abrir `NEXUS.csproj` en Visual Studio 2022 o posterior.
3. Comprobar que está instalado el SDK de .NET 8.
4. Seleccionar `Release` o `Debug` y ejecutar con `Ctrl + F5`.

### Desde terminal
En la carpeta que contiene `NEXUS.csproj`:

```powershell
dotnet restore
dotnet run
```

### Generar el ejecutable de Windows
En Windows, con .NET 8 SDK instalado, ejecutar `PUBLICAR_NEXUS_WINDOWS.bat`. El archivo crea una publicación autocontenida para Windows x64 en:

`bin\Release\net8.0\win-x64\publish\NEXUS.exe`

También se puede ejecutar:

```powershell
dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true
```

La publicación autocontenida no necesita que el equipo de destino tenga instalado .NET. El ejecutable se genera al ejecutar el proceso de publicación en Windows.

## 3. Menú principal

- **1. Misión 01:** registra la identidad del cadete y confirma el protocolo de inmersión.
- **2. Misión 02:** inicia la misión de exploración, inventario, encuentros y extracción.
- **3. IRIS TCP/IP:** permite iniciar una instancia como servidor y otra como cliente.
- **4. Mapas de realidades:** conserva los mapas explorables, el movimiento, el escaneo y los enemigos zombie de la versión anterior.
- **5. Expedición doble:** demuestra el funcionamiento de dos objetos Cadete independientes.
- **0. Cerrar sistema:** termina la aplicación de forma controlada.

## 4. Misión 02: La anomalía perdida

### Objetivo
1. Identificarse como cadete (se reutiliza el cadete de Misión 01 si fue registrado; de lo contrario se crea uno por defecto).
2. Ingresar y explorar diferentes zonas.
3. Encontrar el núcleo energético en la Zona de anomalía.
4. Sobrevivir al encuentro con una entidad.
5. Regresar a la Base de extracción y ejecutar `EXTRAER`.
6. Recibir la recompensa de **100 XP** y **1 Módulo desconocido**.

### Zonas
| Número | Zona | Uso |
|---|---|---|
| 1 | Base de extracción | Punto de inicio y final de la misión. |
| 2 | Distrito de ruinas | Zona explorable con recursos y posibles entidades. |
| 3 | Laboratorio sellado | Puede aparecer un robot centinela. |
| 4 | Zona de anomalía | Permite localizar el núcleo energético. |

### Comandos
| Comando | Función |
|---|---|
| `AYUDA` | Muestra los comandos disponibles. |
| `MOVER 1` a `MOVER 4` | Cambia de zona. |
| `EXPLORAR` | Consume 5 puntos de energía y genera un evento. |
| `INVENTARIO` | Consulta los objetos disponibles. |
| `USAR [objeto]` | Utiliza una célula o activa un escudo; el analizador no se consume. |
| `ELIMINAR [objeto]` | Elimina un objeto del inventario si existe. |
| `ANALIZAR` | Analiza la anomalía o estudia una entidad. |
| `ATACAR` | Ataca a un enemigo activo y consume un módulo de ataque. |
| `ESCAPAR` | Permite retirarse de un encuentro y sobrevivir a él. |
| `ESTADO` | Muestra vida, energía, estabilidad, zona, objetivos y XP. |
| `EXTRAER` | Intenta completar la misión desde la base. |
| `VOLVER` | Regresa al menú principal. |

Para usar objetos con espacios en el nombre, se escribe el nombre completo. Ejemplo: `USAR Célula de energía`.

### Eventos posibles
- Anomalía detectada y recuperación del núcleo.
- Objeto encontrado y añadido al inventario.
- Entidad detectada.
- Sistema dañado y pérdida de estabilidad.
- Información recuperada.
- Descarga que drena energía del traje.
- Exploración sin hallazgos.

### Entidades
- **Robot:** aparece como robot centinela en el laboratorio y activa su sistema defensivo. Puede ser neutralizado mediante `ANALIZAR` si se dispone del analizador.
- **Enemigo:** entidad hostil que puede ser atacada con módulos de ataque o evitada mediante `ESCAPAR`.

### Inventario
Se implementan operaciones para agregar, consultar, utilizar y eliminar objetos. Incluye células de energía, escudos, módulos de ataque, analizadores y el núcleo energético de la misión. El sistema valida la existencia y cantidad antes de consumir un objeto.

## 5. Validaciones y control de errores

- Las opciones y comandos desconocidos muestran un mensaje y permiten continuar.
- No se permite mover a una zona con un número fuera del rango 1–4.
- No se puede usar o eliminar un objeto que no está en el inventario.
- No se puede atacar si no existe un enemigo activo.
- No se puede analizar una entidad sin analizador.
- No se puede extraer desde una zona distinta a la base.
- La extracción se bloquea si falta el núcleo, si no se ha sobrevivido a un encuentro o si el cadete no tiene vida.
- La energía, la vida y la estabilidad se mantienen dentro de sus límites.

## 6. Clases principales y POO

- `Cadete`: identidad y estado del jugador; encapsula energía y estabilidad.
- `SistemaSupervivencia`: coordina la misión 2, sus zonas, eventos, objetivos, combates y recompensas.
- `Entidad`: representa robots y enemigos mediante un tipo y puntos de vida.
- `Inventario`: administra una colección de objetos con operaciones controladas.
- `ObjetoInventario`: representa nombre, tipo, cantidad y valor de cada objeto.
- `NexusApp`: presenta el menú y coordina los módulos.
- `SistemaMapas` y `RealidadMapa`: conservan la exploración de mapas de la versión anterior.
- `Zombie`: representa enemigos de los mapas heredados.

Se aplican clases y objetos, constructores, encapsulamiento mediante propiedades privadas o de solo lectura, colecciones, métodos, enumeraciones, condicionales, ciclos, validación de entradas y relaciones entre objetos.

## 7. Prueba rápida sugerida

1. Iniciar NEXUS y seleccionar `2`.
2. Escribir `ESTADO` e `INVENTARIO`.
3. Escribir `MOVER 4` y repetir `EXPLORAR` hasta encontrar el núcleo.
4. Visitar `MOVER 3` y explorar hasta encontrar el robot; probar `ANALIZAR`.
5. Si aparece un enemigo, probar `ANALIZAR`, `ATACAR` o `ESCAPAR`.
6. Volver con `MOVER 1` y escribir `EXTRAER`.
7. Probar también `USAR objeto inexistente`, `ATACAR` sin enemigo y `MOVER 9` para comprobar las validaciones.

Los eventos son aleatorios, por lo que puede ser necesario explorar varias veces para obtener un objeto, una entidad o el núcleo.

## 8. Estructura del proyecto

```text
NEXUS/
├── NEXUS.csproj
├── Program.cs
├── NexusApp.cs
├── Cadete.cs
├── Mision01.cs
├── SistemaMision02.cs
├── SistemaSupervivencia.cs
├── Entidad e inventario (incluidos en SistemaSupervivencia.cs)
├── RegistroEscaneo.cs
├── SistemaMapas.cs
├── RealidadMapa.cs
├── Zombie.cs
├── NexusClient.cs
├── NexusServer.cs
├── ProtocoloExpedicion.cs
├── PUBLICAR_NEXUS_WINDOWS.bat
└── README.md
```

## 9. Nota sobre la entrega ejecutable

El código fuente y el script de publicación están incluidos. Para entregar `NEXUS.exe`, debe ejecutarse el archivo BAT en un equipo Windows con .NET 8 SDK. En el entorno donde se preparó esta actualización no está instalado `dotnet`, por lo que no fue posible compilar ni verificar aquí el binario final. No se incluye un ejecutable ficticio o sin probar.
