-- ============================================================
-- BASE DE DATOS: BDCARPINTERIA
-- ============================================================

IF DB_ID('BDCARPINTERIA') IS NULL
BEGIN
    CREATE DATABASE BDCARPINTERIA;
END
GO

USE BDCARPINTERIA;
GO

-- ============================================================
-- MÓDULO 1: ADMINISTRACIÓN (Personal y Usuarios)
-- ============================================================

-- 1. CRUD Personal
CREATE TABLE dbo.Personal (
    IdPersonal    INT IDENTITY(1,1) PRIMARY KEY,
    CI            VARCHAR(20)   NOT NULL UNIQUE,
    Nombres       VARCHAR(80)   NOT NULL,
    Apellidos     VARCHAR(80)   NOT NULL,
    Cargo         VARCHAR(50)   NOT NULL,
    Telefono      VARCHAR(20)   NOT NULL,
    Direccion     VARCHAR(180)  NULL,
    Sueldo        DECIMAL(10,2) NOT NULL DEFAULT 0 CHECK (Sueldo >= 0),
    FechaIngreso  DATE          NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    Estado        VARCHAR(20)   NOT NULL DEFAULT 'Activo' CHECK (Estado IN ('Activo', 'Inactivo'))
);
GO

-- 2. CRUD Usuarios (compatible con LoginCarpin)
CREATE TABLE dbo.Usuario (
    IdUsuario      INT IDENTITY(1,1) PRIMARY KEY,
    IdPersonal     INT          NULL,
    NombreUsuario  VARCHAR(50)  NOT NULL UNIQUE,
    Contrasena     VARCHAR(100) NOT NULL,
    Rol            VARCHAR(30)  NOT NULL DEFAULT 'Carpintero'
                   CHECK (Rol IN ('Administrador', 'Vendedor', 'Carpintero')),
    Estado         VARCHAR(20)  NOT NULL DEFAULT 'Activo' CHECK (Estado IN ('Activo', 'Inactivo')),
    FechaCreacion  DATETIME     NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Usuario_Personal FOREIGN KEY (IdPersonal) REFERENCES dbo.Personal(IdPersonal)
);
GO

-- ============================================================
-- MÓDULO 2: VENTAS (Productos, Proveedores y Facturas)
-- ============================================================

-- 3. CRUD Proveedores
CREATE TABLE dbo.Proveedor (
    IdProveedor    INT IDENTITY(1,1) PRIMARY KEY,
    NombreEmpresa  VARCHAR(120) NOT NULL,
    NombreContacto VARCHAR(100) NOT NULL,
    Telefono       VARCHAR(20)  NOT NULL,
    Correo         VARCHAR(100) NULL,
    Direccion      VARCHAR(180) NULL,
    NitRfc         VARCHAR(30)  NULL,
    Estado         VARCHAR(20)  NOT NULL DEFAULT 'Activo' CHECK (Estado IN ('Activo', 'Inactivo'))
);
GO

-- 4. CRUD Productos
CREATE TABLE dbo.Producto (
    IdProducto       INT IDENTITY(1,1) PRIMARY KEY,
    Codigo           VARCHAR(20)   NOT NULL UNIQUE,
    Nombre           VARCHAR(120)  NOT NULL,
    Categoria        VARCHAR(50)   NOT NULL,
    Medidas          VARCHAR(60)   NULL,
    MaderaPrincipal  VARCHAR(60)   NOT NULL,
    PrecioVenta      DECIMAL(10,2) NOT NULL DEFAULT 0 CHECK (PrecioVenta >= 0),
    Stock            INT           NOT NULL DEFAULT 0 CHECK (Stock >= 0),
    Estado           VARCHAR(20)   NOT NULL DEFAULT 'Disponible' CHECK (Estado IN ('Disponible', 'Agotado', 'Inactivo'))
);
GO

-- ============================================================
-- MÓDULO 3: INVENTARIO (Materiales)
-- ============================================================

