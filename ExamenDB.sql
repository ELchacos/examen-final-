/* =====================================================================
   ExamenDB.sql - Examen Final Programacion 2
   Plataforma de examenes ExamenUH
   Autor: Ismael Ruiz Gonzalez

   Este script se ejecuta completo, de principio a fin, en un servidor
   limpio. Crea la base de datos, las tablas, los procedimientos
   almacenados, los datos iniciales y las 20 preguntas.

   GO = separa el script en "lotes". SQL Server exige que cada
   create procedure este en su propio lote, por eso aparece tantas veces.
   ===================================================================== */

use master
go

-- Si la base ya existe la borramos, asi el script se puede correr otra vez
if DB_ID('Examen') is not null
begin
    alter database Examen set single_user with rollback immediate
    drop database Examen
end
go

create database Examen
go

use Examen
go

/* =====================================================================
   1. TABLAS
   identity(1,1) = SQL Server pone el numero solo (1, 2, 3...)
   ===================================================================== */

-- Roles del sistema: Administrador y Estudiante
create table Roles
(
    IdRol int identity(1,1) primary key,
    Nombre varchar(30) not null unique
)

-- Tipo de persona: Estudiante, Docente, Administrativo
create table Tipo
(
    IdTipo int identity(1,1) primary key,
    Nombre varchar(30) not null unique
)

-- Datos personales
create table Persona
(
    IdPersona int identity(1,1) primary key,
    Nombre varchar(50) not null,
    Apellidos varchar(80) not null,
    IdTipo int not null foreign key references Tipo(IdTipo)
)

-- Cuenta para iniciar sesion
-- La clave NO se guarda como texto: se guarda el resultado de HASHBYTES
-- (32 bytes), por eso el tipo es varbinary(32)
create table Usuario
(
    IdUsuario int identity(1,1) primary key,
    Correo varchar(100) not null unique,
    Clave varbinary(32) not null,
    IdPersona int not null foreign key references Persona(IdPersona),
    IdRol int not null foreign key references Roles(IdRol)
)

create table Pregunta
(
    IdPregunta int identity(1,1) primary key,
    Descripcion varchar(300) not null
)

-- Cada respuesta pertenece a una pregunta. Correcta: 1 = si, 0 = no
create table Respuesta
(
    IdRespuesta int identity(1,1) primary key,
    IdPregunta int not null foreign key references Pregunta(IdPregunta),
    Descripcion varchar(200) not null,
    Correcta bit not null default 0
)

-- Un intento = una vez que un usuario hace el examen
create table Intento
(
    IdIntento int identity(1,1) primary key,
    IdUsuario int not null foreign key references Usuario(IdUsuario),
    FechaInicio datetime not null default getdate(),
    FechaFin datetime null,          -- null mientras no termine
    Nota decimal(5,2) null,          -- de 0.00 a 100.00
    Aprobado bit null,
    Finalizado bit not null default 0
)

-- Que respondio el usuario en cada pregunta de su intento.
-- La llave primaria es (IdIntento, IdPregunta): una sola respuesta
-- guardada por pregunta en cada intento. Si cambia de opcion, se
-- actualiza la fila; nunca se duplica.
create table IntentoDetalle
(
    IdIntento int not null foreign key references Intento(IdIntento),
    IdPregunta int not null foreign key references Pregunta(IdPregunta),
    IdRespuesta int not null foreign key references Respuesta(IdRespuesta),
    primary key (IdIntento, IdPregunta)
)
go

/* =====================================================================
   2. PROCEDIMIENTOS - LOGIN
   ===================================================================== */

-- Busca al usuario comparando el HASH de la clave escrita con el
-- hash guardado. Si coincide devuelve sus datos y su rol.
create procedure sp_ValidarUsuario
    @Correo varchar(100),
    @Clave varchar(50)
as
begin
    select u.IdUsuario, u.Correo, p.Nombre + ' ' + p.Apellidos as NombreCompleto, r.Nombre as Rol
    from Usuario u
    inner join Persona p on p.IdPersona = u.IdPersona
    inner join Roles r on r.IdRol = u.IdRol
    where u.Correo = @Correo
      and u.Clave = HASHBYTES('SHA2_256', @Clave)
end
go

