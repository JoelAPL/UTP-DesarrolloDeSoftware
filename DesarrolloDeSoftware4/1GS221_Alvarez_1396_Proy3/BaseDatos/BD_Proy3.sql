-- ============================================================
-- Proyecto Final - Base de Datos  (Desarrollo de Software IV)
-- Joel Alvarez  8-10-141396  1GS221
-- ============================================================
IF DB_ID('UTP_Proy3') IS NULL
    CREATE DATABASE UTP_Proy3;
GO
USE UTP_Proy3;
GO

-- ---------------------- TABLAS ----------------------
IF OBJECT_ID('estudiante') IS NOT NULL DROP TABLE estudiante;
IF OBJECT_ID('profesor')   IS NOT NULL DROP TABLE profesor;
IF OBJECT_ID('carrera')    IS NOT NULL DROP TABLE carrera;
IF OBJECT_ID('facultad')   IS NOT NULL DROP TABLE facultad;
IF OBJECT_ID('sede')       IS NOT NULL DROP TABLE sede;
GO

CREATE TABLE sede (
    id        INT IDENTITY(1,1),
    codigo    CHAR(2)      NOT NULL PRIMARY KEY,
    nom_sede  VARCHAR(80)  NOT NULL
);

CREATE TABLE facultad (
    id            INT IDENTITY(1,1),
    sede          CHAR(2)      NOT NULL,
    codigo        CHAR(2)      NOT NULL,
    nom_facultad  VARCHAR(80)  NOT NULL,
    PRIMARY KEY (sede, codigo)
);

CREATE TABLE carrera (
    id            INT IDENTITY(1,1),
    sede          CHAR(2)       NOT NULL,
    cod_facultad  CHAR(2)       NOT NULL,
    cod_carrera   CHAR(2)       NOT NULL,
    nom_carrera   VARCHAR(100)  NOT NULL,
    PRIMARY KEY (sede, cod_facultad, cod_carrera)
);

CREATE TABLE estudiante (
    id                INT IDENTITY(1,1),
    cedula            CHAR(15)      NOT NULL PRIMARY KEY,
    nombre            VARCHAR(40)   NOT NULL,
    apellido          VARCHAR(40)   NOT NULL,
    direccion         VARCHAR(100),
    celular           VARCHAR(15),
    correo            VARCHAR(60),
    cod_sede          CHAR(2)       NOT NULL,
    cod_facultad      CHAR(2)       NOT NULL,
    cod_carrera       CHAR(2)       NOT NULL,
    indice_academico  DECIMAL(4,2)  NOT NULL DEFAULT 0,
    sexo              CHAR(1)       NOT NULL,
    estatus           CHAR(1)       NOT NULL DEFAULT 'A'
);

CREATE TABLE profesor (
    id            INT IDENTITY(1,1),
    codigo        CHAR(4)        NOT NULL PRIMARY KEY,
    cedula        CHAR(15)       NOT NULL,
    nombre        VARCHAR(40)    NOT NULL,
    apellido      VARCHAR(40)    NOT NULL,
    direccion     VARCHAR(100),
    celular       VARCHAR(15),
    correo        VARCHAR(60),
    cod_sede      CHAR(2)        NOT NULL,
    cod_facultad  CHAR(2)        NOT NULL,
    cod_carrera   CHAR(2)        NOT NULL,
    salario_base  DECIMAL(10,2)  NOT NULL DEFAULT 0,
    estatus       CHAR(1)        NOT NULL DEFAULT 'A'
);
GO

-- ------------- SEDE, FACULTAD Y CARRERA -------------
-- Cedula termina en 6: se cuenta desde la posicion 6 de cada lista de la UTP (utp.ac.pa)
-- Sedes: 0 Campus Victor Levi Sasso, 1 Azuero, 2 Bocas del Toro, 3 Chiriqui, 4 Cocle, 5 Colon, 6 Panama Oeste, 7 Veraguas
-- Facultades: 0 Ciencias y Tecnologia, 1 Civil, 2 Electrica, 3 Industrial, 4 Mecanica, 5 Sistemas -> 6 vuelve al inicio
INSERT INTO sede (codigo, nom_sede) VALUES
('PO', 'Centro Regional de Panamá Oeste'),
('VE', 'Centro Regional de Veraguas');

