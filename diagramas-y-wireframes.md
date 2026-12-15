# Evidencias de diseño: diagramas y wireframes

Estos diagramas forman parte de la propuesta conceptual de la futura versión Windows Forms. No son capturas de una aplicación ya implementada. GitHub puede representar los diagramas Mermaid directamente en archivos Markdown.

## 1. Ciclo principal de juego

```mermaid
flowchart TD
    A[Iniciar NEXUS] --> B[Seleccionar cadete]
    B --> C[Consultar misiones]
    C --> D[Leer briefing]
    D --> E[Ingresar a una realidad]
    E --> F[Explorar mapa]
    F --> G{¿Qué ocurre?}
    G -->|Sector nuevo| H[Revelar zona]
    G -->|Señal| I[Escanear y registrar lectura]
    G -->|Zombie| J[Evitar o atacar]
    G -->|Sin hallazgo| K[Actualizar turno]
    H --> L[Actualizar estado y objetivos]
    I --> L
    J --> L
    K --> L
    L --> M{¿Objetivos cumplidos?}
    M -->|No| F
    M -->|Sí| N[Regresar a extracción]
    N --> O[Guardar resultado]
    O --> P[Actualizar progreso]
```

## 2. Arquitectura de la solución futura

```mermaid
flowchart LR
    UI[Windows Forms] --> APP[Servicios de aplicación]
    APP --> CORE[Dominio NEXUS]
    APP --> REPO[Interfaces de repositorio]
    REPO --> INF[Implementación SQL]
    INF --> DB[(SQL Server)]
    CORE --> APP
```

## 3. Navegación de formularios

```mermaid
flowchart TD
    Menu[Menú principal] --> Cadete[Perfil / selección de cadete]
    Cadete --> Misiones[Archivo de misiones]
    Misiones --> Briefing[Briefing]
    Briefing --> Juego[Exploración]
    Juego --> Inventario[Cadete e inventario]
    Inventario --> Juego
    Juego --> Objetivos[Objetivos / historial de escaneos]
    Objetivos --> Juego
    Juego --> Resumen[Resumen de expedición]
    Resumen --> Misiones
    Menu --> Mapas[Catálogo de realidades]
```

## 4. Wireframe: menú principal

```text
┌────────────────────────────────────────────────────────────────┐
│ NEXUS                                             IRIS: ONLINE │
│                                                                │
│                         N E X U S                              │
│                EXPLORACIÓN DE REALIDADES                       │
│                                                                │
│                 [ INICIAR / CONTINUAR ]                        │
│                 [ SELECCIONAR CADETE ]                         │
│                 [ MISIONES ]                                   │
│                 [ MAPAS ]                                      │
│                 [ CONFIGURACIÓN ]                              │
│                 [ SALIR ]                                      │
│                                                                │
└────────────────────────────────────────────────────────────────┘
```

## 5. Wireframe: exploración

```text
┌────────────────────────────────────────────────────────────────┐
│ EXPEDICIÓN: RASTRO ANÓMALO                    [PAUSA] [SALIR] │
│ CADETE: ARIADNA  ENERGÍA ██████  ESTABILIDAD █████  VIDA ████ │
├────────────────────────────────────┬───────────────────────────┤
│                                    │ IRIS                      │
│             MAPA                   │ Lectura: señal irregular  │
│                                    │ Sector: C-04              │
│       ? ? ▓ ? ?                    │ Amenazas: 1               │
│       ? . . . ?                    │                           │
│       ? . @ . Z                    │ [ESCANEAR]                │
│       ? ? ? ? ?                    │ [ATACAR] [INVENTARIO]      │
│                                    │ [OBJETIVOS]               │
├────────────────────────────────────┴───────────────────────────┤
│ W/A/S/D o flechas: mover | E: escanear | F: atacar             │
└────────────────────────────────────────────────────────────────┘
```

## 6. Wireframe: misiones

```text
┌────────────────────────────────────────────────────────────────┐
│ ARCHIVO DE MISIONES                              [VOLVER]     │
├─────────────────────────┬──────────────────────────────────────┤
│ [01] Protocolo inmersión│ MISIÓN 02: RASTRO ANÓMALO            │
│ [02] Rastro anómalo     │ Estado: EN CURSO                     │
│ [03] Próxima señal      │                                      │
│                         │ [✓] Identidad confirmada             │
│                         │ [ ] Escanear sector 1                │
│                         │ [ ] Escanear sector 2                │
│                         │ [ ] Escanear sector 3                │
│                         │ [ ] Analizar anomalía                │
│                         │                                      │
│                         │ [INICIAR / CONTINUAR] [INFORME]      │
└─────────────────────────┴──────────────────────────────────────┘
```

## 7. Wireframe: cadete e inventario

```text
┌────────────────────────────────────────────────────────────────┐
│ PERFIL DEL CADETE                               [VOLVER]      │
├─────────────────────────┬──────────────────────────────────────┤
│        [RETRATO]        │ INVENTARIO (MÓDULO FUTURO)           │
│                         │ Objeto             Cantidad          │
│ Nombre: Ariadna         │ Analizador             1             │
│ Edad: 21                │ Célula energética      2             │
│ Realidad: IRIS-07       │ Módulo defensa        1             │
│                         │                                      │
│ Energía     ██████      │ [DETALLES] [UTILIZAR] [DESCARTAR]    │
│ Estabilidad █████       │                                      │
│ Vida        ██████      │ Historial de objetos                 │
└─────────────────────────┴──────────────────────────────────────┘
```

## 8. Notas de diseño

- `@` representa al cadete, `Z` a un zombie, `▓` un obstáculo y `?` un sector no descubierto en los wireframes.
- Los valores y nombres de cadete usados en los bocetos son ilustrativos.
- El inventario se identifica como módulo futuro porque no existe en el código H3 analizado.
- La distribución final puede variar durante la implementación, pero debe conservar la navegación y la información esencial descritas en `diseno-del-juego.md`.
