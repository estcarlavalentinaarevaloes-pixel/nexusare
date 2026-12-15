# Diseño del videojuego NEXUS

> Documento de visión para la futura versión gráfica de NEXUS. La propuesta parte de las clases y mecánicas que ya existen en H3, pero imagina su presentación mediante formularios de Windows Forms. Los formularios descritos aquí todavía no forman parte del código actual.

## 1. Visión del juego

NEXUS será un videojuego de exploración, ciencia ficción y supervivencia para escritorio. La experiencia se desarrolla en el año 2297, cuando la estación NEXUS detecta señales procedentes de realidades que no aparecen en sus registros. El jugador asumirá el papel de un cadete explorador y trabajará junto a IRIS, el sistema de asistencia de la estación.

El jugador tendrá que elegir una misión, ingresar a una realidad, recorrer mapas, descubrir zonas, escanear señales, administrar energía y estabilidad y decidir cuándo continuar o retirarse. Las amenazas del mapa, representadas inicialmente por zombies, obligarán a observar el entorno y decidir si conviene avanzar o combatir.

La motivación para continuar será descubrir qué originó las anomalías, completar expediciones, mejorar el registro del explorador y desbloquear nuevas misiones y realidades. La progresión debe apoyarse en resultados visibles: sectores cartografiados, informes de escaneo, estado del cadete y misiones completadas.

## 2. Relación con el proyecto existente

La propuesta no reemplaza las mecánicas de H3. Las convierte en una experiencia visual:

| Código existente | Experiencia gráfica propuesta |
|---|---|
| `Cadete` | Perfil del explorador con energía y estabilidad en barras. |
| `Mision01` | Formulario de identificación y confirmación del protocolo. |
| `SistemaMision02` | Pantalla de misión con objetivos, escaneos y análisis de anomalía. |
| `RegistroEscaneo` | Historial visual de lecturas con sector, fecha y resultado. |
| `SistemaMapas` | Selector de realidades disponibles. |
| `RealidadMapa` | Mapa interactivo con posición, sectores descubiertos, vida y amenazas. |
| `Zombie` | Enemigo visible en el mapa, con indicador de vida y comportamiento de persecución. |
| `NexusClient` / `NexusServer` | Módulo de comunicación entre instancias, accesible desde una sección de conexión. |
| `ProtocoloExpedicion` | Comparación o ejecución de expediciones con dos cadetes. |

## 3. Ciclo principal de juego

1. El jugador inicia NEXUS y ve el menú principal.
2. Crea o selecciona su perfil de cadete.
3. Consulta las misiones disponibles y selecciona una.
4. IRIS presenta el contexto, los objetivos y los riesgos.
5. El jugador entra en una realidad y explora el mapa.
6. Al moverse descubre sectores; puede escanear, encontrar señales o enfrentarse a zombies.
7. Cada acción puede modificar energía, estabilidad, vida, mapa o registros.
8. El jugador completa los objetivos y decide regresar o continuar explorando.
9. Al volver al punto de extracción, confirma el cierre de la expedición.
10. El sistema registra el resultado, actualiza el progreso y habilita el siguiente contenido cuando corresponda.

## 4. Mecánicas y reglas

### 4.1 Exploradores
El cadete conserva nombre, edad, realidad asignada, energía y estabilidad. En H3, energía y estabilidad se mantienen entre 0 y 100. Las operaciones se realizan mediante métodos de `Cadete`, que validan cantidades y evitan superar el máximo o consumir energía insuficiente.

En la versión gráfica, el perfil se mostrará en una tarjeta fija. Las barras cambiarán después de cada acción y un mensaje explicará el efecto. En una evolución posterior podrán existir varios perfiles guardados; eso requiere persistencia y no está implementado todavía.

### 4.2 Mapas y movimiento
H3 contiene las realidades `IRIS-07`, `IRIS-12` e `IRIS-21`, administradas por `SistemaMapas`. `RealidadMapa` utiliza una matriz de caracteres, posición del explorador, sectores descubiertos y obstáculos. El movimiento actual usa W/A/S/D; las ruinas bloquean el paso y el mapa revela progresivamente el área cercana.

La interfaz futura presentará el mapa en un panel central. Los controles de teclado seguirán disponibles y se añadirán botones de dirección para facilitar el uso. Las celdas desconocidas tendrán un aspecto distinto de las exploradas; los obstáculos, el cadete y los enemigos usarán símbolos o sprites diferenciados.

### 4.3 Energía, estabilidad y vida
- **Energía:** recurso del cadete. La Misión 02 consume energía al escanear y analizar; existe una acción de recuperación.
- **Estabilidad:** representa la condición del cadete frente a la inmersión. La misión puede reducirla o recuperarla.
- **Vida:** en los mapas, `RealidadMapa` administra la vida del explorador; el contacto con un zombie causa daño.