INSERT INTO facultad (sede, codigo, nom_facultad) VALUES
('PO', 'CT', 'Facultad de Ciencias y Tecnología'),
('PO', 'IC', 'Facultad de Ingeniería Civil'),
('VE', 'IE', 'Facultad de Ingeniería Eléctrica'),
('VE', 'II', 'Facultad de Ingeniería Industrial');

-- 3 carreras por facultad desde la posicion 6 de la lista de cada facultad (si se pasa, vuelve al inicio)
INSERT INTO carrera (sede, cod_facultad, cod_carrera, nom_carrera) VALUES
('PO', 'CT', '01', 'Licenciatura en Ingeniería Química'),
('PO', 'CT', '02', 'Licenciatura en Comunicación Ejecutiva Bilingüe'),
('PO', 'CT', '03', 'Licenciatura en Ingeniería en Alimentos'),
('PO', 'IC', '01', 'Licenciatura en Dibujo Automatizado'),
('PO', 'IC', '02', 'Licenciatura en Edificaciones'),
('PO', 'IC', '03', 'Licenciatura en Operaciones Marítimas y Portuarias'),
('VE', 'IE', '01', 'Licenciatura en Ingeniería Eléctrica y Electrónica'),
('VE', 'IE', '02', 'Licenciatura en Ingeniería Electromecánica'),
('VE', 'IE', '03', 'Licenciatura en Ingeniería Electrónica Industrial'),
('VE', 'II', '01', 'Licenciatura en Logística y Transporte Multimodal'),
('VE', 'II', '02', 'Licenciatura en Mercadeo y Negocios Internacionales'),
('VE', 'II', '03', 'Licenciatura en Recursos Humanos y Gestión de la Productividad');
GO

-- ------------- PROCEDIMIENTOS: SEDE, FACULTAD, CARRERA -------------
CREATE OR ALTER PROCEDURE sp_sede_listar
AS
    SELECT codigo, nom_sede FROM sede ORDER BY nom_sede;
GO

CREATE OR ALTER PROCEDURE sp_facultad_listar
    @sede CHAR(2)
AS
    SELECT codigo, nom_facultad FROM facultad WHERE sede = @sede ORDER BY nom_facultad;
GO

CREATE OR ALTER PROCEDURE sp_carrera_listar
    @sede CHAR(2), @facultad CHAR(2)
AS
    SELECT cod_carrera, nom_carrera FROM carrera
    WHERE sede = @sede AND cod_facultad = @facultad ORDER BY nom_carrera;
GO

-- ------------- PROCEDIMIENTOS: ESTUDIANTE -------------
CREATE OR ALTER PROCEDURE sp_estudiante_buscar
    @cedula CHAR(15)
AS
    SELECT * FROM estudiante WHERE cedula = @cedula;
GO

CREATE OR ALTER PROCEDURE sp_estudiante_agregar
    @cedula CHAR(15), @nombre VARCHAR(40), @apellido VARCHAR(40), @direccion VARCHAR(100),
    @celular VARCHAR(15), @correo VARCHAR(60), @cod_sede CHAR(2), @cod_facultad CHAR(2),
    @cod_carrera CHAR(2), @indice_academico DECIMAL(4,2), @sexo CHAR(1), @estatus CHAR(1)
AS
    INSERT INTO estudiante (cedula, nombre, apellido, direccion, celular, correo, cod_sede,
                            cod_facultad, cod_carrera, indice_academico, sexo, estatus)
    VALUES (@cedula, @nombre, @apellido, @direccion, @celular, @correo, @cod_sede,
            @cod_facultad, @cod_carrera, @indice_academico, @sexo, @estatus);
GO

CREATE OR ALTER PROCEDURE sp_estudiante_modificar
    @cedula CHAR(15), @nombre VARCHAR(40), @apellido VARCHAR(40), @direccion VARCHAR(100),
    @celular VARCHAR(15), @correo VARCHAR(60), @cod_sede CHAR(2), @cod_facultad CHAR(2),
    @cod_carrera CHAR(2), @indice_academico DECIMAL(4,2), @sexo CHAR(1), @estatus CHAR(1)
