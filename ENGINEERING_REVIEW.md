# NEXUS

NEXUS es un videojuego de acción 2D para Windows, desarrollado en C# con Windows Forms. La historia ocurre en el año 2297: el explorador debe estabilizar tres realidades colapsadas, combatir zombies y derrotar a una anomalía mayor. IRIS, la inteligencia artificial del sistema, acompaña al jugador con alertas.

## Realidades

Las realidades se desbloquean en orden al completar la anterior:

1. Ciudad en ruinas
2. Laboratorio sellado
3. Cementerio olvidado

## Características

- Registro e inicio de sesión de exploradores.
- Combate con zombies y jefes.
- Objetos que recuperan energía o vida.
- Progreso por realidad, intentos, mejores resultados y partidas recientes.
- Guardado de perfiles, progreso y resultados en SQL Server.
- Interfaz y mensajes de asistencia de IRIS.

## Tecnologías

- C# y .NET 10 para Windows (`net10.0-windows`).
- Windows Forms.
- SQL Server y `Microsoft.Data.SqlClient` 6.0.1.
- NAudio 2.3.0 para funciones de audio.
- Visual Studio.

## Estructura del proyecto

~~~text
.
├── NEXUS.slnx
├── NEXUS.csproj
├── Program.cs
├── Conexion.cs
├── Datos.cs
├── Frm*.cs                  # Menús, registro, inicio de sesión, progreso y pantallas
├── Game.cs                  # Partida de la primera realidad
├── nivelDos.cs
├── nivelTres.cs
├── Base de datos/
│   └── NEXUS_BaseDeDatos.sql
├── Resources/               # Imágenes y recursos del juego
└── musica/                  # Música y sonidos
~~~

## Requisitos e instalación

- Windows.
- .NET 10 SDK y Visual Studio con soporte para Windows Forms.
- SQL Server 2016 SP1 o posterior.
- SQL Server Management Studio (SSMS) para crear la base de datos.

1. En SSMS, abre `Base de datos/NEXUS_BaseDeDatos.sql` y ejecuta el script. Crea la base `NEXUS`, sus tablas y los procedimientos almacenados.
2. En `Conexion.cs`, cambia la cadena de conexión para que use la instancia de SQL Server de tu equipo.
3. Abre `NEXUS.slnx` en Visual Studio, restaura los paquetes NuGet y ejecuta el proyecto con **F5**.

También puedes compilar desde PowerShell, dentro de la carpeta que contiene `NEXUS.csproj`:

~~~powershell
dotnet restore .\NEXUS.csproj
dotnet build .\NEXUS.csproj
dotnet run --project .\NEXUS.csproj
~~~

## Controles

### Menú principal

- **W / S:** moverse entre las opciones.
- **D** o **Enter:** seleccionar.

### Selección de realidad

- **A / D** o **← / →:** elegir una realidad.
- **Enter:** entrar.
- **Esc:** volver al menú.

### Durante la partida

- **Flechas:** mover al explorador.
- **Espacio:** disparar. En la tercera realidad, mantenlo presionado para disparar en ráfaga.
- **Esc:** salir de la simulación actual.

Recoge núcleos de energía cuando se agoten los disparos y objetos de vida cuando estén disponibles. La estabilidad de la realidad se ve afectada por la cantidad de zombies, la presencia del jefe y la salud del explorador.

## Jornada 01 — Engineering Review

**Fecha:** 30 de noviembre de 2026  
**Modalidad:** Presencial  
**Proyecto:** NEXUS  
**Alcance:** revisión individual únicamente del proyecto NEXUS.

### Hallazgo ejecutivo

NEXUS es una aplicación de escritorio Windows Forms en C# y .NET 10, con tres realidades y persistencia en SQL Server. El código contempla registro e inicio de sesión, consulta de progreso y guardado del resultado al terminar una simulación.

El progreso puede conservar el desbloqueo de realidades entre sesiones si el guardado se completa. No se encontró un punto de control que restaure el estado exacto de una partida cerrada a mitad de nivel.

