PRAGMA foreign_keys=OFF;
BEGIN TRANSACTION;
CREATE TABLE "AspNetRoleClaims" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_AspNetRoleClaims" PRIMARY KEY AUTOINCREMENT,
    "RoleId" TEXT NOT NULL,
    "ClaimType" TEXT NULL,
    "ClaimValue" TEXT NULL,
    CONSTRAINT "FK_AspNetRoleClaims_AspNetRoles_RoleId" FOREIGN KEY ("RoleId") REFERENCES "AspNetRoles" ("Id") ON DELETE CASCADE
);
CREATE TABLE "AspNetRoles" (
    "Id" TEXT NOT NULL CONSTRAINT "PK_AspNetRoles" PRIMARY KEY,
    "Name" TEXT NULL,
    "NormalizedName" TEXT NULL,
    "ConcurrencyStamp" TEXT NULL
);
INSERT INTO "AspNetRoles" VALUES('47f399d3-0e4a-4121-b007-d3d897d6bd14','Estudiante','ESTUDIANTE',NULL);
INSERT INTO "AspNetRoles" VALUES('65651c32-5fe1-4a62-ab55-b86ebbecef4c','Administrador','ADMINISTRADOR',NULL);
INSERT INTO "AspNetRoles" VALUES('3d0d7225-bd00-4ee9-8605-b56258581638','Docente','DOCENTE',NULL);
CREATE TABLE "AspNetUserClaims" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_AspNetUserClaims" PRIMARY KEY AUTOINCREMENT,
    "UserId" TEXT NOT NULL,
    "ClaimType" TEXT NULL,
    "ClaimValue" TEXT NULL,
    CONSTRAINT "FK_AspNetUserClaims_AspNetUsers_UserId" FOREIGN KEY ("UserId") REFERENCES "AspNetUsers" ("Id") ON DELETE CASCADE
);
CREATE TABLE "AspNetUserLogins" (
    "LoginProvider" TEXT NOT NULL,
    "ProviderKey" TEXT NOT NULL,
    "ProviderDisplayName" TEXT NULL,
    "UserId" TEXT NOT NULL,
    CONSTRAINT "PK_AspNetUserLogins" PRIMARY KEY ("LoginProvider", "ProviderKey"),
    CONSTRAINT "FK_AspNetUserLogins_AspNetUsers_UserId" FOREIGN KEY ("UserId") REFERENCES "AspNetUsers" ("Id") ON DELETE CASCADE
);
CREATE TABLE "AspNetUserRoles" (
    "UserId" TEXT NOT NULL,
    "RoleId" TEXT NOT NULL,
    CONSTRAINT "PK_AspNetUserRoles" PRIMARY KEY ("UserId", "RoleId"),
    CONSTRAINT "FK_AspNetUserRoles_AspNetRoles_RoleId" FOREIGN KEY ("RoleId") REFERENCES "AspNetRoles" ("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_AspNetUserRoles_AspNetUsers_UserId" FOREIGN KEY ("UserId") REFERENCES "AspNetUsers" ("Id") ON DELETE CASCADE
);
INSERT INTO "AspNetUserRoles" VALUES('1e71d663-9dac-4abb-9393-753a86f84101','65651c32-5fe1-4a62-ab55-b86ebbecef4c');
INSERT INTO "AspNetUserRoles" VALUES('4894988d-1a6e-4dbd-be84-35938b02c577','47f399d3-0e4a-4121-b007-d3d897d6bd14');
INSERT INTO "AspNetUserRoles" VALUES('a9945129-5cce-4409-8dd6-912be66c65ad','3d0d7225-bd00-4ee9-8605-b56258581638');
CREATE TABLE "AspNetUserTokens" (
    "UserId" TEXT NOT NULL,
    "LoginProvider" TEXT NOT NULL,
    "Name" TEXT NOT NULL,
    "Value" TEXT NULL,
    CONSTRAINT "PK_AspNetUserTokens" PRIMARY KEY ("UserId", "LoginProvider", "Name"),
    CONSTRAINT "FK_AspNetUserTokens_AspNetUsers_UserId" FOREIGN KEY ("UserId") REFERENCES "AspNetUsers" ("Id") ON DELETE CASCADE
);
CREATE TABLE "AspNetUsers" (
    "Id" TEXT NOT NULL CONSTRAINT "PK_AspNetUsers" PRIMARY KEY,
    "Habilitado" INTEGER NOT NULL,
    "UserName" TEXT NULL,
    "NormalizedUserName" TEXT NULL,
    "Email" TEXT NULL,
    "NormalizedEmail" TEXT NULL,
    "EmailConfirmed" INTEGER NOT NULL,
    "PasswordHash" TEXT NULL,
    "SecurityStamp" TEXT NULL,
    "ConcurrencyStamp" TEXT NULL,
    "PhoneNumber" TEXT NULL,
    "PhoneNumberConfirmed" INTEGER NOT NULL,
    "TwoFactorEnabled" INTEGER NOT NULL,
    "LockoutEnd" TEXT NULL,
    "LockoutEnabled" INTEGER NOT NULL,
    "AccessFailedCount" INTEGER NOT NULL
);
INSERT INTO "AspNetUsers" VALUES('1e71d663-9dac-4abb-9393-753a86f84101',1,'Admin','ADMIN','Admin@campus.local','ADMIN@CAMPUS.LOCAL',0,'AQAAAAIAAYagAAAAEJNurVADvLzxiH2ij9yxmV8++nD5HO/LZQNtfMfDVv69AJ4rpot09qfdaCvDRUaRRQ==','IPGF3K5B3ORN42THABKPXGNZI57GDBFV','da913bc5-792f-4cd6-b92b-7771ac6df4d9',NULL,0,0,NULL,1,0);
INSERT INTO "AspNetUsers" VALUES('4894988d-1a6e-4dbd-be84-35938b02c577',1,'estudiante@campus.local','ESTUDIANTE@CAMPUS.LOCAL','estudiante@campus.local','ESTUDIANTE@CAMPUS.LOCAL',0,'AQAAAAIAAYagAAAAEDedYgBQPeLBDEa7yvlZDCidRVYo5TtMOXrMG/u1RqbjnDMNlCUp2HQIuYvLpUc8gw==','EMDJ64TGCR7QLFOXZLKA2XV3SFD5OTML','d6779fcc-153b-4be0-b990-f867b3ddc0d9',NULL,0,0,NULL,1,0);
INSERT INTO "AspNetUsers" VALUES('a9945129-5cce-4409-8dd6-912be66c65ad',1,'docente@campus.local','DOCENTE@CAMPUS.LOCAL','docente@campus.local','DOCENTE@CAMPUS.LOCAL',0,'AQAAAAIAAYagAAAAEL9H75rfUSi2XoeM+O8kKZ1Ahei+r3DcuPpA8AWk5iZt2SyO60ptoNk6Tls7f7qedA==','COJEONIQWEDWWF3HBOCHNX6F27WQLK7G','a1142cfc-3eb9-473e-828f-e4a158ffffb7',NULL,0,0,NULL,1,0);
CREATE TABLE "Carreras" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Carreras" PRIMARY KEY AUTOINCREMENT,
    "Codigo" TEXT NOT NULL,
    "Nombre" TEXT NOT NULL,
    "DuracionAnios" INTEGER NOT NULL,
    "Descripcion" TEXT NOT NULL,
    "Activa" INTEGER NOT NULL
);
INSERT INTO "Carreras" VALUES(1,'IS','Ingeniería en Sistemas',4,'Desarrollo de software, datos y soluciones tecnológicas.',1);
INSERT INTO "Carreras" VALUES(2,'AE','Administración de Empresas',4,'Gestión de organizaciones, proyectos y recursos.',1);
CREATE TABLE "Cursos" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Cursos" PRIMARY KEY AUTOINCREMENT,
    "Codigo" TEXT NOT NULL,
    "Nombre" TEXT NOT NULL,
    "Creditos" INTEGER NOT NULL,
    "CarreraId" INTEGER NOT NULL,
    "Activo" INTEGER NOT NULL,
    CONSTRAINT "FK_Cursos_Carreras_CarreraId" FOREIGN KEY ("CarreraId") REFERENCES "Carreras" ("Id") ON DELETE RESTRICT
);
INSERT INTO "Cursos" VALUES(1,'IS-101','Programación I',4,1,1);
INSERT INTO "Cursos" VALUES(2,'DEM-1','Curso de especialidad 1',3,1,1);
INSERT INTO "Cursos" VALUES(3,'DEM-2','Curso de especialidad 2',4,1,1);
INSERT INTO "Cursos" VALUES(4,'DEM-3','Curso de especialidad 3',2,1,1);
INSERT INTO "Cursos" VALUES(5,'DEM-4','Curso de especialidad 4',3,1,1);
INSERT INTO "Cursos" VALUES(6,'DEM-5','Curso de especialidad 5',4,1,1);
INSERT INTO "Cursos" VALUES(7,'DEM-6','Curso de especialidad 6',2,1,1);
INSERT INTO "Cursos" VALUES(8,'DEM-7','Curso de especialidad 7',3,1,1);
CREATE TABLE "DetallesMatricula" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_DetallesMatricula" PRIMARY KEY AUTOINCREMENT,
    "MatriculaId" INTEGER NOT NULL,
    "GrupoId" INTEGER NULL,
    "CursoId" INTEGER NOT NULL,
    "Estado" TEXT NOT NULL,
    CONSTRAINT "FK_DetallesMatricula_Cursos_CursoId" FOREIGN KEY ("CursoId") REFERENCES "Cursos" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_DetallesMatricula_Grupos_GrupoId" FOREIGN KEY ("GrupoId") REFERENCES "Grupos" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_DetallesMatricula_Matriculas_MatriculaId" FOREIGN KEY ("MatriculaId") REFERENCES "Matriculas" ("Id") ON DELETE RESTRICT
);
INSERT INTO "DetallesMatricula" VALUES(1,1,1,1,'Activo');
CREATE TABLE "Docentes" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Docentes" PRIMARY KEY AUTOINCREMENT,
    "UserId" TEXT NULL,
    "Identificacion" TEXT NOT NULL,
    "Nombre" TEXT NOT NULL,
    "Correo" TEXT NOT NULL,
    "Telefono" TEXT NOT NULL,
    "Activo" INTEGER NOT NULL,
    CONSTRAINT "FK_Docentes_AspNetUsers_UserId" FOREIGN KEY ("UserId") REFERENCES "AspNetUsers" ("Id") ON DELETE RESTRICT
);
INSERT INTO "Docentes" VALUES(1,'a9945129-5cce-4409-8dd6-912be66c65ad','DOC-DEMO','Docente de demostración','docente@campus.local','8888-7777',1);
CREATE TABLE "Estudiantes" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Estudiantes" PRIMARY KEY AUTOINCREMENT,
    "UserId" TEXT NOT NULL,
    "Identificacion" TEXT NOT NULL,
    "Nombre" TEXT NOT NULL,
    "Telefono" TEXT NOT NULL,
    "Direccion" TEXT NOT NULL,
    "CarreraId" INTEGER NOT NULL,
    "Activo" INTEGER NOT NULL,
    CONSTRAINT "FK_Estudiantes_AspNetUsers_UserId" FOREIGN KEY ("UserId") REFERENCES "AspNetUsers" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_Estudiantes_Carreras_CarreraId" FOREIGN KEY ("CarreraId") REFERENCES "Carreras" ("Id") ON DELETE RESTRICT
);
INSERT INTO "Estudiantes" VALUES(1,'4894988d-1a6e-4dbd-be84-35938b02c577','DEMO-001','Estudiante de demostración','8888-9999','San José',1,1);
CREATE TABLE "Grupos" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Grupos" PRIMARY KEY AUTOINCREMENT,
    "Codigo" TEXT NOT NULL,
    "CursoId" INTEGER NOT NULL,
    "DocenteId" INTEGER NOT NULL,
    "PeriodoId" INTEGER NOT NULL,
    "Cupo" INTEGER NOT NULL,
    "Dia" INTEGER NOT NULL,
    "InicioMinutos" INTEGER NOT NULL,
    "FinMinutos" INTEGER NOT NULL,
    "Activo" INTEGER NOT NULL,
    CONSTRAINT "FK_Grupos_Cursos_CursoId" FOREIGN KEY ("CursoId") REFERENCES "Cursos" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_Grupos_Docentes_DocenteId" FOREIGN KEY ("DocenteId") REFERENCES "Docentes" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_Grupos_Periodos_PeriodoId" FOREIGN KEY ("PeriodoId") REFERENCES "Periodos" ("Id") ON DELETE RESTRICT
);
INSERT INTO "Grupos" VALUES(1,'G-1',1,1,4,25,1,480,600,1);
INSERT INTO "Grupos" VALUES(2,'G-2',2,1,4,25,2,480,600,1);
INSERT INTO "Grupos" VALUES(3,'G-3',3,1,4,25,3,480,600,1);
INSERT INTO "Grupos" VALUES(4,'G-4',4,1,4,25,4,480,600,1);
INSERT INTO "Grupos" VALUES(5,'G-5',5,1,4,25,5,480,600,1);
INSERT INTO "Grupos" VALUES(6,'G-6',6,1,4,25,6,480,600,1);
INSERT INTO "Grupos" VALUES(7,'G-7',7,1,4,25,1,630,750,1);
INSERT INTO "Grupos" VALUES(8,'G-8',8,1,4,25,2,630,750,1);
CREATE TABLE "Matriculas" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Matriculas" PRIMARY KEY AUTOINCREMENT,
    "Numero" TEXT NOT NULL,
    "EstudianteId" INTEGER NOT NULL,
    "PeriodoId" INTEGER NOT NULL,
    "CarreraHistoricaId" INTEGER NOT NULL,
    "Fecha" TEXT NOT NULL,
    "Estado" TEXT NOT NULL,
    CONSTRAINT "FK_Matriculas_Carreras_CarreraHistoricaId" FOREIGN KEY ("CarreraHistoricaId") REFERENCES "Carreras" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_Matriculas_Estudiantes_EstudianteId" FOREIGN KEY ("EstudianteId") REFERENCES "Estudiantes" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_Matriculas_Periodos_PeriodoId" FOREIGN KEY ("PeriodoId") REFERENCES "Periodos" ("Id") ON DELETE RESTRICT
);
INSERT INTO "Matriculas" VALUES(1,'MAT-DEMO-FINAL',1,4,1,'2026-12-13 20:48:34.8235213','Confirmada');
CREATE TABLE "Periodos" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Periodos" PRIMARY KEY AUTOINCREMENT,
    "Codigo" TEXT NOT NULL,
    "InicioMatricula" TEXT NOT NULL,
    "FinMatricula" TEXT NOT NULL,
    "LimiteRetiro" TEXT NOT NULL
);
INSERT INTO "Periodos" VALUES(1,'III-2026','2026-09-01 00:00:00','2026-12-31 23:59:59','2027-01-31 23:59:59');
INSERT INTO "Periodos" VALUES(2,'I-2027','2027-01-01 00:00:00','2027-04-30 23:59:59','2027-05-31 23:59:59');
INSERT INTO "Periodos" VALUES(3,'II-2027','2027-05-01 00:00:00','2027-08-31 23:59:59','2027-09-30 23:59:59');
INSERT INTO "Periodos" VALUES(4,'FINAL-DEMO','2026-12-11 14:48:34.6577168','2027-02-13 14:48:34.6577168','2027-03-13 14:48:34.6577168');
CREATE TABLE "ProgramasCurso" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_ProgramasCurso" PRIMARY KEY AUTOINCREMENT,
    "CursoId" INTEGER NOT NULL,
    "NombreOriginal" TEXT NOT NULL,
    "ObjetoStorage" TEXT NOT NULL,
    "Bytes" INTEGER NOT NULL,
    "FechaUtc" TEXT NOT NULL,
    CONSTRAINT "FK_ProgramasCurso_Cursos_CursoId" FOREIGN KEY ("CursoId") REFERENCES "Cursos" ("Id") ON DELETE RESTRICT
);
INSERT INTO "ProgramasCurso" VALUES(1,1,'Programa_IS101_Demo.pdf','programas/1/23e431008ed5425e8a5a93bae1372480.pdf',1998,'2026-12-13 20:48:36.622586');
CREATE INDEX "IX_AspNetRoleClaims_RoleId" ON "AspNetRoleClaims" ("RoleId");
CREATE UNIQUE INDEX "RoleNameIndex" ON "AspNetRoles" ("NormalizedName");
CREATE INDEX "IX_AspNetUserClaims_UserId" ON "AspNetUserClaims" ("UserId");
CREATE INDEX "IX_AspNetUserLogins_UserId" ON "AspNetUserLogins" ("UserId");
CREATE INDEX "IX_AspNetUserRoles_RoleId" ON "AspNetUserRoles" ("RoleId");
CREATE INDEX "EmailIndex" ON "AspNetUsers" ("NormalizedEmail");
CREATE UNIQUE INDEX "UserNameIndex" ON "AspNetUsers" ("NormalizedUserName");
CREATE UNIQUE INDEX "IX_Carreras_Codigo" ON "Carreras" ("Codigo");
CREATE INDEX "IX_Cursos_CarreraId" ON "Cursos" ("CarreraId");
CREATE UNIQUE INDEX "IX_Cursos_Codigo" ON "Cursos" ("Codigo");
CREATE INDEX "IX_DetallesMatricula_CursoId" ON "DetallesMatricula" ("CursoId");
CREATE INDEX "IX_DetallesMatricula_GrupoId_Estado" ON "DetallesMatricula" ("GrupoId", "Estado");
CREATE UNIQUE INDEX "IX_DetallesMatricula_MatriculaId_CursoId" ON "DetallesMatricula" ("MatriculaId", "CursoId");
CREATE UNIQUE INDEX "IX_Docentes_Correo" ON "Docentes" ("Correo");
CREATE UNIQUE INDEX "IX_Docentes_Identificacion" ON "Docentes" ("Identificacion");
CREATE UNIQUE INDEX "IX_Docentes_UserId" ON "Docentes" ("UserId");
CREATE INDEX "IX_Estudiantes_CarreraId" ON "Estudiantes" ("CarreraId");
CREATE UNIQUE INDEX "IX_Estudiantes_Identificacion" ON "Estudiantes" ("Identificacion");
CREATE UNIQUE INDEX "IX_Estudiantes_UserId" ON "Estudiantes" ("UserId");
CREATE UNIQUE INDEX "IX_Grupos_Codigo_PeriodoId" ON "Grupos" ("Codigo", "PeriodoId");
CREATE INDEX "IX_Grupos_CursoId" ON "Grupos" ("CursoId");
CREATE INDEX "IX_Grupos_DocenteId" ON "Grupos" ("DocenteId");
CREATE INDEX "IX_Grupos_PeriodoId" ON "Grupos" ("PeriodoId");
CREATE INDEX "IX_Matriculas_CarreraHistoricaId" ON "Matriculas" ("CarreraHistoricaId");
CREATE UNIQUE INDEX "IX_Matriculas_EstudianteId_PeriodoId" ON "Matriculas" ("EstudianteId", "PeriodoId");
CREATE UNIQUE INDEX "IX_Matriculas_Numero" ON "Matriculas" ("Numero");
CREATE INDEX "IX_Matriculas_PeriodoId" ON "Matriculas" ("PeriodoId");
CREATE UNIQUE INDEX "IX_Periodos_Codigo" ON "Periodos" ("Codigo");
CREATE UNIQUE INDEX "IX_ProgramasCurso_CursoId" ON "ProgramasCurso" ("CursoId");
DELETE FROM "sqlite_sequence";
INSERT INTO "sqlite_sequence" VALUES('Carreras',2);
INSERT INTO "sqlite_sequence" VALUES('Cursos',8);
INSERT INTO "sqlite_sequence" VALUES('Docentes',1);
INSERT INTO "sqlite_sequence" VALUES('Periodos',4);
INSERT INTO "sqlite_sequence" VALUES('Estudiantes',1);
INSERT INTO "sqlite_sequence" VALUES('Grupos',8);
INSERT INTO "sqlite_sequence" VALUES('Matriculas',1);
INSERT INTO "sqlite_sequence" VALUES('DetallesMatricula',1);
INSERT INTO "sqlite_sequence" VALUES('ProgramasCurso',1);
COMMIT;
PRAGMA foreign_keys=ON;