/* =====================================================================
   3. PROCEDIMIENTOS - CRUD ROLES
   ===================================================================== */

create procedure sp_ListarRoles
as
begin
    select IdRol, Nombre from Roles order by Nombre
end
go

create procedure sp_InsertarRol
    @Nombre varchar(30)
as
begin
    insert into Roles (Nombre) values (@Nombre)
end
go

create procedure sp_ActualizarRol
    @IdRol int,
    @Nombre varchar(30)
as
begin
    update Roles set Nombre = @Nombre where IdRol = @IdRol
end
go

-- Si el rol lo usa algun usuario, la llave foranea impide borrarlo
create procedure sp_EliminarRol
    @IdRol int
as
begin
    delete from Roles where IdRol = @IdRol
end
go

/* =====================================================================
   4. PROCEDIMIENTOS - CRUD TIPO
   ===================================================================== */

create procedure sp_ListarTipos
as
begin
    select IdTipo, Nombre from Tipo order by Nombre
end
go

create procedure sp_InsertarTipo
    @Nombre varchar(30)
as
begin
    insert into Tipo (Nombre) values (@Nombre)
end
go

create procedure sp_ActualizarTipo
    @IdTipo int,
    @Nombre varchar(30)
as
begin
    update Tipo set Nombre = @Nombre where IdTipo = @IdTipo
end
go

create procedure sp_EliminarTipo
    @IdTipo int
as
begin
    delete from Tipo where IdTipo = @IdTipo
end
go

/* =====================================================================
   5. PROCEDIMIENTOS - CRUD PERSONA
   ===================================================================== */

create procedure sp_ListarPersonas
as
begin
    select p.IdPersona, p.Nombre, p.Apellidos, p.IdTipo, t.Nombre as Tipo
    from Persona p
    inner join Tipo t on t.IdTipo = p.IdTipo
    order by p.Apellidos, p.Nombre
end
go

create procedure sp_InsertarPersona
    @Nombre varchar(50),
    @Apellidos varchar(80),
    @IdTipo int
as
begin
    insert into Persona (Nombre, Apellidos, IdTipo)
    values (@Nombre, @Apellidos, @IdTipo)
end
go

create procedure sp_ActualizarPersona
    @IdPersona int,
    @Nombre varchar(50),
    @Apellidos varchar(80),
    @IdTipo int
as
begin
    update Persona
    set Nombre = @Nombre, Apellidos = @Apellidos, IdTipo = @IdTipo
    where IdPersona = @IdPersona
end
go

create procedure sp_EliminarPersona
    @IdPersona int
as
begin
    delete from Persona where IdPersona = @IdPersona
end
go

/* =====================================================================
   6. PROCEDIMIENTOS - CRUD USUARIO
   Nunca se devuelve la clave, ni siquiera cifrada.
   ===================================================================== */

create procedure sp_ListarUsuarios
as
begin
    select u.IdUsuario, u.Correo, u.IdPersona,
           p.Nombre + ' ' + p.Apellidos as Persona,
           u.IdRol, r.Nombre as Rol
    from Usuario u
    inner join Persona p on p.IdPersona = u.IdPersona
    inner join Roles r on r.IdRol = u.IdRol
    order by u.Correo
end
go

-- Revisa si un correo ya esta usado por OTRO usuario.
-- Para un usuario nuevo se manda @IdUsuario = 0.
create procedure sp_CorreoExiste
    @Correo varchar(100),
    @IdUsuario int
as
begin
    select count(*) as Cantidad
    from Usuario
    where Correo = @Correo and IdUsuario <> @IdUsuario
end
go

-- La clave llega como texto y se guarda cifrada
create procedure sp_InsertarUsuario
    @Correo varchar(100),
    @Clave varchar(50),
    @IdPersona int,
    @IdRol int
as
begin
    if exists (select 1 from Usuario where Correo = @Correo)
        return   -- correo repetido: no se inserta (0 filas afectadas)

    insert into Usuario (Correo, Clave, IdPersona, IdRol)
    values (@Correo, HASHBYTES('SHA2_256', @Clave), @IdPersona, @IdRol)
end
go

-- Si @Clave viene vacia, se conserva la clave actual
create procedure sp_ActualizarUsuario
    @IdUsuario int,
    @Correo varchar(100),
    @Clave varchar(50),
    @IdPersona int,
    @IdRol int
