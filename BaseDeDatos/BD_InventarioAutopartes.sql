/* =============================================================
   BD_InventarioAutopartes
   Sistema web de gestión y control de inventario del almacén
   Comercial Autopartes S.A.C. - Desarrollo de Servicios Web I

   Usuarios de prueba:
     admin   / Admin123    -> Administrador (Miguel Ruiz)
     jefe    / Jefe123     -> Jefe de Almacén
     almacen / Almacen123  -> Almacenero
   ============================================================= */
use master;
go

if db_id('BD_InventarioAutopartes') is not null
begin
    alter database BD_InventarioAutopartes set single_user with rollback immediate;
    drop database BD_InventarioAutopartes;
end
go

create database BD_InventarioAutopartes;
go

use BD_InventarioAutopartes;
go

/* ======================== TABLAS ======================== */

create table Rol
(
    RolId  int identity(1,1) primary key,
    Nombre nvarchar(30) not null unique
);

create table Usuario
(
    UsuarioId     int identity(1,1) primary key,
    Nombres       nvarchar(60) not null,
    Apellidos     nvarchar(60) not null,
    NombreUsuario nvarchar(30) not null unique,
    Clave         char(64)     not null,          -- contraseña cifrada con SHA-256
    RolId         int          not null references Rol(RolId),
    Activo        bit          not null default 1
);

create table Categoria
(
    CategoriaId int identity(1,1) primary key,
    Nombre      nvarchar(60) not null unique
);

create table Proveedor
(
    ProveedorId int identity(1,1) primary key,
    Ruc         char(11)      not null unique,
    RazonSocial nvarchar(120) not null,
    Telefono    varchar(15)   null,
    Correo      nvarchar(100) null
);

create table Producto
(
    ProductoId  int identity(1,1) primary key,
    Codigo      varchar(20)   not null unique,
    Nombre      nvarchar(120) not null,
    CategoriaId int           not null references Categoria(CategoriaId),
    Marca       nvarchar(50)  null,
    Precio      decimal(10,2) not null,
    Stock       int           not null default 0 check (Stock >= 0),
    StockMinimo int           not null default 5
);

-- Cabecera de la nota de ingreso / nota de salida
create table Movimiento
(
    MovimientoId    int identity(1,1) primary key,
    Numero          varchar(12)   not null unique,
    Tipo            varchar(10)   not null check (Tipo in ('INGRESO','SALIDA')),
    Fecha           datetime      not null default getdate(),
    ProveedorId     int           null references Proveedor(ProveedorId),   -- solo ingresos
    Documento       nvarchar(30)  null,                                     -- guía o factura del proveedor
    Destino         nvarchar(100) null,                                     -- solo salidas
    Observacion     nvarchar(200) null,
    Estado          varchar(10)   not null,     -- REGISTRADO | PENDIENTE | APROBADO | RECHAZADO
    UsuarioId       int           not null references Usuario(UsuarioId),
    AprobadoPorId   int           null references Usuario(UsuarioId),
    FechaAprobacion datetime      null,
    MotivoRechazo   nvarchar(200) null
);

-- Detalle (productos) de cada nota
create table MovimientoDetalle
(
    DetalleId    int identity(1,1) primary key,
    MovimientoId int           not null references Movimiento(MovimientoId),
    ProductoId   int           not null references Producto(ProductoId),
    Cantidad     int           not null check (Cantidad > 0),
    Precio       decimal(10,2) not null,
    unique (MovimientoId, ProductoId)
);

-- Kardex: historial de entradas y salidas con el saldo de cada producto
create table Kardex
(
    KardexId     int identity(1,1) primary key,
    Fecha        datetime    not null default getdate(),
    ProductoId   int         not null references Producto(ProductoId),
    MovimientoId int         not null references Movimiento(MovimientoId),
    Tipo         varchar(10) not null,
    Entrada      int         not null default 0,
    Salida       int         not null default 0,
    Saldo        int         not null
);
go

/* ================== PROCEDIMIENTOS: USUARIOS ================== */