La futura interfaz mostrará estos valores por separado para no confundir recursos distintos. Las reglas exactas de recuperación, daño y límites deberán mantenerse centralizadas en la lógica del juego, no duplicarse en los formularios.

### 4.4 Misiones y escaneos
La Misión 01 registra la identidad del cadete y confirma el protocolo. La Misión 02 solicita escanear tres sectores y después analizar la anomalía. Cada escaneo crea un `RegistroEscaneo` con número, sector, lectura y fecha. La pantalla de misión mostrará objetivos pendientes y completados, además de una lista de lecturas.

### 4.5 Amenazas y combate
Los `Zombie` tienen nombre, vida y coordenadas. En los mapas se ocultan hasta revelar su sector, avanzan hacia el explorador cada dos turnos y causan daño cuando lo alcanzan. El ataque actual se realiza con F y afecta a un zombie adyacente. La futura interfaz mostrará la amenaza detectada, su vida y una indicación de las acciones disponibles.

### 4.6 Inventario
El código H3 entregado no contiene todavía una clase ni un sistema de inventario persistente. Por eso, el inventario visual es una mecánica propuesta para una etapa posterior, no una función ya implementada. Se propone que permita consultar objetos encontrados, cantidades, descripción y uso permitido. Los objetos consumibles deberán actualizar el estado del cadete a través de la lógica del juego.

## 5. Diseño de pantallas

Los siguientes wireframes describen formularios previstos. Son bocetos de distribución, no interfaces ya programadas.

### 5.1 Menú principal — `FrmMenuPrincipal`

```text
┌──────────────────────────────────────────────────────────────────────┐
│ NEXUS                                             AÑO 2297  [IRIS ●] │
│                                                                      │
│                         N E X U S                                    │
│                EXPLORACIÓN DE REALIDADES                             │
│                                                                      │
│                  [ INICIAR / CONTINUAR ]                             │
│                  [ SELECCIONAR CADETE ]                              │
│                  [ ARCHIVO DE MISIONES ]                             │
│                  [ MAPAS DE REALIDADES ]                             │
│                  [ CONFIGURACIÓN ]                                   │
│                  [ SALIR ]                                           │
│                                                                      │
│ Estado del sistema: OPERATIVO                                        │
└──────────────────────────────────────────────────────────────────────┘
```

**Elementos:** logotipo, año narrativo, estado de IRIS y botones de navegación. “Iniciar/Continuar” abre selección de cadete y luego misiones. “Mapas” permite consultar realidades descubiertas sin iniciar una expedición.

### 5.2 Exploración — `FrmExploracion`

```text
┌──────────────────────────────────────────────────────────────────────┐
│ NEXUS / EXPEDICIÓN: RASTRO ANÓMALO             [PAUSA] [ABANDONAR]   │
├──────────────────────────────────────────────────────────────────────┤
│ CADETE: ARIADNA   ENERGÍA ███████░  ESTABILIDAD ██████░  VIDA ██████ │
├───────────────────────────────────────┬──────────────────────────────┤
│                                       │ IRIS // REGISTRO             │
│       MAPA DE LA REALIDAD             │ Señal irregular detectada.   │
│                                       │                              │
│       ? ? ▓ ▓ ? ?                     │ Amenazas: 1 zombie activo    │
│       ? . . . ▓ ?                     │ Sector actual: C-04         │
│       ? . @ . . ?                     │                              │
│       ? . . Z . ?                     │ [ ESCANEAR ] [ INTERACTUAR ] │
│       ? ? ? ? ? ?                     │ [ INVENTARIO ] [ OBJETIVOS ] │
│                                       │                              │
├───────────────────────────────────────┴──────────────────────────────┤
│ Mover: W A S D / flechas     Escanear: E     Atacar: F     [VOLVER] │
└──────────────────────────────────────────────────────────────────────┘
```

**Elementos:** mapa central, estado del cadete, panel de IRIS, amenaza detectada, sector actual y acciones contextuales. La tecla y el botón deben ejecutar la misma operación para evitar reglas distintas.

### 5.3 Misiones — `FrmMisiones`

```text
┌──────────────────────────────────────────────────────────────────────┐
│ NEXUS / ARCHIVO DE MISIONES                              [VOLVER]   │
├───────────────────────────────┬──────────────────────────────────────┤
│ MISIONES                      │ MISIÓN 02: RASTRO ANÓMALO           │
│                               │                                      │
│ [01] Protocolo de inmersión    │ Estado: DISPONIBLE / EN CURSO       │
│ [02] Rastro anómalo            │ Realidad: Laboratorio Sellado       │
│ [03] Próxima señal             │                                      │
│                               │ OBJETIVOS                            │
│                               │ [✓] Identidad confirmada             │
│                               │ [ ] Escanear sector 1                │
│                               │ [ ] Escanear sector 2                │
│                               │ [ ] Escanear sector 3                │
│                               │ [ ] Analizar anomalía                │
│                               │                                      │
│                               │ [ VER INFORME ] [ INICIAR / SEGUIR ] │
└───────────────────────────────┴──────────────────────────────────────┘
```