as
begin
    if exists (select 1 from Usuario where Correo = @Correo and IdUsuario <> @IdUsuario)
        return

    if @Clave = ''
        update Usuario
        set Correo = @Correo, IdPersona = @IdPersona, IdRol = @IdRol
        where IdUsuario = @IdUsuario
    else
        update Usuario
        set Correo = @Correo, Clave = HASHBYTES('SHA2_256', @Clave),
            IdPersona = @IdPersona, IdRol = @IdRol
        where IdUsuario = @IdUsuario
end
go

-- Si el usuario ya tiene intentos, la llave foranea impide borrarlo
create procedure sp_EliminarUsuario
    @IdUsuario int
as
begin
    delete from Usuario where IdUsuario = @IdUsuario
end
go

/* =====================================================================
   7. PROCEDIMIENTOS - CRUD PREGUNTA Y RESPUESTA (maestro-detalle)
   ===================================================================== */

create procedure sp_ListarPreguntasAdmin
as
begin
    select p.IdPregunta, p.Descripcion,
           (select count(*) from Respuesta r where r.IdPregunta = p.IdPregunta) as Opciones
    from Pregunta p
    order by p.IdPregunta
end
go

create procedure sp_InsertarPregunta
    @Descripcion varchar(300)
as
begin
    insert into Pregunta (Descripcion) values (@Descripcion)
end
go

create procedure sp_ActualizarPregunta
    @IdPregunta int,
    @Descripcion varchar(300)
as
begin
    update Pregunta set Descripcion = @Descripcion where IdPregunta = @IdPregunta
end
go

-- Si la pregunta ya se respondio en algun intento, no se borra.
-- Si no, se borran primero sus respuestas y luego la pregunta.
create procedure sp_EliminarPregunta
    @IdPregunta int
as
begin
    if exists (select 1 from IntentoDetalle where IdPregunta = @IdPregunta)
        return

    delete from Respuesta where IdPregunta = @IdPregunta
    delete from Pregunta where IdPregunta = @IdPregunta
end
go

-- Para el administrador: incluye cual es la correcta
create procedure sp_ListarRespuestasAdmin
    @IdPregunta int
as
begin
    select IdRespuesta, IdPregunta, Descripcion, Correcta
    from Respuesta
    where IdPregunta = @IdPregunta
    order by IdRespuesta
end
go

-- Una sola respuesta correcta por pregunta: si ya hay una correcta,
-- no deja agregar otra marcada como correcta
create procedure sp_InsertarRespuesta
    @IdPregunta int,
    @Descripcion varchar(200),
    @Correcta bit
as
begin
    if @Correcta = 1 and exists (select 1 from Respuesta
                                 where IdPregunta = @IdPregunta and Correcta = 1)
        return

    insert into Respuesta (IdPregunta, Descripcion, Correcta)
    values (@IdPregunta, @Descripcion, @Correcta)
end
go

create procedure sp_ActualizarRespuesta
    @IdRespuesta int,
    @Descripcion varchar(200),
    @Correcta bit
as
begin
    declare @IdPregunta int
    select @IdPregunta = IdPregunta from Respuesta where IdRespuesta = @IdRespuesta

    if @Correcta = 1 and exists (select 1 from Respuesta
                                 where IdPregunta = @IdPregunta and Correcta = 1
                                   and IdRespuesta <> @IdRespuesta)
        return

    update Respuesta
    set Descripcion = @Descripcion, Correcta = @Correcta
    where IdRespuesta = @IdRespuesta
end
go

-- Si la respuesta fue elegida en algun intento, la llave foranea impide borrarla
create procedure sp_EliminarRespuesta
    @IdRespuesta int
as
begin
    delete from Respuesta where IdRespuesta = @IdRespuesta
end
go

/* =====================================================================
   8. PROCEDIMIENTOS - MOTOR DEL EXAMEN
   ===================================================================== */

-- Crea un intento nuevo y devuelve su numero (IdIntento).
-- SCOPE_IDENTITY() = el ultimo identity creado por este procedimiento.
create procedure sp_IniciarIntento
    @IdUsuario int