AS
    UPDATE estudiante SET nombre = @nombre, apellido = @apellido, direccion = @direccion,
        celular = @celular, correo = @correo, cod_sede = @cod_sede, cod_facultad = @cod_facultad,
        cod_carrera = @cod_carrera, indice_academico = @indice_academico, sexo = @sexo,
        estatus = @estatus
    WHERE cedula = @cedula;
GO

CREATE OR ALTER PROCEDURE sp_estudiante_eliminar
    @cedula CHAR(15)
AS
    DELETE FROM estudiante WHERE cedula = @cedula;
GO

CREATE OR ALTER PROCEDURE sp_estudiante_listar
AS
    SELECT e.cedula AS [Cédula], e.nombre AS [Nombre], e.apellido AS [Apellido], s.nom_sede AS [Sede],
           f.nom_facultad AS [Facultad], c.nom_carrera AS [Carrera], e.indice_academico AS [Índice]
    FROM estudiante e
    LEFT JOIN sede s     ON s.codigo = e.cod_sede
    LEFT JOIN facultad f ON f.sede = e.cod_sede AND f.codigo = e.cod_facultad
    LEFT JOIN carrera c  ON c.sede = e.cod_sede AND c.cod_facultad = e.cod_facultad AND c.cod_carrera = e.cod_carrera
    ORDER BY e.cedula;
GO

-- No se puede usar ORDER BY @orden, por eso se usa CASE
CREATE OR ALTER PROCEDURE sp_estudiante_reporte
    @orden VARCHAR(10)
AS
    SELECT e.cedula, e.nombre, e.apellido, s.nom_sede AS sede, f.nom_facultad AS facultad,
           c.nom_carrera AS carrera, e.indice_academico AS indice
    FROM estudiante e
    LEFT JOIN sede s     ON s.codigo = e.cod_sede
    LEFT JOIN facultad f ON f.sede = e.cod_sede AND f.codigo = e.cod_facultad
    LEFT JOIN carrera c  ON c.sede = e.cod_sede AND c.cod_facultad = e.cod_facultad AND c.cod_carrera = e.cod_carrera
    ORDER BY
        CASE WHEN @orden = 'apellido' THEN e.apellido END,
        CASE WHEN @orden = 'indice'   THEN e.indice_academico END DESC,
        e.cedula;
GO

-- ------------- PROCEDIMIENTOS: PROFESOR -------------
CREATE OR ALTER PROCEDURE sp_profesor_buscar
    @codigo CHAR(4)
AS
    SELECT * FROM profesor WHERE codigo = @codigo;
GO

CREATE OR ALTER PROCEDURE sp_profesor_agregar
    @codigo CHAR(4), @cedula CHAR(15), @nombre VARCHAR(40), @apellido VARCHAR(40),
    @direccion VARCHAR(100), @celular VARCHAR(15), @correo VARCHAR(60), @cod_sede CHAR(2),
    @cod_facultad CHAR(2), @cod_carrera CHAR(2), @salario_base DECIMAL(10,2), @estatus CHAR(1)
AS
    INSERT INTO profesor (codigo, cedula, nombre, apellido, direccion, celular, correo, cod_sede,
                          cod_facultad, cod_carrera, salario_base, estatus)
    VALUES (@codigo, @cedula, @nombre, @apellido, @direccion, @celular, @correo, @cod_sede,
            @cod_facultad, @cod_carrera, @salario_base, @estatus);
GO

CREATE OR ALTER PROCEDURE sp_profesor_modificar
    @codigo CHAR(4), @cedula CHAR(15), @nombre VARCHAR(40), @apellido VARCHAR(40),
    @direccion VARCHAR(100), @celular VARCHAR(15), @correo VARCHAR(60), @cod_sede CHAR(2),
    @cod_facultad CHAR(2), @cod_carrera CHAR(2), @salario_base DECIMAL(10,2), @estatus CHAR(1)
