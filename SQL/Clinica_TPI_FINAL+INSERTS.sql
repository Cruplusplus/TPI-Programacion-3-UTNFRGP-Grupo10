USE master;
GO

-- Si quieren borrar y recrear la base completa desde cero, descomentar las siguientes líneas:
-- IF DB_ID('Clinica_TPI') IS NOT NULL
-- BEGIN
--     ALTER DATABASE Clinica_TPI SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
--     DROP DATABASE Clinica_TPI;
-- END
-- GO

IF DB_ID('Clinica_TPI') IS NULL
BEGIN
    CREATE DATABASE Clinica_TPI;
END
GO

USE Clinica_TPI;
GO

-- Safe clear
IF OBJECT_ID('dbo.Turno', 'U') IS NOT NULL DROP TABLE dbo.Turno;
IF OBJECT_ID('dbo.HorarioMedico', 'U') IS NOT NULL DROP TABLE dbo.HorarioMedico;
IF OBJECT_ID('dbo.Medico', 'U') IS NOT NULL DROP TABLE dbo.Medico;
IF OBJECT_ID('dbo.Paciente', 'U') IS NOT NULL DROP TABLE dbo.Paciente;
IF OBJECT_ID('dbo.Especialidad', 'U') IS NOT NULL DROP TABLE dbo.Especialidad;
IF OBJECT_ID('dbo.Persona', 'U') IS NOT NULL DROP TABLE dbo.Persona;
IF OBJECT_ID('dbo.Localidad', 'U') IS NOT NULL DROP TABLE dbo.Localidad;
IF OBJECT_ID('dbo.Provincia', 'U') IS NOT NULL DROP TABLE dbo.Provincia;
IF OBJECT_ID('dbo.Users', 'U') IS NOT NULL DROP TABLE dbo.Users;
IF OBJECT_ID('dbo.Rol', 'U') IS NOT NULL DROP TABLE dbo.Rol;
GO

-- ========== TABLAS ==========

CREATE TABLE Rol
(
	IdRol int NOT NULL,
	Nombre varchar(50) NOT NULL,
	CONSTRAINT PK_Rol PRIMARY KEY (IdRol)
);
GO

CREATE TABLE Users
(
	IdUser int IDENTITY(1,1) NOT NULL,
	IdRol int NOT NULL,
	NombreUser varchar(50) NOT NULL,
	Passwords varchar(100) NOT NULL,
	Estado bit DEFAULT 1 NOT NULL,
	CONSTRAINT PK_Users PRIMARY KEY (IdUser),
	CONSTRAINT UQ_Users_NombreUser UNIQUE (NombreUser),
	CONSTRAINT FK_Users_Rol FOREIGN KEY (IdRol) REFERENCES Rol (IdRol)
);
GO

CREATE TABLE Provincia
(
	IdProvincia int IDENTITY(1,1) NOT NULL,
	NombreProvincia varchar(50) NOT NULL,
	CONSTRAINT PK_Provincias_Id PRIMARY KEY (IdProvincia)
);
GO

CREATE TABLE Localidad
(
	IdLocalidad int IDENTITY(1,1) NOT NULL,
	IdProvincia int NOT NULL,
	NombreLocalidad varchar(50) NOT NULL,
	CONSTRAINT PK_Localidades_Id PRIMARY KEY (IdLocalidad),
	CONSTRAINT FK_Localidades_Provincia FOREIGN KEY (IdProvincia) REFERENCES Provincia (IdProvincia)
);
GO

CREATE TABLE Persona
(
	IdPersona int IDENTITY(1,1) NOT NULL,
	IdLocalidad int NOT NULL,
	Dni varchar(8) NOT NULL,
	Nombre varchar(50) NOT NULL,
	Apellido varchar(50) NOT NULL,
	Sexo char(1) NOT NULL,
	Nacionalidad varchar(50) NOT NULL,
	FechaDeNacimiento date NOT NULL,
	Direccion varchar(50) NOT NULL,
	CorreoElectronico varchar(50) NOT NULL,
	Telefono varchar(15) NOT NULL,
	Estado bit DEFAULT 1 NOT NULL,
	CONSTRAINT PK_Personas_Id PRIMARY KEY (IdPersona),
	CONSTRAINT UQ_Personas_Dni UNIQUE (Dni),
	CONSTRAINT CK_Personas_Sexo CHECK (Sexo IN ('M', 'F', 'X')),
	CONSTRAINT FK_Personas_Localidad FOREIGN KEY (IdLocalidad) REFERENCES Localidad (IdLocalidad)
);
GO