as
begin
    insert into Intento (IdUsuario, FechaInicio, Finalizado)
    values (@IdUsuario, getdate(), 0)

    select cast(SCOPE_IDENTITY() as int) as IdIntento
end
go

-- Preguntas del examen: solo las que tienen una respuesta correcta
-- (una pregunta sin respuesta correcta no se puede calificar)
create procedure sp_ListarPreguntasExamen
as
begin
    select p.IdPregunta, p.Descripcion
    from Pregunta p
    where exists (select 1 from Respuesta r
                  where r.IdPregunta = p.IdPregunta and r.Correcta = 1)
    order by p.IdPregunta
end
go

-- Opciones de una pregunta para el estudiante.
-- NO devuelve la columna Correcta: el navegador nunca sabe cual es.
create procedure sp_RespuestasPorPregunta
    @IdPregunta int
as
begin
    select IdRespuesta, Descripcion
    from Respuesta
    where IdPregunta = @IdPregunta
    order by IdRespuesta
end
go

-- Guarda o cambia la respuesta de una pregunta.
-- Solo funciona si el intento es de ese usuario, sigue abierto
-- y la respuesta pertenece a esa pregunta.
create procedure sp_GuardarRespuesta
    @IdIntento int,
    @IdUsuario int,
    @IdPregunta int,
    @IdRespuesta int
as
begin
    if not exists (select 1 from Intento
                   where IdIntento = @IdIntento and IdUsuario = @IdUsuario and Finalizado = 0)
        return

    if not exists (select 1 from Respuesta
                   where IdRespuesta = @IdRespuesta and IdPregunta = @IdPregunta)
        return

    if exists (select 1 from IntentoDetalle
               where IdIntento = @IdIntento and IdPregunta = @IdPregunta)
        update IntentoDetalle
        set IdRespuesta = @IdRespuesta
        where IdIntento = @IdIntento and IdPregunta = @IdPregunta
    else
        insert into IntentoDetalle (IdIntento, IdPregunta, IdRespuesta)
        values (@IdIntento, @IdPregunta, @IdRespuesta)
end
go

-- Que respuesta habia elegido (para volver a marcarla al regresar)
create procedure sp_RespuestaElegida
    @IdIntento int,
    @IdPregunta int
as
begin
    select IdRespuesta
    from IntentoDetalle
    where IdIntento = @IdIntento and IdPregunta = @IdPregunta
end
go

-- Detalle para calificar y para la pagina de resultado.
-- Una fila por pregunta del examen. LEFT JOIN: si no la respondio,
-- igual aparece (con Elegida en null) y cuenta como fallada.
create procedure sp_DetalleResultado
    @IdIntento int
as
begin
    select p.IdPregunta,
           p.Descripcion as Pregunta,
           re.Descripcion as Elegida,
           rc.Descripcion as Correcta,
           case when d.IdRespuesta = rc.IdRespuesta then 1 else 0 end as Acerto
    from Pregunta p
    inner join Respuesta rc on rc.IdPregunta = p.IdPregunta and rc.Correcta = 1
    left join IntentoDetalle d on d.IdPregunta = p.IdPregunta and d.IdIntento = @IdIntento
    left join Respuesta re on re.IdRespuesta = d.IdRespuesta
    order by p.IdPregunta
end
go

-- Guarda la nota que calculo la capa de logica y cierra el intento.
-- "Finalizado = 0" impide cerrarlo dos veces o cambiar la nota despues.
create procedure sp_FinalizarIntento
    @IdIntento int,
    @IdUsuario int,
    @Nota decimal(5,2),
    @Aprobado bit
as
begin
    update Intento
    set Nota = @Nota, Aprobado = @Aprobado, FechaFin = getdate(), Finalizado = 1
    where IdIntento = @IdIntento and IdUsuario = @IdUsuario and Finalizado = 0
end
go

-- Datos generales de un intento (pagina de resultado)
create procedure sp_ObtenerIntento
    @IdIntento int
as
begin
    select i.IdIntento, i.IdUsuario, i.FechaInicio, i.FechaFin, i.Nota, i.Aprobado, i.Finalizado,
           p.Nombre + ' ' + p.Apellidos as NombreCompleto
    from Intento i
    inner join Usuario u on u.IdUsuario = i.IdUsuario
    inner join Persona p on p.IdPersona = u.IdPersona
    where i.IdIntento = @IdIntento