-- 5. CRUD Materiales
CREATE TABLE dbo.Material (
    IdMaterial     INT IDENTITY(1,1) PRIMARY KEY,
    IdProveedor    INT           NOT NULL,
    Codigo         VARCHAR(20)   NOT NULL UNIQUE,
    Nombre         VARCHAR(120)  NOT NULL,
    TipoMaterial   VARCHAR(50)   NOT NULL,
    UnidadMedida   VARCHAR(30)   NOT NULL,
    StockActual    DECIMAL(10,2) NOT NULL DEFAULT 0 CHECK (StockActual >= 0),
    StockMinimo    DECIMAL(10,2) NOT NULL DEFAULT 5 CHECK (StockMinimo >= 0),
    CostoUnitario  DECIMAL(10,2) NOT NULL DEFAULT 0 CHECK (CostoUnitario >= 0),
    Estado         VARCHAR(20)   NOT NULL DEFAULT 'Disponible' CHECK (Estado IN ('Disponible', 'Stock Bajo', 'Inactivo')),
    CONSTRAINT FK_Material_Proveedor FOREIGN KEY (IdProveedor) REFERENCES dbo.Proveedor(IdProveedor)
);
GO

-- ============================================================
-- MÓDULO 4: PRODUCCIÓN (Pedidos y Trabajos)
-- ============================================================

-- 6. CRUD Pedidos
CREATE TABLE dbo.Pedido (
    IdPedido           INT IDENTITY(1,1) PRIMARY KEY,
    CodigoPedido       VARCHAR(20)   NOT NULL UNIQUE,
    IdProducto         INT           NULL,
    IdUsuario          INT           NULL,
    NombreCliente      VARCHAR(120)  NOT NULL,
    TelefonoCliente    VARCHAR(20)   NOT NULL,
    DescripcionMueble  VARCHAR(160)  NOT NULL,
    Medidas            VARCHAR(60)   NULL,
    Cantidad           INT           NOT NULL DEFAULT 1 CHECK (Cantidad >= 1),
    PrecioAcordado     DECIMAL(10,2) NOT NULL DEFAULT 0 CHECK (PrecioAcordado >= 0),
    Anticipo           DECIMAL(10,2) NOT NULL DEFAULT 0 CHECK (Anticipo >= 0),
    Saldo              AS (PrecioAcordado - Anticipo),
    FechaPedido        DATE          NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    FechaEntrega       DATE          NOT NULL,
    Estado             VARCHAR(30)   NOT NULL DEFAULT 'Pendiente'
                       CHECK (Estado IN ('Pendiente', 'En Taller', 'Terminado', 'Entregado', 'Cancelado')),
    CONSTRAINT FK_Pedido_Producto FOREIGN KEY (IdProducto) REFERENCES dbo.Producto(IdProducto),
    CONSTRAINT FK_Pedido_Usuario  FOREIGN KEY (IdUsuario)  REFERENCES dbo.Usuario(IdUsuario)
);
GO

-- 7. CRUD Trabajos
CREATE TABLE dbo.Trabajo (
    IdTrabajo       INT IDENTITY(1,1) PRIMARY KEY,
    IdPedido        INT           NOT NULL,
    IdPersonal      INT           NOT NULL,
    IdMaterial      INT           NULL,
    Etapa           VARCHAR(30)   NOT NULL DEFAULT 'Corte'
                    CHECK (Etapa IN ('Corte', 'Armado', 'Lijado', 'Barnizado', 'Terminado')),
    CantidadUsada   DECIMAL(10,2) NOT NULL DEFAULT 0 CHECK (CantidadUsada >= 0),
    FechaInicio     DATE          NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    FechaFin        DATE          NULL,
    Observaciones   VARCHAR(250)  NULL,
    Estado          VARCHAR(25)   NOT NULL DEFAULT 'En Proceso'
                    CHECK (Estado IN ('En Proceso', 'Pausado', 'Finalizado')),
    CONSTRAINT FK_Trabajo_Pedido   FOREIGN KEY (IdPedido)   REFERENCES dbo.Pedido(IdPedido),
    CONSTRAINT FK_Trabajo_Personal FOREIGN KEY (IdPersonal) REFERENCES dbo.Personal(IdPersonal),
    CONSTRAINT FK_Trabajo_Material FOREIGN KEY (IdMaterial) REFERENCES dbo.Material(IdMaterial)
);
GO