CREATE TABLE Paciente
(
	IdPaciente int IDENTITY(1,1) NOT NULL,
	IdPersona int NOT NULL,
	EstadoPaciente bit DEFAULT 1 NOT NULL,
	CONSTRAINT PK_Pacientes_Id PRIMARY KEY (IdPaciente),
	CONSTRAINT UQ_Pacientes_Persona UNIQUE (IdPersona),
	CONSTRAINT FK_Pacientes_Persona FOREIGN KEY (IdPersona) REFERENCES Persona (IdPersona)
);
GO

CREATE TABLE Especialidad
(
	IdEspecialidad int IDENTITY(1,1) NOT NULL,
	NombreEspecialidad varchar(50) NOT NULL,
	CONSTRAINT PK_Especialidad_Id PRIMARY KEY (IdEspecialidad)
);
GO

CREATE TABLE Medico
(
	IdMedico int NOT NULL,
	IdEspecialidad int NOT NULL,
	IdUser int NOT NULL,
	Legajo varchar(15) NOT NULL,
	EstadoMedico bit DEFAULT 1 NOT NULL,
	CONSTRAINT PK_Medico_Id PRIMARY KEY (IdMedico),
	CONSTRAINT UQ_Medico_Legajo UNIQUE (Legajo),
	CONSTRAINT UQ_Medico_User UNIQUE (IdUser),
	CONSTRAINT FK_Medico_Persona FOREIGN KEY (IdMedico) REFERENCES Persona (IdPersona),
	CONSTRAINT FK_Medico_Especialidad FOREIGN KEY (IdEspecialidad) REFERENCES Especialidad (IdEspecialidad),
	CONSTRAINT FK_Medico_User FOREIGN KEY (IdUser) REFERENCES Users (IdUser)
);
GO

CREATE TABLE HorarioMedico
(
	IdHorarioMedico int IDENTITY(1,1) NOT NULL,
	IdMedico int NOT NULL,
	Dia tinyint NOT NULL,
	HoraInicio time(0) NOT NULL,
	HoraFin time(0) NOT NULL,
	EstadoHorario bit DEFAULT 1 NOT NULL,
	CONSTRAINT PK_HorarioMedico_Id PRIMARY KEY (IdHorarioMedico),
	CONSTRAINT CK_HorarioMedico_Dia CHECK (Dia BETWEEN 0 AND 6),
	CONSTRAINT CK_HorarioMedico_Horas CHECK (HoraFin > HoraInicio),
	CONSTRAINT FK_HorarioMedico_Medico FOREIGN KEY (IdMedico) REFERENCES Medico (IdMedico)
);
GO

CREATE TABLE Turno
(
	IdTurno int IDENTITY(1,1) NOT NULL,
	IdMedico int NOT NULL,
	IdPaciente int NOT NULL,
	FechaTurno date NOT NULL,
	HoraTurno time(0) NOT NULL,
	Asistencia bit NULL,
	Observacion varchar(100) NULL,
	EstadoTurno bit DEFAULT 1 NOT NULL,
	CONSTRAINT PK_Turno_Id PRIMARY KEY (IdTurno),
	CONSTRAINT FK_Turno_Medico FOREIGN KEY (IdMedico) REFERENCES Medico (IdMedico),
	CONSTRAINT FK_Turno_Paciente FOREIGN KEY (IdPaciente) REFERENCES Paciente (IdPaciente)
);
GO

-- Evita asignar mismo médico, fecha y hora en turnos activos (EstadoTurno = 1)
CREATE UNIQUE NONCLUSTERED INDEX UQ_Turno_Medico_FechaHora_Activo
ON Turno (IdMedico, FechaTurno, HoraTurno)
WHERE EstadoTurno = 1;
GO

-- ========== DATOS INICIALES ==========

INSERT INTO Rol (IdRol, Nombre) VALUES
(0, 'Admin'),
(1, 'Medico'),
(2, 'Paciente');
GO

INSERT INTO Users (IdRol, NombreUser, Passwords) VALUES
(0, 'admin', 'admin123');
GO

INSERT INTO Especialidad (NombreEspecialidad) VALUES
('Clínica Médica'),
('Cardiología'),
('Dermatología'),
('Pediatría'),
('Traumatología'),
('Neurología');
GO

-- ========== PROVINCIAS (24) ==========

INSERT INTO Provincia (NombreProvincia) VALUES
('Buenos Aires'),
('Ciudad Autónoma de Buenos Aires'),
('Catamarca'),
('Chaco'),
('Chubut'),
('Córdoba'),
('Corrientes'),
('Entre Ríos'),
('Formosa'),
('Jujuy'),
('La Pampa'),
('La Rioja'),
('Mendoza'),
('Misiones'),
('Neuquén'),
('Río Negro'),
('Salta'),
('San Juan'),
('San Luis'),
('Santa Cruz'),
('Santa Fe'),
('Santiago del Estero'),
('Tierra del Fuego'),
('Tucumán');
GO