end
go

-- Historial del estudiante: solo sus intentos
create procedure sp_HistorialUsuario
    @IdUsuario int
as
begin
    select IdIntento, FechaInicio, FechaFin, Nota, Aprobado, Finalizado
    from Intento
    where IdUsuario = @IdUsuario
    order by FechaInicio desc
end
go

-- Historial para el administrador: todos los intentos
create procedure sp_HistorialTodos
as
begin
    select i.IdIntento, u.Correo, p.Nombre + ' ' + p.Apellidos as NombreCompleto,
           i.FechaInicio, i.FechaFin, i.Nota, i.Aprobado, i.Finalizado
    from Intento i
    inner join Usuario u on u.IdUsuario = i.IdUsuario
    inner join Persona p on p.IdPersona = u.IdPersona
    order by i.FechaInicio desc
end
go

/* =====================================================================
   9. DATOS INICIALES
   ===================================================================== */

insert into Roles (Nombre) values ('Administrador'), ('Estudiante')

insert into Tipo (Nombre) values ('Estudiante'), ('Docente'), ('Administrativo')

insert into Persona (Nombre, Apellidos, IdTipo)
values ('Ismael', 'Ruiz Gonzalez', 2),   -- 1: administrador (docente)
       ('Ana', 'Solis Mora', 1),         -- 2: estudiante
       ('Luis', 'Vega Rojas', 1)         -- 3: estudiante
go

-- Se usan los procedimientos para que las claves queden cifradas.
-- Las tres claves de prueba son: 123
exec sp_InsertarUsuario 'admin@uh.com', '123', 1, 1
exec sp_InsertarUsuario 'ana@uh.com',   '123', 2, 2
exec sp_InsertarUsuario 'luis@uh.com',  '123', 3, 2
go

/* =====================================================================
   10. BANCO DE 20 PREGUNTAS (Programacion 2)
   No todas tienen 4 opciones: hay de 2 y de 3 a proposito, para
   demostrar que la pagina del examen no asume cuantas opciones hay.
   Como la base es nueva, las preguntas quedan con IdPregunta 1 a 20.
   ===================================================================== */

insert into Pregunta (Descripcion) values
('En una arquitectura en capas, cual capa debe calcular la nota de un examen?'),                         -- 1
('Que guarda el archivo Web.config en un proyecto ASP.NET?'),                                             -- 2
('Que ventaja principal tienen los parametros (@nombre) en un SqlCommand?'),                              -- 3
('Que devuelve ExecuteNonQuery() despues de un insert, update o delete?'),                                -- 4
('Para que sirve la llave primaria de una tabla?'),                                                       -- 5
('Que hace una llave foranea?'),                                                                          -- 6
('Una variable static en una pagina web se comparte entre todos los usuarios conectados.'),              -- 7
('Donde se guardan los datos de un usuario mientras navega por las paginas de un sitio ASP.NET?'),        -- 8
('Que indica IsPostBack cuando vale false?'),                                                             -- 9
('Para que sirve una MasterPage?'),                                                                       -- 10
('Que instruccion SQL se usa para modificar registros existentes?'),                                      -- 11
('Que control de ASP.NET muestra los registros de una consulta en forma de tabla?'),                      -- 12
('Por que no se guardan las claves en texto plano?'),                                                     -- 13
('Que hace Response.Redirect("Pagina.aspx")?'),                                                           -- 14
('Que es un procedimiento almacenado?'),                                                                  -- 15
('HTTPS cifra la informacion que viaja entre el navegador y el servidor.'),                               -- 16
('Que hace int.TryParse si el texto no es un numero valido?'),                                            -- 17
('En una clase, para que se declara un atributo como private y se usa una propiedad con get y set?'),    -- 18
('Que tipo de JOIN muestra una fila aunque no tenga coincidencia en la otra tabla?'),                     -- 19
('En una pagina .aspx, en que archivo se escribe el codigo C# de los eventos (por ejemplo, un clic)?')   -- 20
go