**Elementos:** listado de misiones, descripción, estado, realidad asignada, objetivos y acceso al informe. Los objetivos deben reflejar el estado real devuelto por la lógica, no cambiarse solo por pulsar un botón.

### 5.4 Cadete e inventario — `FrmCadeteInventario`

```text
┌──────────────────────────────────────────────────────────────────────┐
│ NEXUS / PERFIL DEL CADETE                               [VOLVER]   │
├───────────────────────────────┬──────────────────────────────────────┤
│ PERFIL                        │ INVENTARIO                           │
│                               │                                      │
│       [ RETRATO ]             │ OBJETO              CANT.  ESTADO    │
│                               │ Analizador            1    Disponible│
│ Nombre: Ariadna               │ Célula energética     2    Disponible│
│ Edad: 21                      │ Módulo de defensa     1    Disponible│
│ Realidad: IRIS-07             │                                      │
│                               │ [ DETALLES ] [ UTILIZAR ] [ DESCARTAR]│
│ Energía     ███████░  80/100  │                                      │
│ Estabilidad ██████░░  65/100  │ Historial de objetos y hallazgos     │
│ Vida        ███████░  75/100  │                                      │
│                               │                                      │
└───────────────────────────────┴──────────────────────────────────────┘
```

**Elementos:** identidad, barras de estado, lista de objetos, cantidades, detalles y acciones. El inventario mostrado es una propuesta futura; la base H3 no incluye aún la colección de objetos.

## 6. Navegación entre pantallas

```mermaid
flowchart TD
    A[Menú principal] --> B[Seleccionar / crear cadete]
    B --> C[Archivo de misiones]
    C --> D[Briefing de misión]
    D --> E[Exploración del mapa]
    E --> F[Escanear / amenaza / evento]
    F --> E
    E --> G[Perfil e inventario]
    G --> E
    E --> H[Objetivos de misión]
    H --> E
    E --> I[Regresar a extracción]
    I --> J[Resumen de expedición]
    J --> C
    A --> K[Mapas de realidades]
    A --> L[Configuración]
```

## 7. Experiencia de usuario

- **Legibilidad:** usar tipografía clara, tamaño suficiente y contraste alto. No depender únicamente del color para comunicar peligro o estado.
- **Jerarquía visual:** energía, estabilidad, vida y objetivo activo deben permanecer visibles durante la exploración.
- **Consistencia:** mantener los mismos nombres, iconos, colores y ubicación de botones en todos los formularios.
- **Navegación:** cada pantalla secundaria debe ofrecer una ruta clara para volver; las acciones destructivas o de abandono deben pedir confirmación.
- **Retroalimentación:** después de escanear, moverse, recibir daño o usar un objeto, IRIS debe informar qué ocurrió y qué cambió.
- **Prevención de errores:** deshabilitar acciones no disponibles y explicar el motivo; validar también en la lógica del juego.
- **Accesibilidad:** permitir teclado además del ratón, etiquetas descriptivas, foco visible y no transmitir información solo mediante colores.
- **Rendimiento:** evitar bloquear el hilo de interfaz durante comunicaciones o consultas a SQL Server; las operaciones lentas deberán ejecutarse de forma asíncrona cuando corresponda.

## 8. Alcance y restricciones

### Prioritario para la primera versión gráfica
1. Menú principal y navegación entre formularios.
2. Perfil del cadete conectado a la clase `Cadete`.
3. Pantalla de misiones que represente Misión 01 y Misión 02.
4. Mapa interactivo basado en `RealidadMapa` y `SistemaMapas`.
5. Visualización de escaneos, energía, estabilidad, vida y zombies.
6. Guardado y recuperación de perfil y progreso en SQL Server.

### Opcional para etapas posteriores
- Inventario con objetos utilizables y equipamiento.
- Animaciones, efectos de sonido y escenas cinemáticas.
- Nuevos tipos de enemigos y comportamiento avanzado.
- Cooperativo o expediciones conectadas entre equipos.
- Editor de mapas y sistema de logros.

### Restricciones
- Mantener C# como lenguaje principal, Windows Forms como interfaz de escritorio y SQL Server como base de datos de la evolución solicitada.
- Reutilizar las reglas existentes; los formularios no deben duplicar la lógica de `Cadete`, `SistemaMision02` o `RealidadMapa`.
- No afirmar que el inventario, el guardado SQL o la interfaz gráfica ya existen en H3.
- Mantener la versión de consola funcional mientras se construye la interfaz gráfica.
- No guardar contraseñas en texto plano; si se incorpora autenticación, usar almacenamiento seguro de credenciales.
- Definir qué datos son progreso permanente y cuáles son estado temporal de una expedición.
