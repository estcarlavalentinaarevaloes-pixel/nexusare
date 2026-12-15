# Arquitectura propuesta para NEXUS gráfico

## 1. Objetivo

Evolucionar la aplicación de consola H3 hacia una aplicación de escritorio en C# con Windows Forms y SQL Server. La propuesta separa la interfaz, los casos de uso y las reglas del juego, y el acceso a datos. La versión actual se conserva como referencia funcional durante la transición.

## 2. Capas propuestas

### Presentación — Windows Forms
Responsable de mostrar formularios y recoger acciones del jugador. No debe contener reglas de combate, consumo de energía o validación de objetivos.

Formularios sugeridos:
- `FrmMenuPrincipal`: navegación general.
- `FrmCadete`: alta y selección de perfil.
- `FrmMisiones`: catálogo, detalle y objetivos.
- `FrmExploracion`: mapa, estado y acciones.
- `FrmInventario`: lista y uso de objetos cuando el sistema exista.
- `FrmHistorialEscaneos`: lecturas de `RegistroEscaneo`.
- `FrmConexion`: configuración de comunicación entre instancias, si se mantiene esa función.

### Aplicación — casos de uso
Coordina acciones solicitadas por la interfaz:
- `IniciarMisionService`.
- `ExplorarSectorService`.
- `EscanearSectorService`.
- `AnalizarAnomaliaService`.
- `AtacarZombieService`.
- `GuardarPartidaService` y `CargarPartidaService`.

Los servicios llaman a las clases de dominio y a interfaces de repositorio. No deben conocer controles `Button`, `Label` o `DataGridView`.

### Dominio — reglas del juego
Reutiliza y evoluciona las clases H3:
- `Cadete` mantiene energía y estabilidad.
- `SistemaMision02` conserva las reglas de la misión 02.
- `RegistroEscaneo` representa una lectura.
- `RealidadMapa` conserva reglas de movimiento, sectores y amenazas.
- `Zombie` conserva vida, posición y daño.

Se recomienda extraer reglas específicas de consola a métodos de dominio o servicios de aplicación sin cambiar sus resultados esperados. `Console.ReadLine`, `Console.WriteLine` y `Console.Clear` deben quedar fuera del dominio.

### Infraestructura — SQL Server
Implementa repositorios y conexión a la base:
- `CadeteRepository`.
- `PartidaRepository`.
- `MisionRepository`.
- `EscaneoRepository`.
- `InventarioRepository` cuando se implemente inventario.

La capa expone operaciones como guardar/cargar partida y consultar historial. La interfaz no debe ejecutar SQL directamente.

## 3. Diagrama de arquitectura

```mermaid
flowchart TB
    subgraph UI[Presentación - Windows Forms]
        F1[FrmMenuPrincipal]
        F2[FrmCadete]
        F3[FrmMisiones]
        F4[FrmExploracion]
        F5[FrmInventario]
        F6[FrmHistorialEscaneos]
    end
    subgraph APP[Aplicación - Casos de uso]
        A1[GestionCadeteService]
        A2[GestionMisionService]
        A3[ExploracionService]
        A4[PersistenciaPartidaService]
    end
    subgraph DOM[Dominio - Reglas del juego]
        D1[Cadete]
        D2[SistemaMision02]
        D3[RegistroEscaneo]
        D4[RealidadMapa]
        D5[Zombie]
    end
    subgraph INF[Infraestructura - Datos]
        R1[Repositorios]
        DB[(SQL Server)]
    end
    UI --> APP
    APP --> DOM
    APP --> R1
    R1 --> DB
```

## 4. Flujo de una acción

Ejemplo: el jugador pulsa “Escanear” en `FrmExploracion`.

1. El formulario recoge la acción y el identificador de la partida/sector.
2. `ExploracionService` comprueba que la partida está activa y llama a la regla correspondiente.
3. La lógica de dominio valida energía, actualiza estabilidad y produce un `RegistroEscaneo`.
4. El servicio solicita guardar el nuevo estado mediante el repositorio.
5. El formulario recibe un resultado y actualiza barras, lista de escaneos y mensajes de IRIS.

## 5. Mapeo desde H3 a la arquitectura nueva

| Elemento H3 | Destino propuesto | Trabajo requerido |
|---|---|---|
| `NexusApp` | Punto de composición / navegación | Dejar de concentrar todo el flujo de consola; abrir el formulario principal. |
| `Mision01` | Caso de uso de registro de cadete | Separar entrada/salida de consola de la creación y validación del cadete. |
| `Cadete` | Dominio | Reutilizar sus propiedades y métodos; añadir identificador persistente si se requiere. |
| `SistemaMision02` | Dominio / servicio de misión | Mantener reglas; retirar dependencias de consola si se incorporan. |
| `RegistroEscaneo` | Dominio | Añadir identificadores de partida y cadete para persistencia. |
| `SistemaMapas` | Servicio de catálogo de mapas | Separar selección de mapas de la interfaz de consola. |
| `RealidadMapa` | Dominio | Mantener movimiento, visibilidad y combate; definir serialización del estado. |
| `Zombie` | Dominio | Mantener estado y posición; persistir estado si una partida puede reanudarse. |
| `NexusClient` / `NexusServer` | Infraestructura de comunicación | Mantener aislado del código de formularios y probar conexiones. |
| `ProtocoloExpedicion` | Caso de uso | Mostrar resultados en una pantalla en lugar de escribirlos en consola. |

## 6. Reglas de dependencia

- Presentación depende de Aplicación; no depende directamente de SQL Server.
- Aplicación depende de abstracciones de repositorio y del Dominio.
- Dominio no depende de Windows Forms, SQL Server ni controles visuales.
- Infraestructura implementa las interfaces de repositorio definidas para la aplicación.
- La cadena de conexión se configura fuera del código fuente y no se publica con contraseñas reales.

## 7. Estrategia de implementación por etapas

1. Crear solución Windows Forms y mantener el proyecto de consola como referencia.
2. Extraer las reglas reutilizables a un proyecto de biblioteca de clases `NEXUS.Core`.
3. Crear el proyecto `NEXUS.WinForms` y conectar los formularios con servicios de aplicación.
4. Crear `NEXUS.Infrastructure` y repositorios SQL Server.
5. Implementar guardado y recuperación de perfil y partida.
6. Incorporar historial de escaneos y progreso de misiones.
7. Añadir inventario como funcionalidad nueva, con reglas y tablas propias.
8. Probar reglas del dominio sin interfaz y probar los flujos completos desde Windows Forms.

## 8. Decisión sobre Windows Forms

Windows Forms es adecuado para una aplicación de escritorio Windows con formularios, controles, eventos y enlace de datos. Su diseñador visual permite construir pantallas y responder a clics o entradas de teclado. Para el mapa, se puede utilizar un control personalizado o un panel que dibuje la matriz de `RealidadMapa`. La documentación oficial describe controles, eventos, gráficos y enlace de datos: [Windows Forms overview](https://learn.microsoft.com/dotnet/desktop/winforms/overview).