-- ========== LOCALIDADES (100) ==========

INSERT INTO Localidad (IdProvincia, NombreLocalidad)
SELECT p.IdProvincia, v.Localidad
FROM (VALUES
('Buenos Aires', 'La Plata'),
('Buenos Aires', 'Mar del Plata'),
('Buenos Aires', 'Bahía Blanca'),
('Buenos Aires', 'Tigre'),
('Buenos Aires', 'General Pacheco'),
('Buenos Aires', 'San Isidro'),
('Buenos Aires', 'Tandil'),
('Buenos Aires', 'Quilmes'),
('Ciudad Autónoma de Buenos Aires', 'Palermo'),
('Ciudad Autónoma de Buenos Aires', 'Belgrano'),
('Ciudad Autónoma de Buenos Aires', 'Caballito'),
('Ciudad Autónoma de Buenos Aires', 'Villa Urquiza'),
('Catamarca', 'San Fernando del Valle de Catamarca'),
('Catamarca', 'Belén'),
('Catamarca', 'Tinogasta'),
('Catamarca', 'Andalgalá'),
('Chaco', 'Resistencia'),
('Chaco', 'Presidencia Roque Sáenz Peña'),
('Chaco', 'Villa Ángela'),
('Chaco', 'Charata'),
('Chubut', 'Rawson'),
('Chubut', 'Comodoro Rivadavia'),
('Chubut', 'Trelew'),
('Chubut', 'Puerto Madryn'),
('Chubut', 'Esquel'),
('Córdoba', 'Córdoba'),
('Córdoba', 'Villa Carlos Paz'),
('Córdoba', 'Río Cuarto'),
('Córdoba', 'Villa María'),
('Córdoba', 'Alta Gracia'),
('Corrientes', 'Corrientes'),
('Corrientes', 'Goya'),
('Corrientes', 'Paso de los Libres'),
('Corrientes', 'Esquina'),
('Entre Ríos', 'Paraná'),
('Entre Ríos', 'Concordia'),
('Entre Ríos', 'Gualeguaychú'),
('Entre Ríos', 'Concepción del Uruguay'),
('Formosa', 'Formosa'),
('Formosa', 'Clorinda'),
('Formosa', 'Pirané'),
('Jujuy', 'San Salvador de Jujuy'),
('Jujuy', 'Palpalá'),
('Jujuy', 'San Pedro de Jujuy'),
('Jujuy', 'La Quiaca'),
('La Pampa', 'Santa Rosa'),
('La Pampa', 'General Pico'),
('La Pampa', 'Toay'),
('La Rioja', 'La Rioja'),
('La Rioja', 'Chilecito'),
('La Rioja', 'Aimogasta'),
('Mendoza', 'Mendoza'),
('Mendoza', 'San Rafael'),
('Mendoza', 'Godoy Cruz'),
('Mendoza', 'Maipú'),
('Mendoza', 'Luján de Cuyo'),
('Misiones', 'Posadas'),
('Misiones', 'Oberá'),
('Misiones', 'Eldorado'),
('Misiones', 'Puerto Iguazú'),
('Neuquén', 'Neuquén'),
('Neuquén', 'San Martín de los Andes'),
('Neuquén', 'Cutral Có'),
('Neuquén', 'Plottier'),
('Neuquén', 'Centenario'),
('Río Negro', 'Viedma'),
('Río Negro', 'San Carlos de Bariloche'),
('Río Negro', 'General Roca'),
('Río Negro', 'Cipolletti'),
('Río Negro', 'El Bolsón'),
('Salta', 'Salta'),
('Salta', 'San Ramón de la Nueva Orán'),
('Salta', 'Tartagal'),
('Salta', 'Cafayate'),
('Salta', 'General Güemes'),
('San Juan', 'San Juan'),
('San Juan', 'Chimbas'),
('San Juan', 'Caucete'),
('San Luis', 'San Luis'),
('San Luis', 'Villa Mercedes'),
('San Luis', 'Merlo'),
('Santa Cruz', 'Río Gallegos'),
('Santa Cruz', 'Caleta Olivia'),
('Santa Cruz', 'El Calafate'),
('Santa Fe', 'Santa Fe'),
('Santa Fe', 'Rosario'),
('Santa Fe', 'Rafaela'),
('Santa Fe', 'Venado Tuerto'),
('Santa Fe', 'Reconquista'),
('Santiago del Estero', 'Santiago del Estero'),
('Santiago del Estero', 'La Banda'),
('Santiago del Estero', 'Termas de Río Hondo'),
('Santiago del Estero', 'Frías'),
('Tierra del Fuego', 'Ushuaia'),
('Tierra del Fuego', 'Río Grande'),
('Tierra del Fuego', 'Tolhuin'),
('Tucumán', 'San Miguel de Tucumán'),
('Tucumán', 'Yerba Buena'),
('Tucumán', 'Concepción'),
('Tucumán', 'Tafí Viejo')
) AS v(Provincia, Localidad)
JOIN Provincia p ON p.NombreProvincia = v.Provincia;
GO