-- ============================================================
-- FACTURACIÓN Y GANANCIAS
-- ============================================================

-- 8. CRUD Facturas
CREATE TABLE dbo.Factura (
    IdFactura       INT IDENTITY(1,1) PRIMARY KEY,
    NumeroFactura   VARCHAR(20)   NOT NULL UNIQUE,
    IdUsuario       INT           NOT NULL,
    IdPedido        INT           NULL,
    NombreCliente   VARCHAR(120)  NOT NULL,
    CiNitCliente    VARCHAR(30)   NULL,
    FechaEmision    DATETIME      NOT NULL DEFAULT GETDATE(),
    Subtotal        DECIMAL(10,2) NOT NULL DEFAULT 0 CHECK (Subtotal >= 0),
    Descuento       DECIMAL(10,2) NOT NULL DEFAULT 0 CHECK (Descuento >= 0),
    Total           AS (Subtotal - Descuento),
    MetodoPago      VARCHAR(30)   NOT NULL DEFAULT 'Efectivo'
                    CHECK (MetodoPago IN ('Efectivo', 'Transferencia', 'Tarjeta', 'QR')),
    Estado          VARCHAR(20)   NOT NULL DEFAULT 'Pagada' CHECK (Estado IN ('Pagada', 'Pendiente', 'Anulada')),
    CONSTRAINT FK_Factura_Usuario FOREIGN KEY (IdUsuario) REFERENCES dbo.Usuario(IdUsuario),
    CONSTRAINT FK_Factura_Pedido  FOREIGN KEY (IdPedido)  REFERENCES dbo.Pedido(IdPedido)
);
GO

-- 9. Detalle de Factura
CREATE TABLE dbo.DetalleFactura (
    IdDetalleFactura INT IDENTITY(1,1) PRIMARY KEY,
    IdFactura        INT           NOT NULL,
    IdProducto       INT           NOT NULL,
    Cantidad         INT           NOT NULL DEFAULT 1 CHECK (Cantidad >= 1),
    PrecioUnitario   DECIMAL(10,2) NOT NULL DEFAULT 0 CHECK (PrecioUnitario >= 0),
    Subtotal         AS (Cantidad * PrecioUnitario),
    CONSTRAINT FK_DetalleFactura_Factura  FOREIGN KEY (IdFactura)  REFERENCES dbo.Factura(IdFactura) ON DELETE CASCADE,
    CONSTRAINT FK_DetalleFactura_Producto FOREIGN KEY (IdProducto) REFERENCES dbo.Producto(IdProducto)
);
GO

-- 10. CRUD Ganancias
CREATE TABLE dbo.Ganancia (
    IdGanancia      INT IDENTITY(1,1) PRIMARY KEY,
    Fecha           DATE          NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    Concepto        VARCHAR(150)  NOT NULL,
    TipoMovimiento  VARCHAR(20)   NOT NULL CHECK (TipoMovimiento IN ('Ingreso', 'Egreso')),
    MontoIngreso    DECIMAL(10,2) NOT NULL DEFAULT 0 CHECK (MontoIngreso >= 0),
    MontoEgreso     DECIMAL(10,2) NOT NULL DEFAULT 0 CHECK (MontoEgreso >= 0),
    UtilidadNeta    AS (MontoIngreso - MontoEgreso),
    IdFactura       INT           NULL,
    IdMaterial      INT           NULL,
    Observaciones   VARCHAR(220)  NULL,
    CONSTRAINT FK_Ganancia_Factura  FOREIGN KEY (IdFactura)  REFERENCES dbo.Factura(IdFactura),
    CONSTRAINT FK_Ganancia_Material FOREIGN KEY (IdMaterial) REFERENCES dbo.Material(IdMaterial)
);
GO