create or alter procedure Rol_Listar
as
begin
    set nocount on;
    select RolId, Nombre from Rol order by RolId;
end;
go

create or alter procedure Usuario_Login
    @NombreUsuario nvarchar(30),
    @Clave char(64)
as
begin
    set nocount on;
    select u.UsuarioId, u.Nombres, u.Apellidos, u.NombreUsuario, u.RolId, r.Nombre as Rol, u.Activo
    from Usuario u
    inner join Rol r on r.RolId = u.RolId
    where u.NombreUsuario = @NombreUsuario and u.Clave = @Clave and u.Activo = 1;
end;
go

create or alter procedure Usuario_Listar
as
begin
    set nocount on;
    select u.UsuarioId, u.Nombres, u.Apellidos, u.NombreUsuario, u.RolId, r.Nombre as Rol, u.Activo
    from Usuario u
    inner join Rol r on r.RolId = u.RolId
    order by u.Nombres;
end;
go

create or alter procedure Usuario_Obtener
    @UsuarioId int
as
begin
    set nocount on;
    select u.UsuarioId, u.Nombres, u.Apellidos, u.NombreUsuario, u.RolId, r.Nombre as Rol, u.Activo
    from Usuario u
    inner join Rol r on r.RolId = u.RolId
    where u.UsuarioId = @UsuarioId;
end;
go

create or alter procedure Usuario_Registrar
    @Nombres nvarchar(60),
    @Apellidos nvarchar(60),
    @NombreUsuario nvarchar(30),
    @Clave char(64),
    @RolId int
as
begin
    set nocount on;
    if exists (select 1 from Usuario where NombreUsuario = @NombreUsuario)
        throw 50001, 'El nombre de usuario ya existe.', 1;

    insert into Usuario (Nombres, Apellidos, NombreUsuario, Clave, RolId)
    values (@Nombres, @Apellidos, @NombreUsuario, @Clave, @RolId);
end;
go

create or alter procedure Usuario_Actualizar
    @UsuarioId int,
    @Nombres nvarchar(60),
    @Apellidos nvarchar(60),
    @NombreUsuario nvarchar(30),
    @Clave char(64) = null,          -- si es null, no se cambia la contraseña
    @RolId int
as
begin
    set nocount on;
    if exists (select 1 from Usuario where NombreUsuario = @NombreUsuario and UsuarioId <> @UsuarioId)
        throw 50001, 'El nombre de usuario ya existe.', 1;

    update Usuario
    set Nombres = @Nombres, Apellidos = @Apellidos, NombreUsuario = @NombreUsuario,
        Clave = isnull(@Clave, Clave), RolId = @RolId
    where UsuarioId = @UsuarioId;
end;
go

create or alter procedure Usuario_CambiarEstado
    @UsuarioId int
as
begin
    set nocount on;
    update Usuario
    set Activo = case when Activo = 1 then 0 else 1 end
    where UsuarioId = @UsuarioId;
end;
go

/* ================= PROCEDIMIENTOS: CATEGORÍAS ================= */

create or alter procedure Categoria_Listar
as
begin
    set nocount on;
    select c.CategoriaId, c.Nombre,
           (select count(*) from Producto p where p.CategoriaId = c.CategoriaId) as Productos
    from Categoria c
    order by c.Nombre;
end;
go

create or alter procedure Categoria_Obtener
    @CategoriaId int
as
begin
    set nocount on;
    select c.CategoriaId, c.Nombre,
           (select count(*) from Producto p where p.CategoriaId = c.CategoriaId) as Productos
    from Categoria c
    where c.CategoriaId = @CategoriaId;
end;
go

create or alter procedure Categoria_Registrar
    @Nombre nvarchar(60)
as
begin
    set nocount on;
    if exists (select 1 from Categoria where Nombre = @Nombre)
        throw 50002, 'Ya existe una categoría con ese nombre.', 1;

    insert into Categoria (Nombre) values (@Nombre);
end;
go

create or alter procedure Categoria_Actualizar
    @CategoriaId int,
    @Nombre nvarchar(60)