SELECT (SELECT COUNT(*) FROM Provincia) AS Provincias,
       (SELECT COUNT(*) FROM Localidad) AS Localidades;
GO

USE Clinica_TPI;
GO

SET NOCOUNT ON;

-- ============================================================================
-- 1. USUARIOS DE PRUEBA (ADMIN Y MÉDICOS)
-- Nota: Si ya existe 'admin', no lo duplica.
-- ============================================================================
IF NOT EXISTS (SELECT 1 FROM Users WHERE NombreUser = 'admin')
BEGIN
    INSERT INTO Users (IdRol, NombreUser, Passwords, Estado)
    VALUES (0, 'admin', 'admin123', 1);
END

-- Usuarios para 15 Médicos (IdRol = 1)
INSERT INTO Users (IdRol, NombreUser, Passwords, Estado) VALUES
(1, 'dr.gomez', 'med123', 1),
(1, 'dra.martinez', 'med123', 1),
(1, 'dr.fernandez', 'med123', 1),
(1, 'dra.lopez', 'med123', 1),
(1, 'dr.rodriguez', 'med123', 1),
(1, 'dra.perez', 'med123', 1),
(1, 'dr.sanchez', 'med123', 1),
(1, 'dra.ramirez', 'med123', 1),
(1, 'dr.torres', 'med123', 1),
(1, 'dra.flores', 'med123', 1),
(1, 'dr.benitez', 'med123', 1),
(1, 'dra.acosta', 'med123', 1),
(1, 'dr.medina', 'med123', 1),
(1, 'dra.suarez', 'med123', 1),
(1, 'dr.castro', 'med123', 1);
GO

-- ============================================================================
-- 2. PERSONAS + MÉDICOS (15 MÉDICOS DISTRIBUIDOS EN LAS 6 ESPECIALIDADES)
-- ============================================================================
DECLARE @Loc1 INT = (SELECT TOP 1 IdLocalidad FROM Localidad WHERE NombreLocalidad = 'Tigre');
DECLARE @Loc2 INT = (SELECT TOP 1 IdLocalidad FROM Localidad WHERE NombreLocalidad = 'San Isidro');
DECLARE @Loc3 INT = (SELECT TOP 1 IdLocalidad FROM Localidad WHERE NombreLocalidad = 'Palermo');
DECLARE @Loc4 INT = (SELECT TOP 1 IdLocalidad FROM Localidad WHERE NombreLocalidad = 'Belgrano');
DECLARE @Loc5 INT = (SELECT TOP 1 IdLocalidad FROM Localidad WHERE NombreLocalidad = 'La Plata');

SET @Loc1 = ISNULL(@Loc1, 1);
SET @Loc2 = ISNULL(@Loc2, 1);
SET @Loc3 = ISNULL(@Loc3, 1);
SET @Loc4 = ISNULL(@Loc4, 1);
SET @Loc5 = ISNULL(@Loc5, 1);

DECLARE @EspClinica INT = (SELECT TOP 1 IdEspecialidad FROM Especialidad WHERE NombreEspecialidad = 'Clínica Médica');
DECLARE @EspCardio  INT = (SELECT TOP 1 IdEspecialidad FROM Especialidad WHERE NombreEspecialidad = 'Cardiología');
DECLARE @EspDerma   INT = (SELECT TOP 1 IdEspecialidad FROM Especialidad WHERE NombreEspecialidad = 'Dermatología');
DECLARE @EspPedia   INT = (SELECT TOP 1 IdEspecialidad FROM Especialidad WHERE NombreEspecialidad = 'Pediatría');
DECLARE @EspTrauma  INT = (SELECT TOP 1 IdEspecialidad FROM Especialidad WHERE NombreEspecialidad = 'Traumatología');
DECLARE @EspNeuro   INT = (SELECT TOP 1 IdEspecialidad FROM Especialidad WHERE NombreEspecialidad = 'Neurología');

DECLARE @MedicosSeed TABLE (
    NombreUser VARCHAR(50),
    Legajo VARCHAR(15),
    IdEsp INT,
    Dni VARCHAR(8),
    Nombre VARCHAR(50),
    Apellido VARCHAR(50),
    Sexo CHAR(1),
    Nacionalidad VARCHAR(50),
    FechaNac DATE,
    Direccion VARCHAR(50),
    IdLoc INT,
    Correo VARCHAR(50),
    Telefono VARCHAR(15)
);