AS
    UPDATE profesor SET cedula = @cedula, nombre = @nombre, apellido = @apellido,
        direccion = @direccion, celular = @celular, correo = @correo, cod_sede = @cod_sede,
        cod_facultad = @cod_facultad, cod_carrera = @cod_carrera, salario_base = @salario_base,
        estatus = @estatus
    WHERE codigo = @codigo;
GO

CREATE OR ALTER PROCEDURE sp_profesor_eliminar
    @codigo CHAR(4)
AS
    DELETE FROM profesor WHERE codigo = @codigo;
GO

CREATE OR ALTER PROCEDURE sp_profesor_listar
AS
    SELECT p.codigo AS [Código], p.cedula AS [Cédula], p.nombre AS [Nombre], p.apellido AS [Apellido],
           s.nom_sede AS [Sede], f.nom_facultad AS [Facultad], c.nom_carrera AS [Carrera], p.salario_base AS [Salario]
    FROM profesor p
    LEFT JOIN sede s     ON s.codigo = p.cod_sede
    LEFT JOIN facultad f ON f.sede = p.cod_sede AND f.codigo = p.cod_facultad
    LEFT JOIN carrera c  ON c.sede = p.cod_sede AND c.cod_facultad = p.cod_facultad AND c.cod_carrera = p.cod_carrera
    ORDER BY p.codigo;
GO

CREATE OR ALTER PROCEDURE sp_profesor_reporte
    @orden VARCHAR(10)
AS
    SELECT p.codigo, p.cedula, p.nombre, p.apellido, s.nom_sede AS sede, f.nom_facultad AS facultad,
           c.nom_carrera AS carrera, p.salario_base AS salario
    FROM profesor p
    LEFT JOIN sede s     ON s.codigo = p.cod_sede
    LEFT JOIN facultad f ON f.sede = p.cod_sede AND f.codigo = p.cod_facultad
    LEFT JOIN carrera c  ON c.sede = p.cod_sede AND c.cod_facultad = p.cod_facultad AND c.cod_carrera = p.cod_carrera
    ORDER BY
        CASE WHEN @orden = 'cedula'   THEN p.cedula END,
        CASE WHEN @orden = 'apellido' THEN p.apellido END,
        CASE WHEN @orden = 'salario'  THEN p.salario_base END DESC,
        p.codigo;
GO

-- ------------- DATOS DE PRUEBA (con los mismos procedimientos del proyecto) -------------
EXEC sp_estudiante_agregar '8-1001-2001', 'Ana', 'Batista', 'La Chorrera, Barrio Colón', '6611-2001', 'ana.batista@utp.ac.pa', 'PO', 'CT', '01', 2.85, 'F', 'A';
EXEC sp_estudiante_agregar '8-1002-2002', 'Carlos', 'Rodríguez', 'Arraiján, Vista Alegre', '6611-2002', 'carlos.rodriguez@utp.ac.pa', 'PO', 'CT', '02', 2.10, 'M', 'A';
EXEC sp_estudiante_agregar '8-1003-2003', 'María', 'González', 'La Chorrera, El Coco', '6611-2003', 'maria.gonzalez@utp.ac.pa', 'PO', 'CT', '03', 2.95, 'F', 'A';
EXEC sp_estudiante_agregar '8-1004-2004', 'José', 'Pérez', 'Arraiján, Burunga', '6611-2004', 'jose.perez@utp.ac.pa', 'PO', 'IC', '01', 1.75, 'M', 'A';
EXEC sp_estudiante_agregar '8-1005-2005', 'Lucía', 'Herrera', 'Capira, Centro', '6611-2005', 'lucia.herrera@utp.ac.pa', 'PO', 'IC', '02', 2.60, 'F', 'A';
EXEC sp_estudiante_agregar '9-1006-2006', 'Pedro', 'Castillo', 'Santiago, San Martín', '6611-2006', 'pedro.castillo@utp.ac.pa', 'VE', 'IE', '01', 2.40, 'M', 'A';
EXEC sp_estudiante_agregar '9-1007-2007', 'Sofía', 'Morales', 'Santiago, Canto del Llano', '6611-2007', 'sofia.morales@utp.ac.pa', 'VE', 'IE', '02', 3.00, 'F', 'A';
EXEC sp_estudiante_agregar '9-1008-2008', 'Luis', 'Sánchez', 'Soná, Centro', '6611-2008', 'luis.sanchez@utp.ac.pa', 'VE', 'IE', '03', 1.90, 'M', 'I';
EXEC sp_estudiante_agregar '9-1009-2009', 'Valeria', 'Ríos', 'Atalaya, Centro', '6611-2009', 'valeria.rios@utp.ac.pa', 'VE', 'II', '01', 2.70, 'F', 'A';
EXEC sp_estudiante_agregar '9-1010-2010', 'Diego', 'Vargas', 'Santiago, La Primavera', '6611-2010', 'diego.vargas@utp.ac.pa', 'VE', 'II', '02', 2.25, 'M', 'A';
EXEC sp_estudiante_agregar '8-1011-2011', 'Gabriela', 'Núñez', 'La Chorrera, Guadalupe', '6611-2011', 'gabriela.nunez@utp.ac.pa', 'PO', 'IC', '03', 2.55, 'F', 'A';