-- ============================================================
-- NUEVOS REGISTROS DE PRUEBA PARA TU PROYECTO
-- ============================================================

-- 1. Personal
INSERT INTO dbo.Personal (CI, Nombres, Apellidos, Cargo, Telefono, Direccion, Sueldo, FechaIngreso, Estado) VALUES
('9124580', 'Anabela',  'Acahuana', 'Administradora',     '72104511', 'Av. Circunvalación #140', 3800.00, '2025-03-01', 'Activo'),
('8341092', 'Rodrigo',  'Vargas',   'Maestro Carpintero', '72104512', 'Calle Bolívar #88',       3400.00, '2025-04-10', 'Activo'),
('7895412', 'Paola',    'Choque',   'Vendedor',           '72104513', 'Zona Norte Calle 5',      2800.00, '2025-06-15', 'Activo'),
('9562130', 'Miguel',   'Condori',  'Ayudante',           '72104514', 'Av. Independencia #52',   2200.00, '2025-08-01', 'Activo');
GO

-- 2. Usuarios
INSERT INTO dbo.Usuario (IdPersonal, NombreUsuario, Contrasena, Rol, Estado) VALUES
(1, 'admin',   '1234', 'Administrador', 'Activo'),
(2, 'rodrigo', '1234', 'Carpintero',    'Activo'),
(3, 'paola',   '1234', 'Vendedor',      'Activo');
GO

-- 3. Proveedores
INSERT INTO dbo.Proveedor (NombreEmpresa, NombreContacto, Telefono, Correo, Direccion, NitRfc, Estado) VALUES
('Barraca San José',       'Esteban Flores',  '73312001', 'ventas@barracasanjose.com', 'Av. Petrolera Km 1.5', '1045210018', 'Activo'),
('Maderas del Valle',      'Carmen Salgado',  '73312002', 'carmen@maderasvalle.com',   'Parque Industrial #12','2089123011', 'Activo'),
('Ferretería El Tornillo', 'Héctor Mamani',   '73312003', 'pedidos@eltornillo.com',    'Calle Esteban Arze #41','3012456014', 'Activo');
GO

-- 4. Productos
INSERT INTO dbo.Producto (Codigo, Nombre, Categoria, Medidas, MaderaPrincipal, PrecioVenta, Stock, Estado) VALUES
('PROD-01', 'Puerta Tablero Clásica',     'Puertas',    '210 x 90 x 4 cm',  'Cedro',  1950.00, 2, 'Disponible'),
('PROD-02', 'Juego de Comedor 4 Sillas',  'Comedor',    '140 x 85 x 75 cm', 'Pino',   2600.00, 1, 'Disponible'),
('PROD-03', 'Velador 2 Cajones',          'Dormitorio', '50 x 40 x 55 cm',  'Pino',    490.00, 4, 'Disponible'),
('PROD-04', 'Escritorio Estudiantil',     'Oficina',    '120 x 60 x 75 cm', 'Roble',  1350.00, 3, 'Disponible');
GO

-- 5. Materiales
INSERT INTO dbo.Material (IdProveedor, Codigo, Nombre, TipoMaterial, UnidadMedida, StockActual, StockMinimo, CostoUnitario, Estado) VALUES
(1, 'MAT-01', 'Tablón de Pino Cepillado 1"', 'Madera Sólida', 'Pie Tablar', 90.00, 25.00,  42.00, 'Disponible'),
(2, 'MAT-02', 'Tabla de Cedro Rojo 1.5"',    'Madera Sólida', 'Pie Tablar', 14.00, 20.00,  78.00, 'Stock Bajo'),
(1, 'MAT-03', 'Triplay Enchapado 15mm',      'Tablero',       'Hoja',       12.00,  5.00, 230.00, 'Disponible'),
(3, 'MAT-04', 'Barniz Marino Mate 1L',       'Barniz',        'Litro',       3.00,  6.00,  85.00, 'Stock Bajo');
GO