INSERT INTO @MedicosSeed VALUES
('dr.gomez',     'MED-1001', @EspClinica, '25111222', 'Carlos',    'Gómez',     'M', 'Argentina', '1978-04-12', 'Av. Cazón 450',       @Loc1, 'cgomez@clinica.com',     '1145001001'),
('dra.martinez', 'MED-1002', @EspCardio,  '27222333', 'Laura',     'Martínez',  'F', 'Argentina', '1981-09-23', 'Libertador 1230',     @Loc2, 'lmartinez@clinica.com',  '1145001002'),
('dr.fernandez', 'MED-1003', @EspDerma,   '28333444', 'Martín',    'Fernández', 'M', 'Argentina', '1983-01-15', 'Santa Fe 3420',       @Loc3, 'mfernandez@clinica.com', '1145001003'),
('dra.lopez',    'MED-1004', @EspPedia,   '29444555', 'Sofía',     'López',     'F', 'Argentina', '1985-06-30', 'Cabildo 2110',        @Loc4, 'slopez@clinica.com',     '1145001004'),
('dr.rodriguez', 'MED-1005', @EspTrauma,  '26555666', 'Diego',     'Rodríguez', 'M', 'Argentina', '1979-11-08', 'Calle 7 Nro 890',     @Loc5, 'drodriguez@clinica.com', '1145001005'),
('dra.perez',    'MED-1006', @EspNeuro,   '30666777', 'Valeria',   'Pérez',     'F', 'Argentina', '1986-03-19', 'Italia 512',          @Loc1, 'vperez@clinica.com',     '1145001006'),
('dr.sanchez',   'MED-1007', @EspClinica, '24777888', 'Jorge',     'Sánchez',   'M', 'Argentina', '1975-08-25', 'Belgrano 340',        @Loc2, 'jsanchez@clinica.com',   '1145001007'),
('dra.ramirez',  'MED-1008', @EspCardio,  '31888999', 'Camila',    'Ramírez',   'F', 'Argentina', '1988-12-02', 'Honduras 4810',       @Loc3, 'cramirez@clinica.com',   '1145001008'),
('dr.torres',    'MED-1009', @EspDerma,   '29999000', 'Federico',  'Torres',    'M', 'Uruguaya',  '1984-07-14', 'Juramento 1850',      @Loc4, 'ftorres@clinica.com',    '1145001009'),
('dra.flores',   'MED-1010', @EspPedia,   '32101202', 'Natalia',   'Flores',    'F', 'Argentina', '1989-02-28', 'Diagonal 74 Nro 120', @Loc5, 'nflores@clinica.com',    '1145001010'),
('dr.benitez',   'MED-1011', @EspTrauma,  '27303404', 'Sebastián', 'Benítez',   'M', 'Argentina', '1980-10-10', 'Almirante Brown 220', @Loc1, 'sbenitez@clinica.com',   '1145001011'),
('dra.acosta',   'MED-1012', @EspNeuro,   '30505606', 'Paula',     'Acosta',    'F', 'Argentina', '1987-05-17', 'Centenario 980',      @Loc2, 'pacosta@clinica.com',    '1145001012'),
('dr.medina',    'MED-1013', @EspClinica, '26707808', 'Hernán',    'Medina',    'M', 'Argentina', '1979-09-09', 'Scalabrini Ortiz 900',@Loc3, 'hmedina@clinica.com',    '1145001013'),
('dra.suarez',   'MED-1014', @EspCardio,  '33909101', 'Lucía',     'Suárez',    'F', 'Argentina', '1990-01-21', 'Echeverría 2400',     @Loc4, 'lsuarez@clinica.com',    '1145001014'),
('dr.castro',    'MED-1015', @EspPedia,   '28121314', 'Andrés',    'Castro',    'M', 'Chilena',   '1982-06-05', 'Calle 13 Nro 540',    @Loc5, 'acastro@clinica.com',    '1145001015');

INSERT INTO Persona (IdLocalidad, Dni, Nombre, Apellido, Sexo, Nacionalidad, FechaDeNacimiento, Direccion, CorreoElectronico, Telefono, Estado)
SELECT IdLoc, Dni, Nombre, Apellido, Sexo, Nacionalidad, FechaNac, Direccion, Correo, Telefono, 1
FROM @MedicosSeed;

