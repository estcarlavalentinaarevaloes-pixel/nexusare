# NEXUS

**Release Candidate:** `v1.0.0-rc.1`  
**Tipo de aplicación:** Videojuego de escritorio para Windows  
**Estado:** Versión candidata para pruebas externas

## Descripción

NEXUS es un videojuego de acción en el que el jugador debe estabilizar tres realidades. IRIS, la inteligencia artificial del sistema, entrega instrucciones y alertas durante las simulaciones.

El juego incluye registro e inicio de sesión, selección progresiva de realidades y almacenamiento de resultados y progreso mediante SQL Server.

## Funcionalidades disponibles

- Registro e inicio de sesión de exploradores.
- Contraseñas almacenadas mediante hash y salt.
- Tres realidades que se desbloquean en orden al completar las anteriores.
- Movimiento y combate con controles de teclado.
- Enemigos, jefes, recursos y mejoras temporales.
- Indicadores de energía, vida y estabilidad.
- Registro automático del resultado de la partida al terminar o desconectarse.
- Consulta del progreso guardado al iniciar sesión.

## Requisitos

- Windows.
- SQL Server 2016 SP1 o posterior, instalado en un equipo al que pueda conectarse la aplicación.
- Base de datos `NEXUS`, creada con el script incluido en el proyecto.
- Permiso de acceso a la base de datos para el usuario de Windows que ejecuta el juego.
- Si el ejecutable no se publicó como autónomo, también se necesita el **.NET Desktop Runtime 10** correspondiente a la arquitectura del ejecutable.

## Instalación y configuración

### 1. Preparar la base de datos

1. Instala SQL Server en el equipo que funcionará como servidor de base de datos.
2. Abre SQL Server Management Studio y conéctate a esa instancia.
3. Ejecuta el script `Base de datos/NEXUS_BaseDeDatos.sql`.
4. Comprueba que se haya creado la base de datos `NEXUS` y sus tablas y procedimientos almacenados.
5. Autoriza al usuario de Windows que utilizará el juego para conectarse a la base de datos.

La base de datos no está incluida dentro del ejecutable. Para que varios equipos compartan los mismos usuarios y progreso, todos deben tener acceso a la misma instancia de SQL Server por la red local.

### 2. Configurar la conexión del juego

La conexión a SQL Server está definida en `Conexion.cs`, dentro de la constante `Conexion.Cadena`. La versión actual usa una configuración local de desarrollo y autenticación de Windows.

Para ejecutar el juego desde otros equipos:

1. Configura el nombre de servidor o instancia de SQL Server que se utilizará.
2. Asegúrate de que SQL Server acepte conexiones por red y que el firewall permita la conexión desde los equipos autorizados.
3. Configura los permisos de acceso a la base de datos.
4. Cambia la cadena de conexión en `Conexion.cs`.
5. Vuelve a compilar o publicar el juego y comparte la carpeta de publicación generada.

**Importante:** cambiar `Conexion.cs` no modifica un ejecutable que ya fue creado. Si el `.exe` conserva la conexión local de desarrollo, no podrá conectarse automáticamente a una base de datos instalada en otro equipo. La aplicación tampoco trae un archivo de configuración externo para cambiar el servidor sin recompilar.

No publiques contraseñas reales ni credenciales sensibles en GitHub.

## Ejecución

1. Verifica que el servidor SQL esté iniciado y que la base de datos `NEXUS` esté disponible.
2. Ejecuta `NEXUS.exe` desde la carpeta de publicación.
3. Si Windows indica que falta el runtime de .NET, instala el .NET Desktop Runtime 10 correspondiente.
4. Registra un usuario nuevo o inicia sesión con un usuario de prueba creado previamente.

Distribuye la carpeta completa de publicación y sus archivos complementarios, no solamente el `.exe`.

## Controles

| Tecla | Acción |
|---|---|
| Flechas | Mover al explorador |
| Espacio | Disparar |
| Espacio mantenido en la Realidad 03 | Disparar en ráfaga |
| Esc | Desconectarse de la simulación |

## Datos de prueba

No se incluyen usuarios ni contraseñas predeterminados. Para probar el juego, registra una cuenta desde el formulario de registro.

## Guardado y continuación

Al terminar una partida o desconectarse de la simulación, el juego guarda el resultado y actualiza el progreso del explorador en SQL Server. Al volver a iniciar sesión, el progreso guardado permite acceder a las realidades desbloqueadas.

La versión actual no restaura una partida exactamente en el punto donde se interrumpió: no guarda la posición, la vida, los enemigos ni el estado activo de la simulación.

## Pruebas recomendadas para QA

- Registrar un usuario nuevo e iniciar sesión.
- Comprobar qué ocurre al ingresar credenciales incorrectas.
- Completar una realidad y verificar que la siguiente se desbloquee.
- Terminar una partida y comprobar que su resultado aparezca guardado.
- Desconectarse con `Esc` y comprobar que el resultado y el progreso se registren.
- Cerrar y volver a abrir el juego; comprobar que el progreso siga disponible.
- Repetir las pruebas desde otro equipo autorizado de la red local.
- Probar el inicio del juego cuando SQL Server no esté disponible y registrar el mensaje o comportamiento observado.

## Mejoras incluidas en esta versión

- Integración del registro e inicio de sesión con SQL Server.
- Almacenamiento de resultados y progreso del jugador.
- Desbloqueo progresivo de las realidades.
- Pantallas de menú, instrucciones, selección, partida y resultados.
- Controles de teclado y mensajes de asistencia de IRIS.

## Limitaciones conocidas y mejoras pendientes

- La cadena de conexión está definida en el código y debe ajustarse al servidor SQL utilizado antes de publicar una versión para otros equipos.
- La autenticación de Windows requiere que cada usuario que ejecute el juego tenga permisos en SQL Server.
- Se guarda el resultado y el progreso, pero no el estado exacto de una partida interrumpida.
- Las operaciones para modificar o eliminar exploradores no están disponibles desde las pantallas de la aplicación.
- La aplicación requiere una conexión disponible con SQL Server para las funciones de cuenta y persistencia.

## Registro de problemas pendientes

Los problemas y mejoras pendientes deben registrarse como **Issues** en el repositorio de GitHub para que puedan revisarse y priorizarse.

## Publicación

Esta versión corresponde a la primera candidata para pruebas externas:

`v1.0.0-rc.1`

La Release Candidate debe evaluarse antes de considerarse una versión final. Los errores encontrados durante las pruebas deben registrarse en Issues con los pasos para reproducirlos.

## Seguridad

- No publiques contraseñas reales, cadenas con credenciales ni datos personales.
- Utiliza cuentas de prueba para la evaluación.
- Limita el acceso a SQL Server a los equipos y usuarios que necesiten probar la aplicación.
- No publiques contraseñas reales, cadenas con credenciales ni datos personales.
- Utiliza cuentas de prueba para la evaluación.
- Limita el acceso a SQL Server a los equipos y usuarios que necesiten probar la aplicación.
