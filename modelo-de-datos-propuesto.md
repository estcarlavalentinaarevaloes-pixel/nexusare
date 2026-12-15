# Modelo de datos propuesto — SQL Server

## 1. Propósito

Guardar información que hoy se pierde al cerrar la aplicación: perfiles de cadetes, partidas, misiones completadas y registros de escaneo. El modelo también deja preparado el espacio para inventario, aunque esa mecánica todavía no existe en el código H3.

## 2. Principios

- Usar claves primarias para identificar registros.
- Relacionar tablas mediante claves foráneas.
- Evitar repetir nombre de misión, cadete o realidad en cada registro cuando basta guardar su identificador.
- Guardar fechas en formato `datetime2`.
- Usar restricciones `CHECK` para rangos como energía y estabilidad.
- Guardar únicamente el progreso necesario para reanudar una partida.
- No almacenar contraseñas en texto plano.

## 3. Entidades propuestas

| Tabla | Propósito | Campos principales |
|---|---|---|
| `Cadete` | Perfil del explorador | `CadeteId` PK, `Nombre`, `Edad`, `Energia`, `Estabilidad`, `FechaCreacion` |
| `Realidad` | Catálogo de mapas | `RealidadId` PK, `Codigo`, `Nombre`, `Descripcion` |
| `Mision` | Catálogo de misiones | `MisionId` PK, `Codigo`, `Nombre`, `Descripcion`, `Orden` |
| `Partida` | Expedición iniciada por un cadete | `PartidaId` PK, `CadeteId` FK, `MisionId` FK, `RealidadId` FK, `Estado`, `FechaInicio`, `FechaFin`, `VidaActual`, `EnergiaActual`, `EstabilidadActual`, `PosicionFila`, `PosicionColumna` |
| `ObjetivoMision` | Objetivos que componen una misión | `ObjetivoId` PK, `MisionId` FK, `Descripcion`, `Orden` |
| `ProgresoObjetivo` | Cumplimiento de objetivos en una partida | `ProgresoId` PK, `PartidaId` FK, `ObjetivoId` FK, `Completado`, `FechaCompletado` |
| `RegistroEscaneo` | Lecturas generadas durante la partida | `EscaneoId` PK, `PartidaId` FK, `Numero`, `Sector`, `Lectura`, `Fecha` |
| `Objeto` | Catálogo futuro de objetos | `ObjetoId` PK, `Nombre`, `Descripcion`, `Tipo`, `Valor` |
| `InventarioPartida` | Cantidad de objetos en una partida | `InventarioId` PK, `PartidaId` FK, `ObjetoId` FK, `Cantidad` |
| `EstadoEnemigo` | Estado de enemigos si se permite reanudar combate | `EstadoEnemigoId` PK, `PartidaId` FK, `Tipo`, `Nombre`, `Vida`, `Fila`, `Columna`, `Activo` |

## 4. Diagrama entidad-relación

```mermaid
erDiagram
    CADETE ||--o{ PARTIDA : inicia
    MISION ||--o{ PARTIDA : corresponde
    REALIDAD ||--o{ PARTIDA : ocurre_en
    MISION ||--o{ OBJETIVO_MISION : contiene
    PARTIDA ||--o{ PROGRESO_OBJETIVO : registra
    OBJETIVO_MISION ||--o{ PROGRESO_OBJETIVO : se_cumple
    PARTIDA ||--o{ REGISTRO_ESCANEO : genera
    PARTIDA ||--o{ INVENTARIO_PARTIDA : posee
    OBJETO ||--o{ INVENTARIO_PARTIDA : integra
    PARTIDA ||--o{ ESTADO_ENEMIGO : conserva
```

## 5. Relaciones y cardinalidad

