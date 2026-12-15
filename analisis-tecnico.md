# Análisis técnico y decisiones recomendadas

## 1. Contexto

La base revisada es una aplicación de consola C# con .NET 8. La actividad solicita orientar su evolución hacia Windows Forms y SQL Server. Las recomendaciones de este documento son decisiones de diseño para una etapa futura, no funcionalidades ya terminadas.

## 2. Alternativas de interfaz gráfica

| Alternativa | Ventajas | Desventajas | Decisión |
|---|---|---|---|
| Windows Forms | Diseñador visual de Visual Studio, controles conocidos, eventos, DataGridView y enlace de datos. Adecuado para una aplicación de escritorio Windows. | Orientado a Windows; para un mapa de juego se requerirá dibujar o personalizar controles. | **Elegida**, porque es la tecnología solicitada y permite construir los formularios descritos. |
| WPF | Mayor flexibilidad de presentación, estilos, plantillas y enlace de datos. | Supone adoptar otro modelo de interfaz y curva de aprendizaje adicional. | No se elige para esta entrega porque la restricción pide Windows Forms. |
| Consola actual | Conserva el código y permite probar reglas sin interfaz. | No proporciona la experiencia gráfica que se busca. | Se conserva como base de lógica y referencia durante la migración. |

La documentación oficial describe Windows Forms como una plataforma de escritorio para Windows con controles, gráficos, entrada de usuario, eventos y enlace de datos: [Windows Forms overview](https://learn.microsoft.com/dotnet/desktop/winforms/overview).

## 3. Alternativas de acceso a SQL Server

| Alternativa | Ventajas | Desventajas | Decisión |
|---|---|---|---|
| ADO.NET (`Microsoft.Data.SqlClient`) | Control explícito de SQL, parámetros, transacciones y consultas; poca abstracción. | Más código repetitivo para mapear filas a objetos y mantener consultas. | Alternativa válida si el curso requiere practicar SQL directamente o usar procedimientos almacenados. |
| Entity Framework Core | Mapea clases a tablas, permite LINQ, seguimiento de cambios y migraciones; proveedor oficial para SQL Server. | Añade abstracción y configuración; conviene comprender SQL y revisar consultas generadas. | **Recomendado** para acelerar la persistencia del modelo, manteniendo consultas SQL explícitas cuando aporten valor. |

El proveedor de EF Core para SQL Server se instala con `Microsoft.EntityFrameworkCore.SqlServer` y permite configurar EF Core para SQL Server: [Microsoft SQL Server EF Core provider](https://learn.microsoft.com/en-us/ef/core/providers/sql-server/).

## 4. Alternativas de organización

- **Todo dentro de los formularios:** rápido al principio, pero mezcla eventos visuales, reglas y SQL; dificulta probar y mantener.
- **Separación por capas:** Presentación, Aplicación, Dominio e Infraestructura. Requiere más estructura inicial, pero permite probar reglas sin abrir formularios y cambiar la base de datos sin reescribir la interfaz.

**Decisión:** separación por capas. El código actual ya separa algunas entidades y sistemas, por lo que la evolución puede reutilizar `Cadete`, `SistemaMision02`, `RegistroEscaneo`, `RealidadMapa` y `Zombie` como núcleo de dominio, extrayendo la entrada/salida de consola.

## 5. Recomendaciones concretas

1. Mantener `net8.0` durante la primera migración para no mezclar el cambio de interfaz con un cambio de versión del runtime.
2. Crear una solución con proyectos `NEXUS.Core`, `NEXUS.Application`, `NEXUS.Infrastructure` y `NEXUS.WinForms`.
3. Trasladar las reglas de las clases actuales al proyecto Core y retirar de ellas cualquier uso de `Console`.
4. Hacer que los formularios llamen a servicios de aplicación, no a SQL directamente.
5. Usar SQL Server para perfiles, partidas, misiones, objetivos y escaneos.
6. Persistir primero lo necesario para recuperar una expedición; dejar el inventario como módulo posterior, porque aún no existe en H3.
7. Conservar TCP/IP como módulo opcional independiente; no confundir comunicación cliente-servidor con guardado de datos.
8. Añadir pruebas unitarias para energía, estabilidad, movimiento, escaneo y daño de zombies.

## 6. Riesgos y mitigaciones

| Riesgo | Consecuencia | Mitigación |
|---|---|---|
| Poner reglas en los formularios | Reglas duplicadas y errores de estado | Mantener lógica en Dominio y Aplicación. |
| Guardar cada acción sin transacción | Datos parciales o inconsistentes | Usar transacciones en operaciones relacionadas. |
| Guardar solo el perfil y no la partida | No se puede reanudar una expedición | Persistir estado de partida, posición, objetivos y escaneos. |
| Diseñar inventario como si ya existiera | Desconexión entre documentación y código | Marcarlo como funcionalidad futura y añadirlo en una etapa propia. |
| Bloquear interfaz al consultar SQL o red | La aplicación parece congelada | Ejecutar operaciones lentas de forma asíncrona y mostrar estado de carga. |
| Publicar credenciales en GitHub | Acceso no autorizado a la base de datos | Usar configuración local/variables de entorno y no versionar secretos. |

## 7. Verificación de información obtenida con IA

La IA puede ayudar a proponer capas, pantallas y entidades, pero sus respuestas no se consideran evidencia suficiente por sí solas. Para esta propuesta se contrastaron las decisiones con documentación técnica oficial:

- Microsoft Learn, **Windows Forms overview**: confirma que Windows Forms es una tecnología de interfaz de escritorio para Windows y documenta controles, eventos, gráficos y enlace de datos. Se utiliza como respaldo de la elección de WinForms.
- Microsoft Learn, **SQL Server EF Core provider**: confirma la existencia del proveedor `Microsoft.EntityFrameworkCore.SqlServer` y su configuración para SQL Server. Se utiliza como respaldo de EF Core como opción de persistencia.
- Microsoft Learn, **Data binding overview with Windows Forms**: describe `BindingSource`, listas y estructuras de datos que pueden enlazarse a controles. Se utiliza como respaldo de la presentación de registros en tablas.
- Microsoft Learn, **Control events**: describe eventos de controles como clics, teclado y ratón. Se utiliza como respaldo del modelo de interacción de formularios.

La correspondencia entre documentación y código se verificó revisando directamente los archivos del ZIP H3: `NexusApp.cs`, `Cadete.cs`, `Mision01.cs`, `SistemaMision02.cs`, `RegistroEscaneo.cs`, `SistemaMapas.cs`, `RealidadMapa.cs`, `Zombie.cs`, `NexusClient.cs`, `NexusServer.cs`, `ProtocoloExpedicion.cs` y `NEXUS.csproj`. Las limitaciones indicadas en `arquitectura-actual.md` se basan en la estructura y contenido de esos archivos.

## 8. Fuentes técnicas

1. Microsoft Learn. [Windows Forms overview](https://learn.microsoft.com/dotnet/desktop/winforms/overview).
2. Microsoft Learn. [Microsoft SQL Server EF Core provider](https://learn.microsoft.com/en-us/ef/core/providers/sql-server/).
3. Microsoft Learn. [Data binding overview with Windows Forms](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/data/overview).
4. Microsoft Learn. [Control events — Windows Forms](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/controls/events).

## 9. Conclusión

La ruta más coherente es conservar el núcleo de reglas H3, crear una interfaz Windows Forms que represente visualmente esas reglas y añadir persistencia SQL Server mediante repositorios. La propuesta prioriza primero el perfil, las misiones, la exploración y los escaneos que ya existen; después incorpora inventario y otras funciones nuevas. Así se evita diseñar una aplicación desconectada del trabajo previo.
