# Arquitectura actual de NEXUS (base H3)

## 1. Alcance del análisis

Este documento describe el contenido del ZIP de código `NEXUS_v1.4_Zombies` revisado para esta actividad. El proyecto es una aplicación de consola C# con destino `net8.0`. En los archivos revisados no existe una aplicación Windows Forms, formularios `.cs` con diseñador, conexión a SQL Server ni capa de persistencia.

## 2. Tecnologías y punto de entrada

- Lenguaje: C#.
- Plataforma: .NET 8 (`NEXUS.csproj`).
- Tipo de salida: `Exe` de consola.
- Espacio de nombres: `NEXUS`.
- `Program.cs` crea la aplicación y ejecuta `NexusApp.EjecutarAsync()`.

## 3. Clases y responsabilidades reales

| Archivo / clase | Responsabilidad comprobable |
|---|---|
| `Program.cs` | Punto de entrada que inicia `NexusApp`. |
| `NexusApp.cs` | Coordina el menú principal y deriva a misión 01, misión 02, comunicación, mapas y expedición doble. Maneja excepciones generales en el bucle principal. |
| `Cadete.cs` | Entidad del jugador. Guarda nombre, edad, realidad asignada, energía y estabilidad. Valida constructor, consumo y recuperación de energía, modificación de estabilidad y asignación de realidad. |
| `Mision01.cs` | Solicita el nombre del cadete, crea un objeto `Cadete` y presenta confirmación o diagnóstico del protocolo de inmersión. |
| `SistemaMision02.cs` | Mantiene una referencia a `Cadete`, administra tres sectores definidos, procesa comandos, crea `RegistroEscaneo`, controla análisis, recuperación y aborto. |
| `RegistroEscaneo.cs` | Registra número, sector, lectura y fecha de un escaneo. |
| `SistemaMapas.cs` | Construye y administra la colección de realidades disponibles; permite seleccionar y explorar mapas. |
| `RealidadMapa.cs` | Representa el territorio con una matriz de caracteres; mantiene posición del explorador, sectores explorados, vida, turnos y zombies. Gestiona movimiento, escaneo, cartografía y avance de enemigos. |
| `Zombie.cs` | Entidad enemiga con nombre, vida y coordenadas; puede recibir daño y moverse. |
| `NexusServer.cs` | Servidor TCP que recibe comandos y los procesa mediante una instancia de `SistemaMision02`. |
| `NexusClient.cs` | Cliente TCP configurado con IP y puerto para enviar/recibir comunicación. |
| `ProtocoloExpedicion.cs` | Crea dos cadetes independientes y ejecuta un protocolo comparativo de expedición. |

## 4. Relaciones entre clases

```mermaid
classDiagram
    class Program
    class NexusApp
    class Mision01
    class Cadete
    class SistemaMision02
    class RegistroEscaneo
    class SistemaMapas
    class RealidadMapa
    class Zombie
    class NexusServer
    class NexusClient
    class ProtocoloExpedicion

    Program --> NexusApp : inicia
    NexusApp --> Mision01
    NexusApp --> SistemaMapas
    NexusApp --> ProtocoloExpedicion
    Mision01 --> Cadete : crea y conserva
    NexusApp --> SistemaMision02 : crea para Misión 02
    SistemaMision02 --> Cadete : administra estado
    SistemaMision02 o-- RegistroEscaneo : registra varios
    SistemaMapas o-- RealidadMapa : contiene
    RealidadMapa o-- Zombie : administra
    NexusServer --> SistemaMision02 : procesa comandos
    NexusApp --> NexusClient : coordina conexión
    ProtocoloExpedicion --> Cadete : crea dos instancias
```

## 5. Flujo funcional actual

### Misión 01
- El jugador introduce un nombre.
- `Mision01` crea un `Cadete` con valores iniciales y realidad asignada.
- El jugador confirma el protocolo o solicita diagnóstico.
- La referencia del cadete queda disponible en `Mision01` durante la ejecución de la aplicación.

### Misión 02
- `NexusApp` reutiliza el cadete registrado o crea uno por defecto si se entra directamente.
- `SistemaMision02` exige tres escaneos antes de analizar la anomalía.
- Cada escaneo consume 12 puntos de energía y reduce estabilidad en 4.
- Analizar consume 10 puntos de energía y aumenta estabilidad en 8.
- Recuperar añade 20 puntos de energía y reduce estabilidad en 3.
- El estado y los registros se mantienen en memoria durante la ejecución; no hay guardado en SQL.

### Mapas
- `SistemaMapas` presenta las realidades definidas en el código.
- `RealidadMapa` controla el movimiento sobre una matriz, bloquea obstáculos, revela sectores cercanos y calcula cartografía.
- Los zombies se revelan con el mapa, se mueven cada dos turnos y dañan al explorador si lo alcanzan.
- La tecla F ataca a un zombie adyacente.

### Comunicación
- `NexusServer` y `NexusClient` utilizan sockets TCP.
- El servidor procesa los comandos recibidos mediante `SistemaMision02`.
- Esta comunicación entre instancias no equivale a persistencia: no almacena por sí sola el progreso en una base de datos.

## 6. Fortalezas observadas

- Entidades y responsabilidades separadas en clases.
- Encapsulamiento en `Cadete`, `SistemaMision02`, `RealidadMapa` y `RegistroEscaneo`.
- Validaciones de rangos y recursos en constructores y métodos.
- Colecciones para realidades, registros y enemigos.
- Reglas de exploración y combate centralizadas en clases de dominio, no únicamente en la presentación por consola.
- Comunicación TCP separada en cliente y servidor.

## 7. Limitaciones reales para la siguiente etapa

1. La interacción se realiza mediante texto y comandos de consola.
2. El estado se conserva en memoria mientras el proceso está activo; no existe repositorio SQL ni guardado permanente.
3. No se encontró una clase de inventario ni operaciones de agregar, utilizar y descartar objetos.
4. No existe un sistema general de cuentas o autenticación persistente.
5. La misión 02 está modelada como una secuencia de escaneos y análisis; el combate con zombies pertenece al sistema de mapas y no está integrado como una misión narrativa completa.
6. No hay separación formal en proyectos o carpetas de Presentación, Aplicación/Dominio e Infraestructura.
7. No hay pruebas automatizadas visibles en el ZIP revisado.
8. La documentación README del código fuente contiene menciones de versiones anteriores; debe actualizarse para que coincida con el estado real del repositorio.

## 8. Conclusión

La base H3 ya dispone de objetos reutilizables para cadete, misión, escaneos, mapas y enemigos. La evolución viable consiste en conservar esas reglas y crear una interfaz Windows Forms que las invoque. Después se añadirá persistencia SQL Server mediante una capa de acceso a datos. No es necesario reescribir desde cero las mecánicas que ya están encapsuladas.
