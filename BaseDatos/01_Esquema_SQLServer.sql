IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    CREATE TABLE [AspNetRoles] (
        [Id] nvarchar(450) NOT NULL,
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    CREATE TABLE [AspNetUsers] (
        [Id] nvarchar(450) NOT NULL,
        [Habilitado] bit NOT NULL,
        [UserName] nvarchar(256) NULL,
        [NormalizedUserName] nvarchar(256) NULL,
        [Email] nvarchar(256) NULL,
        [NormalizedEmail] nvarchar(256) NULL,
        [EmailConfirmed] bit NOT NULL,
        [PasswordHash] nvarchar(max) NULL,
        [SecurityStamp] nvarchar(max) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        [PhoneNumber] nvarchar(max) NULL,
        [PhoneNumberConfirmed] bit NOT NULL,
        [TwoFactorEnabled] bit NOT NULL,
        [LockoutEnd] datetimeoffset NULL,
        [LockoutEnabled] bit NOT NULL,
        [AccessFailedCount] int NOT NULL,
        CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    CREATE TABLE [Carreras] (
        [Id] int NOT NULL IDENTITY,
        [Codigo] nvarchar(20) NOT NULL,
        [Nombre] nvarchar(120) NOT NULL,
        [Descripcion] nvarchar(1000) NOT NULL,
        [Activa] bit NOT NULL,
        CONSTRAINT [PK_Carreras] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    CREATE TABLE [Docentes] (
        [Id] int NOT NULL IDENTITY,
        [Identificacion] nvarchar(30) NOT NULL,
        [Nombre] nvarchar(120) NOT NULL,
        [Correo] nvarchar(256) NOT NULL,
        [Telefono] nvarchar(max) NOT NULL,
        [Activo] bit NOT NULL,
        CONSTRAINT [PK_Docentes] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    CREATE TABLE [Periodos] (
        [Id] int NOT NULL IDENTITY,
        [Codigo] nvarchar(20) NOT NULL,
        [InicioMatricula] datetime2 NOT NULL,
        [FinMatricula] datetime2 NOT NULL,
        [LimiteRetiro] datetime2 NOT NULL,
        CONSTRAINT [PK_Periodos] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    CREATE TABLE [AspNetRoleClaims] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    CREATE TABLE [AspNetUserClaims] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    CREATE TABLE [AspNetUserLogins] (
        [LoginProvider] nvarchar(450) NOT NULL,
        [ProviderKey] nvarchar(450) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    CREATE TABLE [AspNetUserRoles] (
        [UserId] nvarchar(450) NOT NULL,
        [RoleId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    CREATE TABLE [AspNetUserTokens] (
        [UserId] nvarchar(450) NOT NULL,
        [LoginProvider] nvarchar(450) NOT NULL,
        [Name] nvarchar(450) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    CREATE TABLE [Cursos] (
        [Id] int NOT NULL IDENTITY,
        [Codigo] nvarchar(20) NOT NULL,
        [Nombre] nvarchar(120) NOT NULL,
        [Creditos] int NOT NULL,
        [CarreraId] int NOT NULL,
        [Activo] bit NOT NULL,
        CONSTRAINT [PK_Cursos] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Cursos_Carreras_CarreraId] FOREIGN KEY ([CarreraId]) REFERENCES [Carreras] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    CREATE TABLE [Estudiantes] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [Identificacion] nvarchar(30) NOT NULL,
        [Nombre] nvarchar(120) NOT NULL,
        [Telefono] nvarchar(20) NOT NULL,
        [Direccion] nvarchar(250) NOT NULL,
        [CarreraId] int NOT NULL,
        [Activo] bit NOT NULL,
        CONSTRAINT [PK_Estudiantes] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Estudiantes_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Estudiantes_Carreras_CarreraId] FOREIGN KEY ([CarreraId]) REFERENCES [Carreras] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    CREATE TABLE [Grupos] (
        [Id] int NOT NULL IDENTITY,
        [Codigo] nvarchar(20) NOT NULL,
        [CursoId] int NOT NULL,
        [DocenteId] int NOT NULL,
        [PeriodoId] int NOT NULL,
        [Cupo] int NOT NULL,
        [Activo] bit NOT NULL,
        CONSTRAINT [PK_Grupos] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Grupos_Cursos_CursoId] FOREIGN KEY ([CursoId]) REFERENCES [Cursos] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Grupos_Docentes_DocenteId] FOREIGN KEY ([DocenteId]) REFERENCES [Docentes] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Grupos_Periodos_PeriodoId] FOREIGN KEY ([PeriodoId]) REFERENCES [Periodos] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    CREATE TABLE [Matriculas] (
        [Id] int NOT NULL IDENTITY,
        [Numero] nvarchar(40) NOT NULL,
        [EstudianteId] int NOT NULL,
        [PeriodoId] int NOT NULL,
        [CarreraHistoricaId] int NOT NULL,
        [Fecha] datetime2 NOT NULL,
        [Estado] nvarchar(20) NOT NULL,
        CONSTRAINT [PK_Matriculas] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Matriculas_Carreras_CarreraHistoricaId] FOREIGN KEY ([CarreraHistoricaId]) REFERENCES [Carreras] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Matriculas_Estudiantes_EstudianteId] FOREIGN KEY ([EstudianteId]) REFERENCES [Estudiantes] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Matriculas_Periodos_PeriodoId] FOREIGN KEY ([PeriodoId]) REFERENCES [Periodos] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    CREATE TABLE [DetallesMatricula] (
        [Id] int NOT NULL IDENTITY,
        [MatriculaId] int NOT NULL,
        [GrupoId] int NOT NULL,
        [Estado] nvarchar(20) NOT NULL,
        CONSTRAINT [PK_DetallesMatricula] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DetallesMatricula_Grupos_GrupoId] FOREIGN KEY ([GrupoId]) REFERENCES [Grupos] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_DetallesMatricula_Matriculas_MatriculaId] FOREIGN KEY ([MatriculaId]) REFERENCES [Matriculas] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Carreras_Codigo] ON [Carreras] ([Codigo]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    CREATE INDEX [IX_Cursos_CarreraId] ON [Cursos] ([CarreraId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Cursos_Codigo] ON [Cursos] ([Codigo]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    CREATE INDEX [IX_DetallesMatricula_GrupoId] ON [DetallesMatricula] ([GrupoId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    CREATE UNIQUE INDEX [IX_DetallesMatricula_MatriculaId_GrupoId] ON [DetallesMatricula] ([MatriculaId], [GrupoId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Docentes_Correo] ON [Docentes] ([Correo]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Docentes_Identificacion] ON [Docentes] ([Identificacion]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    CREATE INDEX [IX_Estudiantes_CarreraId] ON [Estudiantes] ([CarreraId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Estudiantes_Identificacion] ON [Estudiantes] ([Identificacion]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Estudiantes_UserId] ON [Estudiantes] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Grupos_Codigo_PeriodoId] ON [Grupos] ([Codigo], [PeriodoId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    CREATE INDEX [IX_Grupos_CursoId] ON [Grupos] ([CursoId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    CREATE INDEX [IX_Grupos_DocenteId] ON [Grupos] ([DocenteId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    CREATE INDEX [IX_Grupos_PeriodoId] ON [Grupos] ([PeriodoId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    CREATE INDEX [IX_Matriculas_CarreraHistoricaId] ON [Matriculas] ([CarreraHistoricaId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Matriculas_EstudianteId_PeriodoId] ON [Matriculas] ([EstudianteId], [PeriodoId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Matriculas_Numero] ON [Matriculas] ([Numero]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    CREATE INDEX [IX_Matriculas_PeriodoId] ON [Matriculas] ([PeriodoId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Periodos_Codigo] ON [Periodos] ([Codigo]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106010943_InicialCampus'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261106010943_InicialCampus', N'8.0.34');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261107222130_AgregarDuracionCarrera'
)
BEGIN
    ALTER TABLE [Carreras] ADD [DuracionAnios] int NOT NULL DEFAULT 0;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261107222130_AgregarDuracionCarrera'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261107222130_AgregarDuracionCarrera', N'8.0.34');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261108021910_PermitirCursosDirectosEnMatricula'
)
BEGIN
    DROP INDEX [IX_DetallesMatricula_MatriculaId_GrupoId] ON [DetallesMatricula];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261108021910_PermitirCursosDirectosEnMatricula'
)
BEGIN
    DECLARE @var0 sysname;
    SELECT @var0 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[DetallesMatricula]') AND [c].[name] = N'GrupoId');
    IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [DetallesMatricula] DROP CONSTRAINT [' + @var0 + '];');
    ALTER TABLE [DetallesMatricula] ALTER COLUMN [GrupoId] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261108021910_PermitirCursosDirectosEnMatricula'
)
BEGIN
    ALTER TABLE [DetallesMatricula] ADD [CursoId] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261108021910_PermitirCursosDirectosEnMatricula'
)
BEGIN
    UPDATE d SET CursoId = g.CursoId FROM DetallesMatricula d INNER JOIN Grupos g ON d.GrupoId = g.Id WHERE d.CursoId IS NULL
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261108021910_PermitirCursosDirectosEnMatricula'
)
BEGIN
    DECLARE @var1 sysname;
    SELECT @var1 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[DetallesMatricula]') AND [c].[name] = N'CursoId');
    IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [DetallesMatricula] DROP CONSTRAINT [' + @var1 + '];');
    ALTER TABLE [DetallesMatricula] ALTER COLUMN [CursoId] int NOT NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261108021910_PermitirCursosDirectosEnMatricula'
)
BEGIN
    CREATE INDEX [IX_DetallesMatricula_CursoId] ON [DetallesMatricula] ([CursoId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261108021910_PermitirCursosDirectosEnMatricula'
)
BEGIN
    CREATE UNIQUE INDEX [IX_DetallesMatricula_MatriculaId_CursoId] ON [DetallesMatricula] ([MatriculaId], [CursoId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261108021910_PermitirCursosDirectosEnMatricula'
)
BEGIN
    ALTER TABLE [DetallesMatricula] ADD CONSTRAINT [FK_DetallesMatricula_Cursos_CursoId] FOREIGN KEY ([CursoId]) REFERENCES [Cursos] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261108021910_PermitirCursosDirectosEnMatricula'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261108021910_PermitirCursosDirectosEnMatricula', N'8.0.34');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213203223_EntregaFinalFirebaseGrupos'
)
BEGIN
    DROP INDEX [IX_DetallesMatricula_GrupoId] ON [DetallesMatricula];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213203223_EntregaFinalFirebaseGrupos'
)
BEGIN
    ALTER TABLE [Grupos] ADD [Dia] int NOT NULL DEFAULT 0;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213203223_EntregaFinalFirebaseGrupos'
)
BEGIN
    ALTER TABLE [Grupos] ADD [FinMinutos] int NOT NULL DEFAULT 600;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213203223_EntregaFinalFirebaseGrupos'
)
BEGIN
    ALTER TABLE [Grupos] ADD [InicioMinutos] int NOT NULL DEFAULT 480;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213203223_EntregaFinalFirebaseGrupos'
)
BEGIN
    ALTER TABLE [Docentes] ADD [UserId] nvarchar(450) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213203223_EntregaFinalFirebaseGrupos'
)
BEGIN
    CREATE TABLE [ProgramasCurso] (
        [Id] int NOT NULL IDENTITY,
        [CursoId] int NOT NULL,
        [NombreOriginal] nvarchar(160) NOT NULL,
        [ObjetoStorage] nvarchar(250) NOT NULL,
        [Bytes] bigint NOT NULL,
        [FechaUtc] datetime2 NOT NULL,
        CONSTRAINT [PK_ProgramasCurso] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ProgramasCurso_Cursos_CursoId] FOREIGN KEY ([CursoId]) REFERENCES [Cursos] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213203223_EntregaFinalFirebaseGrupos'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Docentes_UserId] ON [Docentes] ([UserId]) WHERE [UserId] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213203223_EntregaFinalFirebaseGrupos'
)
BEGIN
    CREATE INDEX [IX_DetallesMatricula_GrupoId_Estado] ON [DetallesMatricula] ([GrupoId], [Estado]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213203223_EntregaFinalFirebaseGrupos'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ProgramasCurso_CursoId] ON [ProgramasCurso] ([CursoId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213203223_EntregaFinalFirebaseGrupos'
)
BEGIN
    ALTER TABLE [Docentes] ADD CONSTRAINT [FK_Docentes_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213203223_EntregaFinalFirebaseGrupos'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261213203223_EntregaFinalFirebaseGrupos', N'8.0.34');
END;
GO

COMMIT;
GO