as
begin
    set nocount on;
    if exists (select 1 from Categoria where Nombre = @Nombre and CategoriaId <> @CategoriaId)
        throw 50002, 'Ya existe una categoría con ese nombre.', 1;

    update Categoria set Nombre = @Nombre where CategoriaId = @CategoriaId;
end;
go

create or alter procedure Categoria_Eliminar
    @CategoriaId int
as
begin
    set nocount on;
    if exists (select 1 from Producto where CategoriaId = @CategoriaId)
        throw 50003, 'No se puede eliminar: la categoría tiene productos.', 1;

    delete from Categoria where CategoriaId = @CategoriaId;
end;
go

/* ================= PROCEDIMIENTOS: PROVEEDORES ================= */

create or alter procedure Proveedor_Listar
as
begin
    set nocount on;
    select ProveedorId, Ruc, RazonSocial, Telefono, Correo
    from Proveedor
    order by RazonSocial;
end;
go

create or alter procedure Proveedor_Obtener
    @ProveedorId int
as
begin
    set nocount on;
    select ProveedorId, Ruc, RazonSocial, Telefono, Correo
    from Proveedor
    where ProveedorId = @ProveedorId;
end;
go

create or alter procedure Proveedor_Registrar
    @Ruc char(11),
    @RazonSocial nvarchar(120),
    @Telefono varchar(15) = null,
    @Correo nvarchar(100) = null
as
begin
    set nocount on;
    if exists (select 1 from Proveedor where Ruc = @Ruc)
        throw 50004, 'Ya existe un proveedor con ese RUC.', 1;

    insert into Proveedor (Ruc, RazonSocial, Telefono, Correo)
    values (@Ruc, @RazonSocial, @Telefono, @Correo);
end;
go

create or alter procedure Proveedor_Actualizar
    @ProveedorId int,
    @Ruc char(11),
    @RazonSocial nvarchar(120),
    @Telefono varchar(15) = null,
    @Correo nvarchar(100) = null
as
begin
    set nocount on;
    if exists (select 1 from Proveedor where Ruc = @Ruc and ProveedorId <> @ProveedorId)
        throw 50004, 'Ya existe un proveedor con ese RUC.', 1;

    update Proveedor
    set Ruc = @Ruc, RazonSocial = @RazonSocial, Telefono = @Telefono, Correo = @Correo
    where ProveedorId = @ProveedorId;
end;
go

create or alter procedure Proveedor_Eliminar
    @ProveedorId int
as
begin
    set nocount on;
    if exists (select 1 from Movimiento where ProveedorId = @ProveedorId)
        throw 50005, 'No se puede eliminar: el proveedor tiene notas de ingreso.', 1;

    delete from Proveedor where ProveedorId = @ProveedorId;
end;
go

/* ================== PROCEDIMIENTOS: PRODUCTOS ================== */

create or alter procedure Producto_Listar
    @Buscar nvarchar(100) = null
as
begin
    set nocount on;
    select p.ProductoId, p.Codigo, p.Nombre, p.CategoriaId, c.Nombre as Categoria,
           p.Marca, p.Precio, p.Stock, p.StockMinimo
    from Producto p
    inner join Categoria c on c.CategoriaId = p.CategoriaId
    where @Buscar is null
       or p.Codigo like '%' + @Buscar + '%'
       or p.Nombre like '%' + @Buscar + '%'
       or p.Marca  like '%' + @Buscar + '%'
    order by p.Nombre;
end;
go

create or alter procedure Producto_Obtener
    @ProductoId int
as
begin
    set nocount on;
    select p.ProductoId, p.Codigo, p.Nombre, p.CategoriaId, c.Nombre as Categoria,
           p.Marca, p.Precio, p.Stock, p.StockMinimo
    from Producto p
    inner join Categoria c on c.CategoriaId = p.CategoriaId
    where p.ProductoId = @ProductoId;
end;
go