INSERT INTO Medico (IdMedico, IdEspecialidad, IdUser, Legajo, EstadoMedico)
SELECT p.IdPersona, ms.IdEsp, u.IdUser, ms.Legajo, 1
FROM @MedicosSeed ms
INNER JOIN Persona p ON p.Dni = ms.Dni
INNER JOIN Users u ON u.NombreUser = ms.NombreUser;
GO

-- ============================================================================
-- 3. HORARIOS DE ATENCIÓN (LUNES A VIERNES PARA TODOS LOS MÉDICOS)
-- Nota: Dia 1 = Lunes, 2 = Martes, 3 = Miércoles, 4 = Jueves, 5 = Viernes
-- ============================================================================
INSERT INTO HorarioMedico (IdMedico, Dia, HoraInicio, HoraFin, EstadoHorario)
SELECT m.IdMedico, d.Dia, '08:00:00', '16:00:00', 1
FROM Medico m
CROSS JOIN (VALUES (1), (2), (3), (4), (5)) AS d(Dia);
GO

-- ============================================================================
-- 4. PERSONAS + PACIENTES (16 PACIENTES PARA PROBAR PAGINACIÓN Y FILTROS)
-- ============================================================================
DECLARE @LocP1 INT = (SELECT TOP 1 IdLocalidad FROM Localidad WHERE NombreLocalidad = 'Tigre');
DECLARE @LocP2 INT = (SELECT TOP 1 IdLocalidad FROM Localidad WHERE NombreLocalidad = 'General Pacheco');
DECLARE @LocP3 INT = (SELECT TOP 1 IdLocalidad FROM Localidad WHERE NombreLocalidad = 'Quilmes');
DECLARE @LocP4 INT = (SELECT TOP 1 IdLocalidad FROM Localidad WHERE NombreLocalidad = 'Córdoba');
DECLARE @LocP5 INT = (SELECT TOP 1 IdLocalidad FROM Localidad WHERE NombreLocalidad = 'Rosario');

SET @LocP1 = ISNULL(@LocP1, 1);
SET @LocP2 = ISNULL(@LocP2, 1);
SET @LocP3 = ISNULL(@LocP3, 1);
SET @LocP4 = ISNULL(@LocP4, 1);
SET @LocP5 = ISNULL(@LocP5, 1);

DECLARE @PacientesSeed TABLE (
    Dni VARCHAR(8),
    Nombre VARCHAR(50),
    Apellido VARCHAR(50),
    Sexo CHAR(1),
    Nacionalidad VARCHAR(50),
    FechaNac DATE,
    Direccion VARCHAR(50),
    IdLoc INT,
    Correo VARCHAR(50),
    Telefono VARCHAR(15)
);

INSERT INTO @PacientesSeed VALUES
('35111001', 'Juan',      'Pérez',      'M', 'Argentina', '1991-03-14', 'Mitre 120',          @LocP1, 'juan.perez@mail.com',      '1160002001'),
('36222002', 'María',     'González',   'F', 'Argentina', '1992-07-22', 'Hipólito Yrigoyen 45',@LocP2, 'maria.gonzalez@mail.com',  '1160002002'),
('37333003', 'Lucas',     'Sosa',       'M', 'Argentina', '1994-11-05', 'Rivadavia 890',      @LocP3, 'lucas.sosa@mail.com',      '1160002003'),
('38444004', 'Valentina', 'Díaz',       'F', 'Argentina', '1995-01-30', 'Colón 540',          @LocP4, 'valen.diaz@mail.com',      '3516002004'),
('39555005', 'Mateo',     'Álvarez',    'M', 'Argentina', '1997-08-19', 'Pellegrini 1120',    @LocP5, 'mateo.alvarez@mail.com',   '3416002005'),
('40666006', 'Camila',    'Ruiz',       'F', 'Argentina', '1998-05-11', 'Sarmiento 310',      @LocP1, 'camila.ruiz@mail.com',     '1160002006'),
('41777007', 'Nicolás',   'Romero',     'M', 'Argentina', '1999-09-27', 'Boulogne Sur Mer 78',@LocP2, 'nico.romero@mail.com',     '1160002007'),
('42888008', 'Julieta',   'Molina',     'F', 'Argentina', '2000-12-15', 'Alsina 640',         @LocP3, 'juli.molina@mail.com',     '1160002008'),
('34999009', 'Tomás',     'Silva',      'M', 'Uruguaya',  '1990-04-03', 'Chacabuco 230',      @LocP4, 'tomas.silva@mail.com',     '3516002009'),
('33101010', 'Florencia', 'Morales',    'F', 'Argentina', '1988-10-08', 'Oroño 910',          @LocP5, 'flor.morales@mail.com',    '3416002010'),
('32112011', 'Agustín',   'Ortiz',      'M', 'Argentina', '1987-06-21', 'Italia 780',         @LocP1, 'agus.ortiz@mail.com',      '1160002011'),
('31123012', 'Micaela',   'Vega',       'F', 'Paraguaya', '1986-02-17', 'Ruta 197 Km 12',     @LocP2, 'mica.vega@mail.com',       '1160002012'),
('30134013', 'Gabriel',   'Ríos',       'M', 'Argentina', '1984-07-09', 'Moreno 415',         @LocP3, 'gabi.rios@mail.com',       '1160002013'),
('29145014', 'Carolina',  'Castro',     'F', 'Argentina', '1982-11-29', 'Vélez Sarsfield 300',@LocP4, 'caro.castro@mail.com',     '3516002014'),
('28156015', 'Emiliano',  'Herrera',    'M', 'Argentina', '1980-08-12', 'San Martín 1500',    @LocP5, 'emi.herrera@mail.com',     '3416002015'),
('27167016', 'Andrea',    'Peralta',    'F', 'Argentina', '1979-03-25', 'Lavalle 290',        @LocP1, 'andrea.peralta@mail.com',  '1160002016');