La revisión del código y del esquema es estática. No se ejecutó la aplicación ni se conectó a una instancia SQL Server; por eso, las operaciones marcadas como implementadas requieren una prueba funcional antes de afirmarse como verificadas.

### Alcance y evidencia

Se revisaron los archivos fuente incluidos en `NEXUSS.zip` y el archivo `NEXUS_BaseDeDatos.sql` adjunto. El informe cubre únicamente NEXUS. Las ubicaciones de código indican archivo y líneas para facilitar la comprobación.

### Misión 01 — Technical Assessment

Los cinco ejemplos siguientes son fragmentos reales del proyecto y cubren los conocimientos solicitados.

#### 1. Lógica de programación: condición de derrota

**Ubicación:** `Game.cs`, líneas 154–160.

~~~csharp
if (gameOver) return;

if (vidaJugador <= 1)
{
    GameOver();
    return;
}
~~~

El ciclo del juego termina cuando la vida del explorador llega al umbral definido. La condición llama a `GameOver` y evita continuar actualizando la partida. Es importante porque conecta el estado de salud con el cierre de la simulación.

#### 2. Colecciones: zombies y su vida

**Ubicación:** `Game.cs`, líneas 51–53. El bucle que recorre los zombies está en las líneas 214–218.

~~~csharp
List<PictureBox> zombiesList = new List<PictureBox>();
Dictionary<PictureBox, int> vidaZombies =
    new Dictionary<PictureBox, int>();
~~~

La lista mantiene los controles visuales de los zombies activos y el diccionario relaciona cada zombie con sus puntos de vida. El bucle posterior recorre la lista para moverlos y revisar colisiones. Estas colecciones permiten gestionar grupos variables de enemigos durante cada partida.

#### 3. Programación orientada a objetos: modelos del juego

**Ubicación:** `Datos.cs`, líneas 11–20.

~~~csharp
internal sealed record Explorador(
    int Id, string Nombre, int Edad,
    int NivelDesbloqueado, int ZombiesEliminados, int PartidasFallidas);

internal sealed record ProgresoRealidad(
    int Realidad, string Estado, int MejorKills, int Intentos);

internal sealed record PartidaInfo(
    DateTime Fecha, int Realidad, string Resultado, int Kills);

internal sealed record ResultadoPartida(
    int Realidad, string Resultado, int Kills, Explorador Total, bool NuevaRealidad);
~~~

Los records definen tipos con datos propios para representar exploradores, progreso y resultados. `ResultadoPartida` incluye un `Explorador` con el total actualizado, así que el resultado de una partida pasa entre la capa de datos y la pantalla final como un objeto estructurado. También hay herencia de formularios en `FrmLogin.cs`, línea 8: `FrmLogin` deriva de `PantallaNexus`.

#### 4. Windows Forms y eventos

**Ubicación:** `FrmRegistro.cs`, líneas 28–33.

~~~csharp
btnRegistrar = Tema.Boton("REGISTRAR");
btnVolver = Tema.Boton("VOLVER");

btnRegistrar.Click += (s, e) => Registrar();
btnVolver.Click += (s, e) => Atras();
AcceptButton = btnRegistrar;
~~~

El formulario vincula el evento `Click` del botón con `Registrar`, que valida los datos y llama a la capa de base de datos. `AcceptButton` permite iniciar el registro con Enter. Así, la interfaz responde a acciones del usuario.

#### 5. Integración de C# con SQL Server

**Ubicación:** `Datos.cs`, líneas 64–69.

~~~csharp
using SqlConnection c = Conexion.Abrir();
using SqlCommand cmd = Sp(c, "usp_Explorador_Registrar",
    ("@Nombre", nombre), ("@Edad", edad),
    ("@PasswordHash", Convert.ToBase64String(hash)),
    ("@Salt", Convert.ToBase64String(salt)));
using SqlDataReader r = cmd.ExecuteReader();
~~~