-- El stock NO se registra aquí: empieza en 0 y sube con las notas de ingreso
create or alter procedure Producto_Registrar
    @Codigo varchar(20),
    @Nombre nvarchar(120),
    @CategoriaId int,
    @Marca nvarchar(50) = null,
    @Precio decimal(10,2),
    @StockMinimo int
as
begin
    set nocount on;
    if exists (select 1 from Producto where Codigo = @Codigo)
        throw 50006, 'Ya existe un producto con ese código.', 1;

    insert into Producto (Codigo, Nombre, CategoriaId, Marca, Precio, StockMinimo)
    values (@Codigo, @Nombre, @CategoriaId, @Marca, @Precio, @StockMinimo);
end;
go

create or alter procedure Producto_Actualizar
    @ProductoId int,
    @Codigo varchar(20),
    @Nombre nvarchar(120),
    @CategoriaId int,
    @Marca nvarchar(50) = null,
    @Precio decimal(10,2),
    @StockMinimo int
as
begin
    set nocount on;
    if exists (select 1 from Producto where Codigo = @Codigo and ProductoId <> @ProductoId)
        throw 50006, 'Ya existe un producto con ese código.', 1;

    update Producto
    set Codigo = @Codigo, Nombre = @Nombre, CategoriaId = @CategoriaId,
        Marca = @Marca, Precio = @Precio, StockMinimo = @StockMinimo
    where ProductoId = @ProductoId;
end;
go

create or alter procedure Producto_Eliminar
    @ProductoId int
as
begin
    set nocount on;
    if exists (select 1 from MovimientoDetalle where ProductoId = @ProductoId)
        throw 50007, 'No se puede eliminar: el producto ya tiene movimientos.', 1;

    delete from Producto where ProductoId = @ProductoId;
end;
go

/* ================ PROCEDIMIENTOS: MOVIMIENTOS ================
   INGRESO: se registra y el stock sube en el mismo momento.
   SALIDA : queda PENDIENTE; el stock baja cuando el Jefe la APRUEBA.
   ============================================================= */

create or alter procedure Movimiento_Registrar
    @Tipo varchar(10),
    @ProveedorId int = null,
    @Documento nvarchar(30) = null,
    @Destino nvarchar(100) = null,
    @Observacion nvarchar(200) = null,
    @UsuarioId int,
    @MovimientoId int output,
    @Numero varchar(12) output
as
begin
    set nocount on;
    declare @Correlativo int = (select count(*) + 1 from Movimiento where Tipo = @Tipo);

    -- NI-00001 (nota de ingreso) o NS-00001 (nota de salida)
    set @Numero = case @Tipo when 'INGRESO' then 'NI-' else 'NS-' end
                + right('00000' + cast(@Correlativo as varchar(5)), 5);

    insert into Movimiento (Numero, Tipo, ProveedorId, Documento, Destino, Observacion, Estado, UsuarioId)
    values (@Numero, @Tipo, @ProveedorId, @Documento, @Destino, @Observacion,
            case @Tipo when 'INGRESO' then 'REGISTRADO' else 'PENDIENTE' end, @UsuarioId);

    set @MovimientoId = scope_identity();
end;
go

create or alter procedure Movimiento_AgregarDetalle
    @MovimientoId int,
    @ProductoId int,
    @Cantidad int
as
begin
    set nocount on;
    declare @Tipo varchar(10), @Stock int, @Precio decimal(10,2), @Nombre nvarchar(120), @Mensaje nvarchar(200);

    select @Tipo = Tipo from Movimiento where MovimientoId = @MovimientoId;
    select @Stock = Stock, @Precio = Precio, @Nombre = Nombre from Producto where ProductoId = @ProductoId;

    if @Cantidad <= 0
        throw 50010, 'La cantidad debe ser mayor a cero.', 1;

    if @Tipo = 'SALIDA' and @Cantidad > @Stock
    begin
        set @Mensaje = concat('Stock insuficiente para ', @Nombre, '. Disponible: ', @Stock);
        throw 50011, @Mensaje, 1;
    end

    insert into MovimientoDetalle (MovimientoId, ProductoId, Cantidad, Precio)
    values (@MovimientoId, @ProductoId, @Cantidad, @Precio);

    -- En un ingreso el stock sube de inmediato y se registra en el kardex
    if @Tipo = 'INGRESO'
    begin
        update Producto set Stock = Stock + @Cantidad where ProductoId = @ProductoId;

        insert into Kardex (ProductoId, MovimientoId, Tipo, Entrada, Salida, Saldo)
        values (@ProductoId, @MovimientoId, 'INGRESO', @Cantidad, 0, @Stock + @Cantidad);
    end