INSERT INTO Persona (IdLocalidad, Dni, Nombre, Apellido, Sexo, Nacionalidad, FechaDeNacimiento, Direccion, CorreoElectronico, Telefono, Estado)
SELECT IdLoc, Dni, Nombre, Apellido, Sexo, Nacionalidad, FechaNac, Direccion, Correo, Telefono, 1
FROM @PacientesSeed;

INSERT INTO Paciente (IdPersona, EstadoPaciente)
SELECT p.IdPersona, 1
FROM @PacientesSeed ps
INNER JOIN Persona p ON p.Dni = ps.Dni;
GO

-- ============================================================================
-- 5. TURNOS DE PRUEBA (20 TURNOS: HISTÓRICOS PARA INFORMES Y FUTUROS PARA PORTAL MÉDICO)
-- Asistencia: 1 = Presente, 0 = Ausente, NULL = Pendiente
-- ============================================================================
DECLARE @M1  INT = (SELECT IdMedico FROM Medico WHERE Legajo = 'MED-1001'); -- dr.gomez (Clínica)
DECLARE @M2  INT = (SELECT IdMedico FROM Medico WHERE Legajo = 'MED-1002'); -- dra.martinez (Cardio)
DECLARE @M3  INT = (SELECT IdMedico FROM Medico WHERE Legajo = 'MED-1003'); -- dr.fernandez (Derma)
DECLARE @M4  INT = (SELECT IdMedico FROM Medico WHERE Legajo = 'MED-1004'); -- dra.lopez (Pedia)
DECLARE @M5  INT = (SELECT IdMedico FROM Medico WHERE Legajo = 'MED-1005'); -- dr.rodriguez (Trauma)
DECLARE @M6  INT = (SELECT IdMedico FROM Medico WHERE Legajo = 'MED-1006'); -- dra.perez (Neuro)

DECLARE @P1  INT = (SELECT pa.IdPaciente FROM Paciente pa INNER JOIN Persona pe ON pa.IdPersona = pe.IdPersona WHERE pe.Dni = '35111001');
DECLARE @P2  INT = (SELECT pa.IdPaciente FROM Paciente pa INNER JOIN Persona pe ON pa.IdPersona = pe.IdPersona WHERE pe.Dni = '36222002');
DECLARE @P3  INT = (SELECT pa.IdPaciente FROM Paciente pa INNER JOIN Persona pe ON pa.IdPersona = pe.IdPersona WHERE pe.Dni = '37333003');
DECLARE @P4  INT = (SELECT pa.IdPaciente FROM Paciente pa INNER JOIN Persona pe ON pa.IdPersona = pe.IdPersona WHERE pe.Dni = '38444004');
DECLARE @P5  INT = (SELECT pa.IdPaciente FROM Paciente pa INNER JOIN Persona pe ON pa.IdPersona = pe.IdPersona WHERE pe.Dni = '39555005');
DECLARE @P6  INT = (SELECT pa.IdPaciente FROM Paciente pa INNER JOIN Persona pe ON pa.IdPersona = pe.IdPersona WHERE pe.Dni = '40666006');
DECLARE @P7  INT = (SELECT pa.IdPaciente FROM Paciente pa INNER JOIN Persona pe ON pa.IdPersona = pe.IdPersona WHERE pe.Dni = '41777007');
DECLARE @P8  INT = (SELECT pa.IdPaciente FROM Paciente pa INNER JOIN Persona pe ON pa.IdPersona = pe.IdPersona WHERE pe.Dni = '42888008');
DECLARE @P9  INT = (SELECT pa.IdPaciente FROM Paciente pa INNER JOIN Persona pe ON pa.IdPersona = pe.IdPersona WHERE pe.Dni = '34999009');
DECLARE @P10 INT = (SELECT pa.IdPaciente FROM Paciente pa INNER JOIN Persona pe ON pa.IdPersona = pe.IdPersona WHERE pe.Dni = '33101010');

