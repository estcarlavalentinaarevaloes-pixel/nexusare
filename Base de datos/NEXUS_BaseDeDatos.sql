/* ============================================================
   NEXUS - Base de datos para SQL Server
   Ejecutar completo en SQL Server Management Studio (F5).
   Crea la base NEXUS, las tablas y los procedimientos (CRUD).
   Requiere SQL Server 2016 SP1 o superior (CREATE OR ALTER).
   ============================================================ */

IF DB_ID('NEXUS') IS NULL
    CREATE DATABASE NEXUS;
GO

USE NEXUS;
GO

/* ===================== TABLAS ===================== */

IF OBJECT_ID('dbo.Exploradores') IS NULL
CREATE TABLE dbo.Exploradores (
    Id                 INT IDENTITY(1,1) CONSTRAINT PK_Exploradores PRIMARY KEY,
    Nombre             NVARCHAR(20)  NOT NULL CONSTRAINT UQ_Exploradores_Nombre UNIQUE,
    Edad               INT           NOT NULL CONSTRAINT CK_Exploradores_Edad CHECK (Edad BETWEEN 5 AND 99),
    PasswordHash       VARCHAR(100)  NOT NULL,
    Salt               VARCHAR(50)   NOT NULL,
    NivelDesbloqueado  INT           NOT NULL CONSTRAINT DF_Exploradores_Nivel DEFAULT 1
                                     CONSTRAINT CK_Exploradores_Nivel CHECK (NivelDesbloqueado BETWEEN 1 AND 3),
    ZombiesEliminados  INT           NOT NULL CONSTRAINT DF_Exploradores_Kills DEFAULT 0,
    PartidasFallidas   INT           NOT NULL CONSTRAINT DF_Exploradores_Fallidas DEFAULT 0,
    FechaRegistro      DATETIME2     NOT NULL CONSTRAINT DF_Exploradores_Fecha DEFAULT SYSDATETIME()
);
GO

IF OBJECT_ID('dbo.ProgresoRealidad') IS NULL
CREATE TABLE dbo.ProgresoRealidad (
    ExploradorId  INT         NOT NULL,
    Realidad      INT         NOT NULL CONSTRAINT CK_Progreso_Realidad CHECK (Realidad BETWEEN 1 AND 3),
    Estado        VARCHAR(12) NOT NULL CONSTRAINT DF_Progreso_Estado DEFAULT 'Bloqueada'
                              CONSTRAINT CK_Progreso_Estado CHECK (Estado IN ('Bloqueada','Disponible','En progreso','Completada')),
    MejorKills    INT         NOT NULL CONSTRAINT DF_Progreso_Mejor DEFAULT 0,
    Intentos      INT         NOT NULL CONSTRAINT DF_Progreso_Intentos DEFAULT 0,
    CONSTRAINT PK_ProgresoRealidad PRIMARY KEY (ExploradorId, Realidad),
    CONSTRAINT FK_Progreso_Explorador FOREIGN KEY (ExploradorId)
        REFERENCES dbo.Exploradores(Id) ON DELETE CASCADE
);
GO

IF OBJECT_ID('dbo.Partidas') IS NULL
CREATE TABLE dbo.Partidas (
    Id            INT IDENTITY(1,1) CONSTRAINT PK_Partidas PRIMARY KEY,
    ExploradorId  INT         NOT NULL,
    Realidad      INT         NOT NULL CONSTRAINT CK_Partidas_Realidad CHECK (Realidad BETWEEN 1 AND 3),
    Resultado     VARCHAR(12) NOT NULL CONSTRAINT CK_Partidas_Resultado CHECK (Resultado IN ('Victoria','Derrota','Desconexion')),
    Kills         INT         NOT NULL CONSTRAINT DF_Partidas_Kills DEFAULT 0,
    Fecha         DATETIME2   NOT NULL CONSTRAINT DF_Partidas_Fecha DEFAULT SYSDATETIME(),
    CONSTRAINT FK_Partidas_Explorador FOREIGN KEY (ExploradorId)
        REFERENCES dbo.Exploradores(Id) ON DELETE CASCADE
);
GO

/* ===================== EXPLORADORES (CRUD) ===================== */

-- CREATE: devuelve (Ok, Id). Ok = 0 si el nombre ya existe.
CREATE OR ALTER PROCEDURE dbo.usp_Explorador_Registrar
    @Nombre       NVARCHAR(20),
    @Edad         INT,
    @PasswordHash VARCHAR(100),
    @Salt         VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF EXISTS (SELECT 1 FROM dbo.Exploradores WHERE Nombre = @Nombre)
    BEGIN
        SELECT CAST(0 AS BIT) AS Ok, CAST(0 AS INT) AS Id;
        RETURN;
    END

    BEGIN TRAN;

    INSERT INTO dbo.Exploradores (Nombre, Edad, PasswordHash, Salt)
    VALUES (@Nombre, @Edad, @PasswordHash, @Salt);

    DECLARE @Id INT = SCOPE_IDENTITY();

    -- La Realidad 1 empieza disponible; las demás bloqueadas.
    INSERT INTO dbo.ProgresoRealidad (ExploradorId, Realidad, Estado)
    VALUES (@Id, 1, 'Disponible'),
           (@Id, 2, 'Bloqueada'),
           (@Id, 3, 'Bloqueada');

    COMMIT;

    SELECT CAST(1 AS BIT) AS Ok, @Id AS Id;