end;
go

-- Aprobar una salida: descuenta stock y registra en kardex (todo o nada)
create or alter procedure Movimiento_Aprobar
    @MovimientoId int,
    @UsuarioId int
as
begin
    set nocount on;
    set xact_abort on;   -- si algo falla dentro de la transacción, se deshace todo

    if not exists (select 1 from Movimiento where MovimientoId = @MovimientoId and Estado = 'PENDIENTE')
        throw 50020, 'Solo se pueden aprobar notas de salida pendientes.', 1;

    if exists (select 1 from MovimientoDetalle d
               inner join Producto p on p.ProductoId = d.ProductoId
               where d.MovimientoId = @MovimientoId and d.Cantidad > p.Stock)
        throw 50021, 'No hay stock suficiente para aprobar esta salida.', 1;

    begin transaction;

        update p set p.Stock = p.Stock - d.Cantidad
        from Producto p
        inner join MovimientoDetalle d on d.ProductoId = p.ProductoId
        where d.MovimientoId = @MovimientoId;

        insert into Kardex (ProductoId, MovimientoId, Tipo, Entrada, Salida, Saldo)
        select d.ProductoId, @MovimientoId, 'SALIDA', 0, d.Cantidad, p.Stock
        from MovimientoDetalle d
        inner join Producto p on p.ProductoId = d.ProductoId
        where d.MovimientoId = @MovimientoId;

        update Movimiento
        set Estado = 'APROBADO', AprobadoPorId = @UsuarioId, FechaAprobacion = getdate()
        where MovimientoId = @MovimientoId;

    commit transaction;
end;
go

create or alter procedure Movimiento_Rechazar
    @MovimientoId int,
    @UsuarioId int,
    @Motivo nvarchar(200)
as
begin
    set nocount on;
    if not exists (select 1 from Movimiento where MovimientoId = @MovimientoId and Estado = 'PENDIENTE')
        throw 50022, 'Solo se pueden rechazar notas de salida pendientes.', 1;

    update Movimiento
    set Estado = 'RECHAZADO', AprobadoPorId = @UsuarioId, FechaAprobacion = getdate(), MotivoRechazo = @Motivo
    where MovimientoId = @MovimientoId;
end;
go

create or alter procedure Movimiento_Listar
    @Tipo varchar(10) = null,
    @Estado varchar(10) = null
as
begin
    set nocount on;
    select m.MovimientoId, m.Numero, m.Tipo, m.Fecha, pr.RazonSocial as Proveedor, m.Documento,
           m.Destino, m.Observacion, m.Estado,
           u.Nombres + ' ' + u.Apellidos as Usuario,
           a.Nombres + ' ' + a.Apellidos as AprobadoPor,
           m.FechaAprobacion, m.MotivoRechazo,
           (select sum(d.Cantidad) from MovimientoDetalle d where d.MovimientoId = m.MovimientoId) as TotalUnidades
    from Movimiento m
    inner join Usuario u on u.UsuarioId = m.UsuarioId
    left join Usuario a on a.UsuarioId = m.AprobadoPorId
    left join Proveedor pr on pr.ProveedorId = m.ProveedorId
    where (@Tipo is null or m.Tipo = @Tipo)
      and (@Estado is null or m.Estado = @Estado)
    order by m.MovimientoId desc;
end;
go

create or alter procedure Movimiento_Obtener
    @MovimientoId int
