-- Ejecutar manualmente en SSMS, exclusivamente en la base de demostracion.
-- No modifica categorias ni productos existentes: se insertan solo si faltan.
-- Si ya hay categorias con el mismo nombre, se usa la de menor Id.
USE [TiendaDB];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @Categorias TABLE (
    Nombre nvarchar(60) NOT NULL PRIMARY KEY,
    Descripcion nvarchar(300) NOT NULL
);
INSERT INTO @Categorias (Nombre, Descripcion) VALUES
    (N'Computadoras', N'Equipos para trabajo y estudio'),
    (N'Accesorios', N'Accesorios para computadora'),
    (N'Audio', N'Dispositivos de audio personal'),
    (N'Almacenamiento', N'Unidades y memorias para archivos');

DECLARE @Productos TABLE (
    Categoria nvarchar(60) NOT NULL,
    Nombre nvarchar(100) NOT NULL,
    Descripcion nvarchar(500) NOT NULL,
    Precio decimal(18, 2) NOT NULL,
    Stock int NOT NULL,
    Slug varchar(100) NOT NULL,
    Activo bit NOT NULL,
    PRIMARY KEY (Categoria, Nombre)
);
INSERT INTO @Productos (Categoria, Nombre, Descripcion, Precio, Stock, Slug, Activo) VALUES
    (N'Computadoras', N'Laptop básica 14 pulgadas', N'Equipo compacto para tareas cotidianas', 8999.00, 12, 'laptop-basica-14-pulgadas', 1),
    (N'Computadoras', N'Laptop profesional 15 pulgadas', N'Equipo portátil para trabajo', 16999.00, 8, 'laptop-profesional-15-pulgadas', 1),
    (N'Computadoras', N'Monitor Full HD 24 pulgadas', N'Pantalla para oficina y estudio', 2499.00, 15, 'monitor-full-hd-24-pulgadas', 1),
    (N'Computadoras', N'Mini PC de escritorio', N'Computadora compacta de escritorio', 6799.00, 7, 'mini-pc-de-escritorio', 1),
    (N'Computadoras', N'Soporte para laptop', N'Soporte ajustable para escritorio', 549.00, 30, 'soporte-para-laptop', 1),
    (N'Accesorios', N'Mouse inalámbrico ergonómico', N'Mouse cómodo para uso diario', 349.00, 4, 'mouse-inalambrico-ergonomico', 1),
    (N'Accesorios', N'Teclado mecánico compacto', N'Teclado compacto con cable', 1299.00, 14, 'teclado-mecanico-compacto', 1),
    (N'Accesorios', N'Cámara web Full HD', N'Cámara para videollamadas', 899.00, 18, 'camara-web-full-hd', 1),
    (N'Accesorios', N'Concentrador USB C', N'Adaptador con varios puertos', 749.00, 22, 'concentrador-usb-c', 1),
    (N'Accesorios', N'Teclado inalámbrico', N'Teclado ligero para escritorio', 599.00, 10, 'teclado-inalambrico', 0),
    (N'Audio', N'Audífonos inalámbricos', N'Audífonos para música y llamadas', 1199.00, 20, 'audifonos-inalambricos', 1),
    (N'Audio', N'Audífonos de diadema', N'Audífonos con micrófono integrado', 799.00, 25, 'audifonos-de-diadema', 1),
    (N'Audio', N'Bocina Bluetooth portátil', N'Bocina compacta recargable', 1499.00, 16, 'bocina-bluetooth-portatil', 1),
    (N'Audio', N'Micrófono USB', N'Micrófono para llamadas y grabación', 1099.00, 9, 'microfono-usb', 1),
    (N'Audio', N'Bocinas para escritorio', N'Par de bocinas para computadora', 699.00, 17, 'bocinas-para-escritorio', 1),
    (N'Almacenamiento', N'Memoria microSD 128 GB', N'Tarjeta para almacenar archivos', 399.00, 5, 'memoria-microsd-128-gb', 1),
    (N'Almacenamiento', N'Disco SSD externo 1 TB', N'Unidad portátil de estado sólido', 1899.00, 11, 'disco-ssd-externo-1-tb', 1),
    (N'Almacenamiento', N'Memoria USB 64 GB', N'Unidad USB para documentos', 249.00, 40, 'memoria-usb-64-gb', 1),
    (N'Almacenamiento', N'Disco duro externo 2 TB', N'Unidad portátil para respaldos', 1699.00, 13, 'disco-duro-externo-2-tb', 1),
    (N'Almacenamiento', N'Unidad SSD interna 500 GB', N'Unidad de estado sólido interna', 1099.00, 19, 'unidad-ssd-interna-500-gb', 1);

BEGIN TRY
    BEGIN TRANSACTION;

    INSERT INTO dbo.Categorias (Nombre, Descripcion, Activa)
    SELECT nueva.Nombre, nueva.Descripcion, 1
    FROM @Categorias AS nueva
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.Categorias AS existente WITH (UPDLOCK, HOLDLOCK)
        WHERE existente.Nombre = nueva.Nombre
    );

    INSERT INTO dbo.Productos
        (Nombre, Descripcion, Precio, Stock, ImagenUrl, CategoriaId, Activo, FechaAlta)
    SELECT nuevo.Nombre, nuevo.Descripcion, nuevo.Precio, nuevo.Stock,
        CONCAT('https://picsum.photos/seed/', nuevo.Slug, '/600/600'),
        categoria.Id, nuevo.Activo, SYSUTCDATETIME()
    FROM @Productos AS nuevo
    CROSS APPLY (
        SELECT TOP (1) existente.Id
        FROM dbo.Categorias AS existente
        WHERE existente.Nombre = nuevo.Categoria
        ORDER BY existente.Id
    ) AS categoria
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.Productos AS existente WITH (UPDLOCK, HOLDLOCK)
        WHERE existente.Nombre = nuevo.Nombre AND existente.CategoriaId = categoria.Id
    );

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;

-- Incluye los productos existentes de estas categorias, no solo los insertados.
SELECT categoria.Nombre AS Categoria, COUNT(producto.Id) AS TotalProductos,
    SUM(CASE WHEN producto.Id IS NOT NULL AND
        (producto.ImagenUrl IS NULL OR LTRIM(RTRIM(producto.ImagenUrl)) = '')
        THEN 1 ELSE 0 END) AS ProductosSinImagen
FROM dbo.Categorias AS categoria
INNER JOIN @Categorias AS demo ON demo.Nombre = categoria.Nombre
LEFT JOIN dbo.Productos AS producto ON producto.CategoriaId = categoria.Id
GROUP BY categoria.Nombre
ORDER BY categoria.Nombre;