La capa de datos abre una conexión, ejecuta el procedimiento almacenado de registro y envía valores como parámetros. El hash y la sal se generan en C# antes de la llamada. Este flujo conecta la creación de un explorador con las tablas SQL sin construir la instrucción desde el texto ingresado.

### Resultado de la misión

Los cinco conocimientos están presentes en el código revisado. La mejora pendiente es confirmar su funcionamiento en una ejecución limpia con el servidor de base de datos configurado.

### Misión 02 — Database Assessment

El script adjunto define tres tablas: `Exploradores`, `ProgresoRealidad` y `Partidas`. La matriz distingue operaciones respaldadas por SQL y la capa de datos de las que cuentan con una pantalla en la aplicación.

| Tabla | Create | Read | Update | Delete |
|---|---|---|---|---|
| Exploradores | **Sí.** Registro por `usp_Explorador_Registrar`. | **Sí.** Login, consulta por Id y listado en la capa de datos. | **Parcial.** Actualiza edad en SQL y `Db`; no hay pantalla visible. | **Parcial.** SQL y `Db` incluyen borrado; no hay pantalla visible. |
| ProgresoRealidad | **Sí.** Al registrar se crean las tres realidades. | **Sí.** `usp_Progreso_Listar`. | **Sí.** El registro de partida actualiza intentos, estado, mejor resultado y desbloqueo. | **N/A directo.** Se elimina en cascada al borrar el explorador. |
| Partidas | **Sí.** Se registra el resultado al terminar la simulación. | **Sí.** La aplicación consulta las seis partidas recientes. | **N/A.** El historial no tiene edición directa. | **N/A directo.** Se elimina en cascada al borrar el explorador. |

La matriz refleja las rutas que aparecen en el código y el SQL; no confirma que la instancia esté instalada ni que esas rutas hayan pasado una prueba. Los procedimientos de actualización y eliminación de `Exploradores` existen, pero la interfaz revisada no permite ejecutarlos. Al borrar un explorador, las claves foráneas eliminan su progreso y su historial.

#### Guardar y continuar

- **Guardado de resultados:** `Flujo.Terminar`, en `NexusCore.cs`, llama a `Db.RegistrarPartida` al cerrar una simulación por victoria, derrota o desconexión. El procedimiento `usp_Partida_Registrar` inserta el resultado y actualiza progreso y estadísticas dentro de una transacción.
- **Continuar el progreso:** al iniciar sesión, la aplicación vuelve a cargar el nivel desbloqueado y el formulario de selección consulta el progreso guardado. Esto permite continuar desde una realidad disponible después de cerrar y volver a abrir la aplicación, si la escritura se completó.
- **Reanudar la misma partida:** el esquema no guarda vida actual, posición del jugador, enemigos activos ni munición. No se encontró guardado periódico ni un checkpoint; por tanto, reanudar el mismo nivel en el estado exacto en que se cerró es una mejora pendiente.
- **Riesgo observado:** si falla el guardado al terminar, el código muestra una advertencia y sigue a la pantalla de resultados. Ver el resultado en pantalla no prueba que se haya guardado en SQL.

#### Comprobación funcional pendiente

No se pudo confirmar el guardado real sin conectar y ejecutar la aplicación contra una instancia de SQL Server. Para cerrar la verificación:

| Caso | Acción | Resultado esperado | Estado |
|---|---|---|---|
| Registro | Crear un explorador desde la aplicación. | Una fila en `Exploradores` y tres en `ProgresoRealidad`. | Pendiente |
| Fin de partida | Terminar por victoria, derrota y Esc. | Una fila en `Partidas` y actualización de progreso y estadísticas. | Pendiente |
| Nueva sesión | Cerrar sesión, volver a iniciar y abrir Progreso. | Se muestran desbloqueos y partidas recientes guardadas. | Pendiente |
| Cierre a mitad | Cerrar la aplicación durante un nivel y volver a abrir. | No hay estado de partida para restaurar; checkpoint pendiente. | Pendiente |

#### Mejoras de base de datos