as
begin
    set nocount on;
    select m.MovimientoId, m.Numero, m.Tipo, m.Fecha, pr.RazonSocial as Proveedor, m.Documento,
           m.Destino, m.Observacion, m.Estado,
           u.Nombres + ' ' + u.Apellidos as Usuario,
           a.Nombres + ' ' + a.Apellidos as AprobadoPor,
           m.FechaAprobacion, m.MotivoRechazo,
           (select sum(d.Cantidad) from MovimientoDetalle d where d.MovimientoId = m.MovimientoId) as TotalUnidades
    from Movimiento m
    inner join Usuario u on u.UsuarioId = m.UsuarioId
    left join Usuario a on a.UsuarioId = m.AprobadoPorId
    left join Proveedor pr on pr.ProveedorId = m.ProveedorId
    where m.MovimientoId = @MovimientoId;
end;
go

create or alter procedure Movimiento_Detalle
    @MovimientoId int
as
begin
    set nocount on;
    select p.Codigo, p.Nombre as Producto, d.Cantidad, d.Precio, d.Cantidad * d.Precio as Subtotal
    from MovimientoDetalle d
    inner join Producto p on p.ProductoId = d.ProductoId
    where d.MovimientoId = @MovimientoId;
end;
go

/* =================== PROCEDIMIENTOS: REPORTES =================== */

create or alter procedure Kardex_Listar
    @ProductoId int
as
begin
    set nocount on;
    select k.Fecha, m.Numero, k.Tipo,
           isnull(pr.RazonSocial, m.Destino) as Referencia,
           k.Entrada, k.Salida, k.Saldo
    from Kardex k
    inner join Movimiento m on m.MovimientoId = k.MovimientoId
    left join Proveedor pr on pr.ProveedorId = m.ProveedorId
    where k.ProductoId = @ProductoId
    order by k.KardexId;
end;
go

create or alter procedure Producto_StockBajo
as
begin
    set nocount on;
    select p.ProductoId, p.Codigo, p.Nombre, p.CategoriaId, c.Nombre as Categoria,
           p.Marca, p.Precio, p.Stock, p.StockMinimo
    from Producto p
    inner join Categoria c on c.CategoriaId = p.CategoriaId
    where p.Stock <= p.StockMinimo
    order by p.Stock;
end;
go

create or alter procedure Dashboard_Resumen
as
begin
    set nocount on;
    select
        (select count(*) from Producto) as TotalProductos,
        (select isnull(sum(Stock), 0) from Producto) as TotalUnidades,
        (select isnull(sum(Stock * Precio), 0) from Producto) as ValorInventario,
        (select count(*) from Producto where Stock <= StockMinimo) as StockBajo,
        (select count(*) from Movimiento where Estado = 'PENDIENTE') as SalidasPendientes;
end;
go

/* ===================== DATOS DE PRUEBA ===================== */

insert into Rol (Nombre) values ('Administrador'), ('JefeAlmacen'), ('Almacenero');

insert into Usuario (Nombres, Apellidos, NombreUsuario, Clave, RolId) values
(N'Miguel Ángel', N'Ruiz Moncada',    'admin',   convert(char(64), hashbytes('SHA2_256', 'Admin123'), 2),   1),
(N'Luis',         N'Ramírez Salazar', 'jefe',    convert(char(64), hashbytes('SHA2_256', 'Jefe123'), 2),    2),
(N'Pedro',        N'Quispe Huamán',   'almacen', convert(char(64), hashbytes('SHA2_256', 'Almacen123'), 2), 3);

insert into Categoria (Nombre) values
(N'Frenos'), (N'Filtros'), (N'Motor'), (N'Suspensión'), (N'Eléctrico'), (N'Lubricantes');

insert into Proveedor (Ruc, RazonSocial, Telefono, Correo) values
('20601234567', N'Importaciones Repuestos Andinos S.A.C.', '014561234', N'ventas@repuestosandinos.pe'),
('20554433221', N'Distribuidora Motor Sur E.I.R.L.',       '016547788', N'pedidos@motorsur.pe'),
('20498765432', N'Lubricantes y Filtros del Centro S.A.',  '064231122', N'contacto@lubrifiltros.pe');