-- 6. Pedidos
INSERT INTO dbo.Pedido (CodigoPedido, IdProducto, IdUsuario, NombreCliente, TelefonoCliente, DescripcionMueble, Medidas, Cantidad, PrecioAcordado, Anticipo, FechaPedido, FechaEntrega, Estado) VALUES
('PED-01', 1, 3, 'Sra. Beatriz Guzmán', '76410011', 'Puerta tablero de cedro con marco incluido', '210 x 90 cm',      1, 1950.00, 1000.00, '2026-11-22', '2026-12-10', 'En Taller'),
('PED-02', 2, 1, 'Sr. Daniel Morales',  '76410022', 'Comedor de pino 4 sillas tono nogal claro',  '140 x 85 x 75 cm', 1, 2600.00, 1300.00, '2026-11-26', '2026-12-16', 'Pendiente'),
('PED-03', 4, 3, 'Lic. Sofía Herrera',  '76410033', 'Escritorio de roble con dos cajones',        '120 x 60 x 75 cm', 2, 2700.00, 2700.00, '2026-11-12', '2026-11-29', 'Entregado');
GO

-- 7. Trabajos
INSERT INTO dbo.Trabajo (IdPedido, IdPersonal, IdMaterial, Etapa, CantidadUsada, FechaInicio, FechaFin, Observaciones, Estado) VALUES
(1, 2, 2, 'Armado',    18.00, '2026-11-23', NULL,         'Falta lijado fino y barniz', 'En Proceso'),
(2, 4, 1, 'Corte',     24.00, '2026-11-28', NULL,         'Piezas cortadas esperando armado', 'En Proceso'),
(3, 2, 4, 'Terminado',  2.00, '2026-11-14', '2026-11-28', 'Entregado conforme', 'Finalizado');
GO

-- 8. Facturas
INSERT INTO dbo.Factura (NumeroFactura, IdUsuario, IdPedido, NombreCliente, CiNitCliente, Subtotal, Descuento, MetodoPago, Estado) VALUES
('FAC-001', 3, 3, 'Lic. Sofía Herrera',  '6451209', 2700.00,   0.00, 'QR',       'Pagada'),
('FAC-002', 1, 1, 'Sra. Beatriz Guzmán', '5123498', 1950.00, 100.00, 'Efectivo', 'Pendiente');
GO

-- 9. Detalle de Facturas
INSERT INTO dbo.DetalleFactura (IdFactura, IdProducto, Cantidad, PrecioUnitario) VALUES
(1, 4, 2, 1350.00),
(2, 1, 1, 1950.00);
GO

-- 10. Ganancias
INSERT INTO dbo.Ganancia (Fecha, Concepto, TipoMovimiento, MontoIngreso, MontoEgreso, IdFactura, IdMaterial, Observaciones) VALUES
('2026-11-29', 'Cobro total Factura FAC-001',     'Ingreso', 2700.00,    0.00, 1, NULL, 'Pago por QR completado'),
('2026-11-22', 'Anticipo Pedido PED-01',          'Ingreso', 1000.00,    0.00, 2, NULL, 'Adelanto en efectivo'),
('2026-11-21', 'Compra de 30 pies de Pino',       'Egreso',     0.00, 1260.00, NULL, 1, 'Material para comedor'),
('2026-11-23', 'Compra de 4 litros de Barniz',    'Egreso',     0.00,  340.00, NULL, 4, 'Reposición de taller');
GO