- Un cadete puede tener muchas partidas; cada partida pertenece a un cadete.
- Una misión puede aparecer en muchas partidas; cada partida selecciona una misión.
- Una realidad puede ser utilizada por muchas partidas.
- Una misión contiene varios objetivos.
- Una partida registra el progreso de sus objetivos.
- Una partida puede generar muchos escaneos.
- Una partida puede tener varias filas de inventario; cada fila referencia un objeto del catálogo.
- Una partida puede conservar el estado de varios enemigos si se decide permitir reanudar el combate exactamente donde se dejó.

## 6. Ejemplo de estructura SQL inicial

El siguiente DDL es una propuesta inicial, no una base de datos ya conectada al programa. Puede ampliarse al implementar el sistema.

```sql
CREATE DATABASE NEXUS_DB;
GO
USE NEXUS_DB;
GO

CREATE TABLE Cadete (
    CadeteId INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(80) NOT NULL,
    Edad TINYINT NOT NULL CHECK (Edad BETWEEN 16 AND 100),
    Energia TINYINT NOT NULL DEFAULT 100 CHECK (Energia BETWEEN 0 AND 100),
    Estabilidad TINYINT NOT NULL DEFAULT 100 CHECK (Estabilidad BETWEEN 0 AND 100),
    FechaCreacion DATETIME2 NOT NULL DEFAULT SYSDATETIME()
);

CREATE TABLE Realidad (
    RealidadId INT IDENTITY(1,1) PRIMARY KEY,
    Codigo NVARCHAR(20) NOT NULL UNIQUE,
    Nombre NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(300) NULL
);

CREATE TABLE Mision (
    MisionId INT IDENTITY(1,1) PRIMARY KEY,
    Codigo NVARCHAR(20) NOT NULL UNIQUE,
    Nombre NVARCHAR(120) NOT NULL,
    Descripcion NVARCHAR(500) NULL,
    Orden INT NOT NULL
);

CREATE TABLE Partida (
    PartidaId BIGINT IDENTITY(1,1) PRIMARY KEY,
    CadeteId INT NOT NULL,
    MisionId INT NOT NULL,
    RealidadId INT NOT NULL,
    Estado NVARCHAR(20) NOT NULL CHECK (Estado IN ('EnCurso','Completada','Fallida','Abandonada')),
    FechaInicio DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    FechaFin DATETIME2 NULL,
    VidaActual TINYINT NOT NULL DEFAULT 100 CHECK (VidaActual BETWEEN 0 AND 100),
    EnergiaActual TINYINT NOT NULL CHECK (EnergiaActual BETWEEN 0 AND 100),
    EstabilidadActual TINYINT NOT NULL CHECK (EstabilidadActual BETWEEN 0 AND 100),
    PosicionFila INT NOT NULL DEFAULT 0,
    PosicionColumna INT NOT NULL DEFAULT 0,
    CONSTRAINT FK_Partida_Cadete FOREIGN KEY (CadeteId) REFERENCES Cadete(CadeteId),
    CONSTRAINT FK_Partida_Mision FOREIGN KEY (MisionId) REFERENCES Mision(MisionId),
    CONSTRAINT FK_Partida_Realidad FOREIGN KEY (RealidadId) REFERENCES Realidad(RealidadId)
);

CREATE TABLE ObjetivoMision (
    ObjetivoId INT IDENTITY(1,1) PRIMARY KEY,
    MisionId INT NOT NULL,
    Descripcion NVARCHAR(250) NOT NULL,
    Orden INT NOT NULL,
    CONSTRAINT FK_Objetivo_Mision FOREIGN KEY (MisionId) REFERENCES Mision(MisionId)
);

CREATE TABLE ProgresoObjetivo (
    ProgresoId BIGINT IDENTITY(1,1) PRIMARY KEY,
    PartidaId BIGINT NOT NULL,
    ObjetivoId INT NOT NULL,
    Completado BIT NOT NULL DEFAULT 0,
    FechaCompletado DATETIME2 NULL,
    CONSTRAINT FK_Progreso_Partida FOREIGN KEY (PartidaId) REFERENCES Partida(PartidaId),
    CONSTRAINT FK_Progreso_Objetivo FOREIGN KEY (ObjetivoId) REFERENCES ObjetivoMision(ObjetivoId),
    CONSTRAINT UQ_Progreso_Partida_Objetivo UNIQUE (PartidaId, ObjetivoId)
);

CREATE TABLE RegistroEscaneo (
    EscaneoId BIGINT IDENTITY(1,1) PRIMARY KEY,
    PartidaId BIGINT NOT NULL,
    Numero INT NOT NULL,
    Sector NVARCHAR(100) NOT NULL,
    Lectura NVARCHAR(500) NOT NULL,
    Fecha DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT FK_Escaneo_Partida FOREIGN KEY (PartidaId) REFERENCES Partida(PartidaId),
    CONSTRAINT UQ_Escaneo_Partida_Numero UNIQUE (PartidaId, Numero)
);

CREATE TABLE Objeto (
    ObjetoId INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(80) NOT NULL UNIQUE,
    Descripcion NVARCHAR(250) NULL,
    Tipo NVARCHAR(30) NOT NULL,
    Valor INT NOT NULL DEFAULT 0
);

CREATE TABLE InventarioPartida (
    InventarioId BIGINT IDENTITY(1,1) PRIMARY KEY,
    PartidaId BIGINT NOT NULL,
    ObjetoId INT NOT NULL,
    Cantidad INT NOT NULL CHECK (Cantidad >= 0),
    CONSTRAINT FK_Inventario_Partida FOREIGN KEY (PartidaId) REFERENCES Partida(PartidaId),
    CONSTRAINT FK_Inventario_Objeto FOREIGN KEY (ObjetoId) REFERENCES Objeto(ObjetoId),
    CONSTRAINT UQ_Inventario_Partida_Objeto UNIQUE (PartidaId, ObjetoId)
);
```