1. Probar el flujo de registro, login, guardado de resultado y recarga de progreso en la instancia destinada a la entrega.
2. Si el requisito incluye reanudar a mitad de nivel, diseñar una tabla de checkpoint y guardar el estado necesario del jugador y la simulación.
3. Sacar la cadena de conexión de `Conexion.cs` y definir una configuración por ambiente. El código trae el servidor fijo, autenticación integrada y `TrustServerCertificate=True`.
4. Agregar una estrategia de migraciones y copias de seguridad. El script crea tablas si no existen, pero no modifica la estructura de una tabla ya creada.
5. Si se necesitan tareas administrativas, agregar pantallas y controles para actualizar o borrar perfiles. Actualmente esas operaciones se quedan en SQL y la capa de datos.

### Misión 03 — Infrastructure Request

#### Arquitectura propuesta

El servidor virtual alojaría SQL Server y la base NEXUS. La aplicación WinForms se instalaría y ejecutaría en cada PC Windows de los usuarios: el juego, sus gráficos y la lógica de combate no necesitan correr dentro de la VM. No se observa en el proyecto una API web ni un servidor web que haya que desplegar.

El proyecto requiere SQL Server 2016 SP1 o posterior según el comentario de su script; no indica qué versión está instalada hoy. Como propuesta, se solicita SQL Server 2022 Express en Windows Server 2022, sujeto a disponibilidad y aprobación del docente. Microsoft documenta la compatibilidad con Windows Server 2022 en los [requisitos de SQL Server 2022](https://learn.microsoft.com/en-us/sql/sql-server/install/hardware-and-software-requirements-for-installing-sql-server-2022?view=sql-server-ver16). SQL Server 2022 Express tiene límites de edición, entre ellos 10 GB por base relacional, cuatro núcleos y 1,410 MB de buffer pool; revisar los [límites de SQL Server Express](https://learn.microsoft.com/en-us/sql/sql-server/editions-and-components-of-sql-server-2022) antes de autorizarlo.

#### Recursos solicitados

Propuesta inicial para una demostración académica con pocas conexiones simultáneas. No se midieron carga, usuarios concurrentes ni tamaño de la base; los recursos deben revisarse con el docente después de una prueba de uso.

| Componente | Solicitud inicial | Justificación |
|---|---|---|
| VM de base de datos | Windows Server 2022; SQL Server 2022 Express Database Engine. Confirmar edición y licencia con el docente. | Aloja el motor y la base. Express sirve para probar el esquema pequeño; sus límites obligan a revisar el tamaño si el proyecto crece. |
| CPU | 2 vCPU. | Punto de partida para consultas de login, progreso e historial; la carga real aún no se midió. |
| Memoria | 8 GiB RAM. | Margen para el sistema operativo y el servicio de SQL. Es una asignación propuesta, no el mínimo publicado por Microsoft. |
| Almacenamiento | 80 GiB en disco virtual SSD. | Espacio inicial para sistema operativo, SQL, base, registros y copias pequeñas. Revisar ocupación y retención de copias. |
| Red | IP o DNS estable; TCP en un puerto fijo; regla de firewall limitada a la red del laboratorio. | Los clientes deben encontrar el motor de forma predecible. La instancia predeterminada suele usar TCP 1433; las instancias con nombre pueden usar puertos dinámicos. Conviene [configurar un puerto TCP fijo](https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/configure-a-server-to-listen-on-a-specific-tcp-port?view=azuresqldb-current). |
| PCs cliente | Windows y aplicación NEXUS publicada para .NET 10; `Microsoft.Data.SqlClient` 6.0.1 y recursos de audio incluidos. | Cada PC renderiza el juego y se conecta directamente a SQL Server. Se puede instalar .NET 10 Desktop Runtime o publicar el cliente autocontenido. |
| Administración | SSMS en una PC administradora; copias de seguridad de la base. | Permite aplicar el script y revisar registros sin instalar herramientas gráficas de administración en la VM de servicio. |