EXEC sp_profesor_agregar 'P001', '8-501-1001', 'Ricardo', 'Mendoza', 'La Chorrera, Centro', '6622-1001', 'ricardo.mendoza@utp.ac.pa', 'PO', 'CT', '01', 2450.00, 'A';
EXEC sp_profesor_agregar 'P002', '8-502-1002', 'Elena', 'Quintero', 'Arraiján, Nuevo Chorrillo', '6622-1002', 'elena.quintero@utp.ac.pa', 'PO', 'CT', '02', 2100.00, 'A';
EXEC sp_profesor_agregar 'P003', '8-503-1003', 'Manuel', 'Arosemena', 'La Chorrera, Hato Montaña', '6622-1003', 'manuel.arosemena@utp.ac.pa', 'PO', 'CT', '03', 2750.50, 'A';
EXEC sp_profesor_agregar 'P004', '8-504-1004', 'Carmen', 'De León', 'Capira, Lídice', '6622-1004', 'carmen.deleon@utp.ac.pa', 'PO', 'IC', '01', 1980.00, 'A';
EXEC sp_profesor_agregar 'P005', '8-505-1005', 'Jorge', 'Barría', 'Arraiján, Cerro Silvestre', '6622-1005', 'jorge.barria@utp.ac.pa', 'PO', 'IC', '02', 2320.75, 'A';
EXEC sp_profesor_agregar 'P006', '9-506-1006', 'Rosa', 'Espinosa', 'Santiago, Centro', '6622-1006', 'rosa.espinosa@utp.ac.pa', 'VE', 'IE', '01', 2600.00, 'A';
EXEC sp_profesor_agregar 'P007', '9-507-1007', 'Alberto', 'Cedeño', 'Santiago, San Antonio', '6622-1007', 'alberto.cedeno@utp.ac.pa', 'VE', 'IE', '02', 2890.00, 'A';
EXEC sp_profesor_agregar 'P008', '9-508-1008', 'Patricia', 'Ábrego', 'Montijo, Centro', '6622-1008', 'patricia.abrego@utp.ac.pa', 'VE', 'IE', '03', 2150.25, 'I';
EXEC sp_profesor_agregar 'P009', '9-509-1009', 'Fernando', 'Saldaña', 'Atalaya, El Barrero', '6622-1009', 'fernando.saldana@utp.ac.pa', 'VE', 'II', '01', 2475.00, 'A';
EXEC sp_profesor_agregar 'P010', '9-510-1010', 'Isabel', 'Tejeira', 'Santiago, Forestal', '6622-1010', 'isabel.tejeira@utp.ac.pa', 'VE', 'II', '03', 3050.00, 'A';
EXEC sp_profesor_agregar 'P011', '8-511-1011', 'Héctor', 'Pinzón', 'La Chorrera, Barrio Balboa', '6622-1011', 'hector.pinzon@utp.ac.pa', 'PO', 'IC', '03', 2200.00, 'A';
GO