## 7. Estrategia para guardar y recuperar

### Guardar
1. Al iniciar una expedición, insertar una fila en `Partida` con cadete, misión, realidad, estado y fecha.
2. Al cambiar recursos o posición, actualizar el registro de la partida.
3. Al completar un escaneo, insertar `RegistroEscaneo` asociado a `PartidaId`.
4. Al completar un objetivo, actualizar o insertar `ProgresoObjetivo`.
5. Si el inventario se implementa, modificar `InventarioPartida` dentro de una transacción.
6. Al terminar, actualizar estado y fecha de finalización.

### Recuperar
1. Consultar partidas `EnCurso` del cadete seleccionado.
2. Recuperar recursos y posición de la partida.
3. Cargar objetivos y escaneos relacionados.
4. Recuperar inventario y estado de enemigos si esos módulos están activos.
5. Reconstruir el estado del dominio y mostrarlo en Windows Forms.

## 8. Consideraciones de integridad y seguridad

- Utilizar parámetros SQL o un ORM para evitar concatenar entradas del usuario en consultas.
- Ejecutar actualizaciones relacionadas en transacciones para evitar guardar una partida a medias.
- Mantener la cadena de conexión fuera del repositorio y limitar permisos del usuario de base de datos.
- Definir reglas de borrado; no eliminar en cascada una partida si se necesita conservar historial.
- Crear índices en claves foráneas y campos de búsqueda frecuentes.
- Aplicar migraciones o scripts versionados para mantener el esquema sincronizado.

## 9. Relación con las clases H3

`Cadete` alimenta la tabla `Cadete` y el estado actual de `Partida`. `SistemaMision02` genera los registros representados por `RegistroEscaneo` y actualiza el estado de misión. `RegistroEscaneo` se vincula a una partida para que las lecturas no queden mezcladas entre expediciones. `RealidadMapa` y `Zombie` requieren guardar posición y estado solo si se desea reanudar la exploración en el mismo punto. El inventario es una extensión futura porque no hay clase equivalente en el código actual.
