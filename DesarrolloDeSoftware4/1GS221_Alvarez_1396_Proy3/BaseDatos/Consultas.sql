-- Proyecto Final - Base de Datos UTP_Proy3
USE UTP_Proy3;

-- Tablas con sus datos (sede, facultad y carrera se guardan como codigo)
SELECT * FROM sede;
SELECT * FROM facultad;
SELECT * FROM carrera;
SELECT * FROM estudiante;
SELECT * FROM profesor;

-- Estructura de las tablas
SELECT TABLE_NAME AS tabla, COLUMN_NAME AS campo, DATA_TYPE AS tipo,
       CHARACTER_MAXIMUM_LENGTH AS largo, NUMERIC_PRECISION AS precision, NUMERIC_SCALE AS decimales
FROM INFORMATION_SCHEMA.COLUMNS
ORDER BY TABLE_NAME, ORDINAL_POSITION;

-- Procedimientos almacenados
SELECT name AS procedimiento, create_date AS creado FROM sys.procedures ORDER BY name;