END
GO

-- READ (login): datos del explorador + hash y sal para validar la contraseña.
CREATE OR ALTER PROCEDURE dbo.usp_Explorador_ObtenerCredenciales
    @Nombre NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Nombre, Edad, NivelDesbloqueado, ZombiesEliminados, PartidasFallidas,
           PasswordHash, Salt
    FROM dbo.Exploradores
    WHERE Nombre = @Nombre;
END
GO

-- READ: un explorador por Id.
CREATE OR ALTER PROCEDURE dbo.usp_Explorador_Obtener
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Nombre, Edad, NivelDesbloqueado, ZombiesEliminados, PartidasFallidas
    FROM dbo.Exploradores
    WHERE Id = @Id;
END
GO

-- READ: todos los exploradores.
CREATE OR ALTER PROCEDURE dbo.usp_Explorador_Listar
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Nombre, Edad, NivelDesbloqueado, ZombiesEliminados, PartidasFallidas
    FROM dbo.Exploradores
    ORDER BY ZombiesEliminados DESC, Nombre;
END
GO

-- UPDATE
CREATE OR ALTER PROCEDURE dbo.usp_Explorador_Actualizar
    @Id   INT,
    @Edad INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Exploradores SET Edad = @Edad WHERE Id = @Id;
END
GO

-- DELETE (borra también su progreso y sus partidas por ON DELETE CASCADE)
CREATE OR ALTER PROCEDURE dbo.usp_Explorador_Eliminar
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.Exploradores WHERE Id = @Id;
END
GO

/* ===================== PROGRESO Y PARTIDAS ===================== */

-- READ: estado de las tres realidades del explorador.
CREATE OR ALTER PROCEDURE dbo.usp_Progreso_Listar
    @ExploradorId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Realidad, Estado, MejorKills, Intentos
    FROM dbo.ProgresoRealidad
    WHERE ExploradorId = @ExploradorId
    ORDER BY Realidad;
END
GO

-- CREATE: guarda una partida (Victoria / Derrota / Desconexion), actualiza el progreso,
-- desbloquea la siguiente realidad si ganó y devuelve el explorador actualizado.
CREATE OR ALTER PROCEDURE dbo.usp_Partida_Registrar
    @ExploradorId INT,
    @Realidad     INT,
    @Resultado    VARCHAR(12),
    @Kills        INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRAN;

    INSERT INTO dbo.Partidas (ExploradorId, Realidad, Resultado, Kills)
    VALUES (@ExploradorId, @Realidad, @Resultado, @Kills);

    UPDATE dbo.ProgresoRealidad
    SET Intentos   = Intentos + 1,
        MejorKills = CASE WHEN @Kills > MejorKills THEN @Kills ELSE MejorKills END,
        Estado     = CASE WHEN @Resultado = 'Victoria' THEN 'Completada'
                          WHEN Estado = 'Completada'   THEN 'Completada'
                          ELSE 'En progreso' END
    WHERE ExploradorId = @ExploradorId AND Realidad = @Realidad;

    IF @Resultado = 'Victoria' AND @Realidad < 3
    BEGIN
        UPDATE dbo.ProgresoRealidad
        SET Estado = 'Disponible'
        WHERE ExploradorId = @ExploradorId
          AND Realidad = @Realidad + 1
          AND Estado = 'Bloqueada';
    END

    UPDATE dbo.Exploradores
    SET ZombiesEliminados = ZombiesEliminados + @Kills,
        PartidasFallidas  = PartidasFallidas + CASE WHEN @Resultado = 'Derrota' THEN 1 ELSE 0 END,
        NivelDesbloqueado = CASE WHEN @Resultado = 'Victoria'
                                  AND @Realidad < 3
                                  AND @Realidad + 1 > NivelDesbloqueado
                                 THEN @Realidad + 1
                                 ELSE NivelDesbloqueado END
    WHERE Id = @ExploradorId;

    COMMIT;

    SELECT Id, Nombre, Edad, NivelDesbloqueado, ZombiesEliminados, PartidasFallidas
    FROM dbo.Exploradores
    WHERE Id = @ExploradorId;
END
GO

-- READ: últimas partidas del explorador.
CREATE OR ALTER PROCEDURE dbo.usp_Partida_Ultimas
    @ExploradorId INT,
    @Cantidad     INT = 6
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (@Cantidad) Fecha, Realidad, Resultado, Kills
    FROM dbo.Partidas
    WHERE ExploradorId = @ExploradorId
    ORDER BY Id DESC;
END
GO

PRINT 'Base de datos NEXUS lista.';
GO