insert into Respuesta (IdPregunta, Descripcion, Correcta) values
-- 1
(1, 'La capa de presentacion', 0),
(1, 'La capa de logica', 1),
(1, 'La capa de datos', 0),
(1, 'La hoja de estilos CSS', 0),
-- 2
(2, 'La configuracion del sitio, como la cadena de conexion', 1),
(2, 'El diseno visual de las paginas', 0),
(2, 'Las tablas de la base de datos', 0),
(2, 'El codigo de los botones', 0),
-- 3
(3, 'Hacen la consulta mas corta', 0),
(3, 'Evitan la inyeccion SQL porque los datos no se mezclan con el comando', 1),
(3, 'Permiten no abrir la conexion', 0),
(3, 'Ordenan los resultados automaticamente', 0),
-- 4 (3 opciones)
(4, 'La cantidad de filas afectadas', 1),
(4, 'Los registros de la tabla', 0),
(4, 'Siempre devuelve true', 0),
-- 5
(5, 'Para identificar cada registro de forma unica', 1),
(5, 'Para cifrar los datos', 0),
(5, 'Para ordenar la tabla alfabeticamente', 0),
(5, 'Para conectar la pagina con el servidor', 0),
-- 6
(6, 'Borra los registros repetidos', 0),
(6, 'Relaciona una tabla con la llave primaria de otra y protege esa relacion', 1),
(6, 'Cifra la columna', 0),
(6, 'Hace que la columna acepte nulos', 0),
-- 7 (verdadero / falso)
(7, 'Verdadero', 1),
(7, 'Falso', 0),
-- 8
(8, 'En variables static', 0),
(8, 'En la Session de ASP.NET', 1),
(8, 'En el archivo .css', 0),
(8, 'En el Web.config', 0),
-- 9 (3 opciones)
(9, 'Que es la primera vez que se carga la pagina', 1),
(9, 'Que el usuario presiono un boton', 0),
(9, 'Que la pagina tiene un error', 0),
-- 10
(10, 'Para guardar la base de datos', 0),
(10, 'Para compartir un diseno y menu comun entre varias paginas', 1),
(10, 'Para validar el login', 0),
(10, 'Para calcular la nota', 0),
-- 11
(11, 'select', 0),
(11, 'insert', 0),
(11, 'update', 1),
(11, 'delete', 0),
-- 12
(12, 'Label', 0),
(12, 'TextBox', 0),
(12, 'GridView', 1),
(12, 'RadioButton', 0),
-- 13
(13, 'Porque ocupan mucho espacio', 0),
(13, 'Porque si alguien ve la tabla podria leerlas y entrar como otro usuario', 1),
(13, 'Porque SQL Server no acepta texto', 0),
(13, 'Porque hacen lenta la pagina', 0),
-- 14 (3 opciones)
(14, 'Envia al navegador a otra pagina', 1),
(14, 'Recarga la base de datos', 0),
(14, 'Cierra la conexion SQL', 0),
-- 15
(15, 'Un archivo CSS', 0),
(15, 'Un conjunto de instrucciones SQL guardado en la base de datos que se ejecuta por su nombre', 1),
(15, 'Una pagina .aspx', 0),
(15, 'Una variable de sesion', 0),
-- 16 (verdadero / falso)
(16, 'Verdadero', 1),
(16, 'Falso', 0),
-- 17
(17, 'Detiene el programa con un error', 0),
(17, 'Devuelve false y deja el resultado en 0', 1),
(17, 'Convierte las letras en numeros', 0),
(17, 'Devuelve el texto sin cambios', 0),
-- 18
(18, 'Para que el atributo solo se pueda leer o cambiar por medio de la propiedad', 1),
(18, 'Para que el programa sea mas rapido', 0),
(18, 'Porque C# no permite atributos publicos', 0),
(18, 'Para guardarlo en la base de datos', 0),
-- 19 (3 opciones)
(19, 'inner join', 0),
(19, 'left join', 1),
(19, 'order by', 0),
-- 20
(20, 'En el .aspx', 0),
(20, 'En el .css', 0),
(20, 'En el code-behind .aspx.cs', 1),
(20, 'En el Web.config', 0)
go

-- Comprobacion rapida (opcional)
-- select * from Usuario
-- exec sp_ValidarUsuario 'admin@uh.com', '123'
-- exec sp_ListarPreguntasExamen