-- Turnos pasados (últimos 30 días) con Presentes y Ausentes para probar Informes.aspx
INSERT INTO Turno (IdMedico, IdPaciente, FechaTurno, HoraTurno, Asistencia, Observacion, EstadoTurno) VALUES
(@M1, @P1, DATEADD(DAY, -20, CAST(GETDATE() AS DATE)), '09:00:00', 1, 'Control clínico general sin novedades.', 1),
(@M1, @P2, DATEADD(DAY, -20, CAST(GETDATE() AS DATE)), '10:00:00', 1, 'Se solicitan análisis de laboratorio.', 1),
(@M1, @P3, DATEADD(DAY, -15, CAST(GETDATE() AS DATE)), '11:00:00', 0, NULL, 1),
(@M2, @P4, DATEADD(DAY, -14, CAST(GETDATE() AS DATE)), '09:00:00', 1, 'Electrocardiograma normal.', 1),
(@M2, @P5, DATEADD(DAY, -14, CAST(GETDATE() AS DATE)), '10:00:00', 0, NULL, 1),
(@M3, @P6, DATEADD(DAY, -10, CAST(GETDATE() AS DATE)), '14:00:00', 1, 'Tratamiento dermatológico indicado por 30 días.', 1),
(@M4, @P7, DATEADD(DAY, -8,  CAST(GETDATE() AS DATE)), '08:00:00', 1, 'Control pediátrico anual.', 1),
(@M4, @P8, DATEADD(DAY, -8,  CAST(GETDATE() AS DATE)), '09:00:00', 0, NULL, 1),
(@M5, @P9, DATEADD(DAY, -5,  CAST(GETDATE() AS DATE)), '15:00:00', 1, 'Rehabilitación kinésica en rodilla derecha.', 1),
(@M6, @P10,DATEADD(DAY, -3,  CAST(GETDATE() AS DATE)), '12:00:00', 1, 'Seguimiento neurológico favorable.', 1),

-- Turnos de hoy y próximos días (Pendientes = NULL) para probar Portal Médico y Asignación de Turnos
(@M1, @P4, CAST(GETDATE() AS DATE), '09:00:00', NULL, NULL, 1),
(@M1, @P5, CAST(GETDATE() AS DATE), '10:00:00', NULL, NULL, 1),
(@M1, @P6, DATEADD(DAY, 1, CAST(GETDATE() AS DATE)), '09:00:00', NULL, NULL, 1),
(@M1, @P7, DATEADD(DAY, 2, CAST(GETDATE() AS DATE)), '11:00:00', NULL, NULL, 1),
(@M2, @P1, DATEADD(DAY, 1, CAST(GETDATE() AS DATE)), '10:00:00', NULL, NULL, 1),
(@M2, @P8, DATEADD(DAY, 3, CAST(GETDATE() AS DATE)), '14:00:00', NULL, NULL, 1),
(@M3, @P2, DATEADD(DAY, 2, CAST(GETDATE() AS DATE)), '15:00:00', NULL, NULL, 1),
(@M4, @P3, DATEADD(DAY, 1, CAST(GETDATE() AS DATE)), '08:00:00', NULL, NULL, 1),
(@M5, @P10,DATEADD(DAY, 4, CAST(GETDATE() AS DATE)), '13:00:00', NULL, NULL, 1),

-- Turno cancelado (EstadoTurno = 0) para verificar que la baja lógica no bloquea ni ensucia listados
(@M1, @P9, CAST(GETDATE() AS DATE), '11:00:00', NULL, 'Cancelado por el paciente', 0);
GO

-- Verificación rápida de conteos
SELECT 
    (SELECT COUNT(*) FROM Users) AS TotalUsuarios,
    (SELECT COUNT(*) FROM Medico) AS TotalMedicos,
    (SELECT COUNT(*) FROM HorarioMedico) AS TotalHorarios,
    (SELECT COUNT(*) FROM Paciente) AS TotalPacientes,
    (SELECT COUNT(*) FROM Turno) AS TotalTurnos;
GO
WITH CTE_Duplicados AS (
    SELECT IdHorarioMedico,
           ROW_NUMBER() OVER (PARTITION BY IdMedico, Dia, EstadoHorario ORDER BY IdHorarioMedico) AS Fila
    FROM HorarioMedico
    WHERE EstadoHorario = 1
)
DELETE FROM CTE_Duplicados WHERE Fila > 1;