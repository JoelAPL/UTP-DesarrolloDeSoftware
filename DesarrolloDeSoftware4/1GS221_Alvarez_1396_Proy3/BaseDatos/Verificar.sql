-- Verificar que se grabaron los codigos de sede, facultad y carrera
USE UTP_Proy3;
SELECT cedula, nombre, apellido, cod_sede, cod_facultad, cod_carrera, indice_academico, sexo, estatus
FROM estudiante WHERE cedula = '8-1012-2012';
SELECT codigo, cedula, nombre, apellido, cod_sede, cod_facultad, cod_carrera, salario_base, estatus
FROM profesor WHERE codigo = 'P012';