-- Productos con su stock inicial
insert into Producto (Codigo, Nombre, CategoriaId, Marca, Precio, Stock, StockMinimo) values
('FRE-001', N'Pastillas de freno delanteras', 1, N'Bosch',       85.00, 40, 10),
('FRE-002', N'Disco de freno ventilado',      1, N'Brembo',     120.00, 20,  6),
('FRE-003', N'Líquido de frenos DOT 4',       1, N'Bosch',       18.50,  8, 12),
('FIL-001', N'Filtro de aceite',              2, N'Mann-Filter', 22.00, 80, 20),
('FIL-002', N'Filtro de aire',                2, N'Mann-Filter', 35.00, 50, 15),
('FIL-003', N'Filtro de combustible',         2, N'Bosch',       28.00, 35, 12),
('MOT-001', N'Bujía de iridio',               3, N'NGK',         32.00, 120, 24),
('MOT-002', N'Faja de distribución',          3, N'Gates',       95.00,  4,  5),
('MOT-003', N'Bomba de agua',                 3, N'Aisin',      210.00,  8,  4),
('SUS-001', N'Amortiguador delantero',        4, N'Monroe',     180.00, 16,  6),
('SUS-002', N'Amortiguador posterior',        4, N'KYB',        165.00,  5,  6),
('SUS-003', N'Rótula de suspensión',          4, N'CTR',         75.00, 20,  8),
('ELE-001', N'Batería 13 placas',             5, N'Bosch',      320.00, 12,  5),
('ELE-002', N'Alternador 90A',                5, N'Denso',      650.00,  4,  2),
('LUB-001', N'Aceite de motor 20W-50 (galón)',6, N'Castrol',     75.00, 45, 15),
('LUB-002', N'Refrigerante (galón)',          6, N'Prestone',    38.00, 28, 10);

-- Nota de ingreso del inventario inicial (hace 30 días) y su kardex
insert into Movimiento (Numero, Tipo, Fecha, ProveedorId, Documento, Observacion, Estado, UsuarioId)
values ('NI-00001', 'INGRESO', dateadd(day, -30, getdate()), 1, 'INV-INICIAL', N'Inventario inicial', 'REGISTRADO', 1);

insert into MovimientoDetalle (MovimientoId, ProductoId, Cantidad, Precio)
select 1, ProductoId, Stock, Precio from Producto;

insert into Kardex (Fecha, ProductoId, MovimientoId, Tipo, Entrada, Salida, Saldo)
select dateadd(day, -30, getdate()), ProductoId, 1, 'INGRESO', Stock, 0, Stock from Producto;
go

-- Más movimientos usando los mismos procedimientos del sistema
declare @Id int, @Numero varchar(12);

-- Una compra al proveedor
exec Movimiento_Registrar 'INGRESO', 2, 'GR-001-004521', null, N'Reposición quincenal', 3, @Id output, @Numero output;
exec Movimiento_AgregarDetalle @Id, 1, 20;   -- Pastillas de freno
exec Movimiento_AgregarDetalle @Id, 4, 40;   -- Filtro de aceite

-- Una salida ya aprobada por el jefe
exec Movimiento_Registrar 'SALIDA', null, null, N'Taller de servicio - Sede Surquillo', N'Mantenimientos de flota', 3, @Id output, @Numero output;
exec Movimiento_AgregarDetalle @Id, 1, 30;
exec Movimiento_AgregarDetalle @Id, 7, 60;
exec Movimiento_Aprobar @Id, 2;

-- Una salida pendiente de aprobación
exec Movimiento_Registrar 'SALIDA', null, null, N'Sucursal Los Olivos', N'Pedido semanal', 3, @Id output, @Numero output;
exec Movimiento_AgregarDetalle @Id, 4, 12;
exec Movimiento_AgregarDetalle @Id, 15, 8;
go

-- Verificación
exec Dashboard_Resumen;
go
