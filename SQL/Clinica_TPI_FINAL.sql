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