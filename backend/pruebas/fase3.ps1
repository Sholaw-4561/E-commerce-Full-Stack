param([string]$BaseUrl = "http://localhost:5085")

$ErrorActionPreference = "Stop"

function Request {
    param([string]$Name, [string]$Method, [string]$Path, [object]$Body = $null)
    $requestArgs = @{ Uri = "$BaseUrl$Path"; Method = $Method; UseBasicParsing = $true }
    if ($null -ne $Body) {
        $requestArgs.ContentType = "application/json"
        $requestArgs.Body = ConvertTo-Json -InputObject $Body -Depth 20 -Compress
    }

    try {
        $response = Invoke-WebRequest @requestArgs
        $status = [int]$response.StatusCode
        $content = if ($status -eq 204) { "" } else { [string]$response.Content }
    }
    catch {
        $response = $_.Exception.Response
        if ($null -eq $response) { throw }
        $status = [int]$response.StatusCode
        $reader = New-Object System.IO.StreamReader($response.GetResponseStream())
        $content = $reader.ReadToEnd()
        $reader.Dispose()
    }

    [Console]::WriteLine("[$Name] HTTP $status")
    if ($content) { [Console]::WriteLine($content) }
    $json = $null
    if ($content) {
        try { $json = ConvertFrom-Json -InputObject $content } catch { $json = $content }
    }
    return [pscustomobject]@{ Status = $status; Body = $content; Json = $json }
}

function CreateUser([string]$Name) {
    $mail = "$Name.$([guid]::NewGuid().ToString('N'))@example.test"
    $r = Request "registro-$Name" POST "/api/auth/registro" @{
        nombre = "Prueba"; apellidos = $Name; email = $mail
        telefono = "5551234567"; password = "Local-Test-123"
    }
    if ($r.Status -ne 201) { throw "Falló la creación del usuario de pruebas." }
    return $r.Json
}

function CreateProduct([string]$Name, [int]$Category, [decimal]$Price, [int]$Stock, [string]$Image = "https://example.test/item.jpg", [bool]$Active = $true) {
    $r = Request "crear-producto-$Name" POST "/api/productos" @{
        nombre = $Name; descripcion = "Producto temporal de pruebas"; precio = $Price
        stock = $Stock; imagenUrl = $Image; categoriaId = $Category; activo = $Active
    }
    if ($r.Status -ne 201) { throw "Falló la creación del producto $Name." }
    return $r.Json
}

function AddItem([int]$User, [int]$Product, [int]$Quantity) {
    return Request "carrito-$Product-$Quantity" POST "/api/carrito/items" @{
        usuarioId = $User; productoId = $Product; cantidad = $Quantity
    }
}

function SetStock($Product, [int]$Stock) {
    return Request "stock-producto-$($Product.id)-$Stock" PUT "/api/productos/$($Product.id)" @{
        nombre = $Product.nombre; descripcion = $Product.descripcion; precio = $Product.precio
        stock = $Stock; imagenUrl = $Product.imagenUrl
        categoriaId = $Product.categoriaId; activo = $Product.activo
    }
}

function CreateAddress([int]$User, [string]$Street, [bool]$Default = $false) {
    $r = Request "direccion-$Street" POST "/api/direcciones?usuarioId=$User" @{
        calle = $Street; numeroExterior = "10"; numeroInterior = $null
        colonia = "Centro"; ciudad = "CDMX"; estado = "CDMX"
        codigoPostal = "01000"; referencias = $null; predeterminada = $Default
    }
    if ($r.Status -ne 201) { throw "Falló la creación de la dirección $Street." }
    return $r.Json
}

function Checkout([int]$User, [int]$Address, [string]$Payment = "Tarjeta") {
    return Request "checkout-$Payment" POST "/api/pedidos" @{
        usuarioId = $User; direccionId = $Address; metodoPago = $Payment
    }
}

$tag = [guid]::NewGuid().ToString("N").Substring(0, 8)
$user = CreateUser "fase3-$tag"
$other = CreateUser "otro-$tag"
$uid = [int]$user.id
$otherUid = [int]$other.id

Request "perfil-campos" GET "/api/auth/perfil?usuarioId=$uid" | Out-Null
Request "duplicado-mayusculas" POST "/api/auth/registro" @{
    nombre = "Prueba"; apellidos = "Duplicado"; email = $user.email.ToUpperInvariant()
    telefono = "5551234567"; password = "Local-Test-123"
} | Out-Null
Request "correo-invalido" POST "/api/auth/registro" @{
    nombre = "Prueba"; apellidos = "Correo"; email = "correo-invalido"
    telefono = "5551234567"; password = "Local-Test-123"
} | Out-Null
Request "password-corta" POST "/api/auth/registro" @{
    nombre = "Prueba"; apellidos = "Clave"; email = "corta-$tag@example.test"
    telefono = "5551234567"; password = "123"
} | Out-Null

$category = Request "crear-categoria" POST "/api/categorias" @{
    nombre = "Fase3-$tag"; descripcion = "Categoría temporal"; activa = $true
}
$cid = [int]$category.Json.id
Request "categoria-desactivar-1" DELETE "/api/categorias/$cid" | Out-Null
Request "categoria-desactivar-2" DELETE "/api/categorias/$cid" | Out-Null
Request "categoria-incluir-inactivas" GET "/api/categorias?incluirInactivas=true" | Out-Null
Request "categoria-catalogo-activo" GET "/api/categorias" | Out-Null
$category = Request "categoria-reactivar" PUT "/api/categorias/$cid" @{
    nombre = "Fase3-$tag"; descripcion = "Categoría temporal"; activa = $true
}
$blankImage = CreateProduct "ImagenVacia-$tag" $cid 10 5 ""
Request "imagen-vacia-guardada-null" GET "/api/productos/$($blankImage.id)?incluirInactivos=true" | Out-Null
$spaceImage = CreateProduct "ImagenEspacios-$tag" $cid 10 5 "   "
Request "imagen-espacios-guardada-null" GET "/api/productos/$($spaceImage.id)?incluirInactivos=true" | Out-Null
Request "imagen-url-abc" POST "/api/productos" @{
    nombre = "ImagenInvalida-$tag"; descripcion = "URL inválida"; precio = 10
    stock = 1; imagenUrl = "abc"; categoriaId = $cid; activo = $true
} | Out-Null

$address = CreateAddress $uid "Calle-$tag" $true
$otherAddress = CreateAddress $otherUid "Ajena-$tag" $true
Request "direccion-propia" GET "/api/direcciones/$($address.id)?usuarioId=$uid" | Out-Null
Request "direccion-ajena-get" GET "/api/direcciones/$($address.id)?usuarioId=$otherUid" | Out-Null
Request "direccion-ajena-put" PUT "/api/direcciones/$($address.id)?usuarioId=$otherUid" @{
    calle = "No autorizada"; numeroExterior = "10"; colonia = "Centro"
    ciudad = "CDMX"; estado = "CDMX"; codigoPostal = "01000"; predeterminada = $true
} | Out-Null
Request "direccion-ajena-delete" DELETE "/api/direcciones/$($address.id)?usuarioId=$otherUid" | Out-Null
$default2 = CreateAddress $uid "Default2-$tag" $true
Request "direcciones-default" GET "/api/direcciones?usuarioId=$uid" | Out-Null

$productA = CreateProduct "CarritoA-$tag" $cid 25 10
$productB = CreateProduct "CarritoB-$tag" $cid 25 1
Request "carrito-cantidad-cero" POST "/api/carrito/items" @{
    usuarioId = $uid; productoId = $productA.id; cantidad = 0
} | Out-Null
Request "carrito-mas-stock" POST "/api/carrito/items" @{
    usuarioId = $uid; productoId = $productB.id; cantidad = 2
} | Out-Null
AddItem $uid $productA.id 1 | Out-Null
AddItem $uid $productA.id 2 | Out-Null
$mergedCart = Request "carrito-renglon-unico-suma" GET "/api/carrito?usuarioId=$uid"
Request "carrito-quitar-renglon" DELETE "/api/carrito/items/$($mergedCart.Json.items[0].id)?usuarioId=$uid" | Out-Null
Request "carrito-vacio-cero" GET "/api/carrito?usuarioId=$uid" | Out-Null

$p998 = CreateProduct "Precio998-$tag" $cid 998 3
$p999 = CreateProduct "Precio999-$tag" $cid 999 3
AddItem $uid $p998.id 1 | Out-Null
$order998 = Checkout $uid $default2.id
AddItem $uid $p999.id 1 | Out-Null
$order999 = Checkout $uid $default2.id "Transferencia"
Checkout $uid $default2.id | Out-Null
Checkout $uid $otherAddress.id | Out-Null
Checkout $uid $default2.id "Efectivo" | Out-Null

$atomicA = CreateProduct "AtomicoA-$tag" $cid 30 5
$atomicB = CreateProduct "AtomicoB-$tag" $cid 40 1
AddItem $uid $atomicA.id 1 | Out-Null
AddItem $uid $atomicB.id 1 | Out-Null
SetStock $atomicB 0 | Out-Null
$beforeA = Request "atomico-antes-A" GET "/api/productos/$($atomicA.id)?incluirInactivos=true"
$beforeB = Request "atomico-antes-B" GET "/api/productos/$($atomicB.id)?incluirInactivos=true"
$beforeCart = Request "atomico-antes-carrito" GET "/api/carrito?usuarioId=$uid"
$beforeOrders = Request "atomico-antes-pedidos" GET "/api/admin/pedidos"
Checkout $uid $default2.id | Out-Null
$afterA = Request "atomico-despues-A" GET "/api/productos/$($atomicA.id)?incluirInactivos=true"
$afterB = Request "atomico-despues-B" GET "/api/productos/$($atomicB.id)?incluirInactivos=true"
$afterCart = Request "atomico-despues-carrito" GET "/api/carrito?usuarioId=$uid"
$afterOrders = Request "atomico-despues-pedidos" GET "/api/admin/pedidos"
[Console]::WriteLine("[atomicidad] A $($beforeA.Json.stock)->$($afterA.Json.stock); B $($beforeB.Json.stock)->$($afterB.Json.stock); carritoIgual=$($beforeCart.Body -ceq $afterCart.Body); pedidos $($beforeOrders.Json.Count)->$($afterOrders.Json.Count)")
foreach ($item in $afterCart.Json.items) {
    Request "atomic-limpiar-item-$($item.id)" DELETE "/api/carrito/items/$($item.id)?usuarioId=$uid" | Out-Null
}

$stockProduct = CreateProduct "StockCancel-$tag" $cid 50 4
AddItem $uid $stockProduct.id 2 | Out-Null
Request "stock-antes-compra" GET "/api/productos/$($stockProduct.id)?incluirInactivos=true" | Out-Null
$stockOrder = Checkout $uid $default2.id
Request "stock-despues-compra" GET "/api/productos/$($stockProduct.id)?incluirInactivos=true" | Out-Null
Request "stock-cancelar-una-vez" PUT "/api/pedidos/$($stockOrder.Json.id)/cancelar?usuarioId=$uid" | Out-Null
Request "stock-despues-cancelar" GET "/api/productos/$($stockProduct.id)?incluirInactivos=true" | Out-Null
Request "stock-cancelar-segunda-vez" PUT "/api/pedidos/$($stockOrder.Json.id)/cancelar?usuarioId=$uid" | Out-Null
Request "stock-final" GET "/api/productos/$($stockProduct.id)?incluirInactivos=true" | Out-Null

Request "pedido-ajeno-get" GET "/api/pedidos/$($order998.Json.id)?usuarioId=$otherUid" | Out-Null
Request "pedido-ajeno-cancelar" PUT "/api/pedidos/$($order998.Json.id)/cancelar?usuarioId=$otherUid" | Out-Null
Request "estado-pendiente-enviado" PUT "/api/admin/pedidos/$($order998.Json.id)/estado" @{ estado = "Enviado" } | Out-Null
Request "estado-pendiente-pagado" PUT "/api/admin/pedidos/$($order998.Json.id)/estado" @{ estado = "Pagado" } | Out-Null
Request "estado-pagado-enviado" PUT "/api/admin/pedidos/$($order998.Json.id)/estado" @{ estado = "Enviado" } | Out-Null
Request "estado-enviado-entregado" PUT "/api/admin/pedidos/$($order998.Json.id)/estado" @{ estado = "Entregado" } | Out-Null
Request "estado-entregado-cancelado" PUT "/api/admin/pedidos/$($order998.Json.id)/estado" @{ estado = "Cancelado" } | Out-Null
Request "estado-cancelado-pagado" PUT "/api/admin/pedidos/$($stockOrder.Json.id)/estado" @{ estado = "Pagado" } | Out-Null
Request "estado-foo" PUT "/api/admin/pedidos/$($order998.Json.id)/estado" @{ estado = "Foo" } | Out-Null
Request "estado-pedido-inexistente" PUT "/api/admin/pedidos/2147483647/estado" @{ estado = "Pagado" } | Out-Null
Request "admin-filtrar-pendientes" GET "/api/admin/pedidos?estado=Pendiente" | Out-Null
Request "admin-filtrar-estado-invalido" GET "/api/admin/pedidos?estado=Foo" | Out-Null

$inactive = CreateProduct "Inactivo-$tag" $cid 12 2
Request "inactivo-delete-1" DELETE "/api/productos/$($inactive.id)" | Out-Null
Request "inactivo-delete-2" DELETE "/api/productos/$($inactive.id)" | Out-Null
Request "inactivo-get-404" GET "/api/productos/$($inactive.id)" | Out-Null
Request "inactivo-get-incluir" GET "/api/productos/$($inactive.id)?incluirInactivos=true" | Out-Null
Request "inactivo-catalogo" GET "/api/productos?buscar=Inactivo-$tag" | Out-Null
Request "ruta-inexistente-404" GET "/api/ruta-inexistente-$tag" | Out-Null

$orders = Request "admin-todos-pedidos" GET "/api/admin/pedidos"
$summary = Request "admin-resumen" GET "/api/admin/resumen"
$sum = ($orders.Json | Where-Object { $_.estado -in @("Pagado", "Enviado", "Entregado") } | Measure-Object -Property total -Sum).Sum
$products = Request "admin-productos-incluyendo-inactivos" GET "/api/productos?incluirInactivos=true"
$expectedLow = @($products.Json | Where-Object { $_.activo -and $_.stock -le 5 } | ForEach-Object { $_.id } | Sort-Object)
$actualLow = @($summary.Json.productosStockBajo | ForEach-Object { $_.id } | Sort-Object)
[Console]::WriteLine("[resumen-manual] id,estado,total")
foreach ($order in $orders.Json) { [Console]::WriteLine("$($order.id),$($order.estado),$($order.total)") }
[Console]::WriteLine("[resumen-comparacion] sumaManual=$sum; ventasAPI=$($summary.Json.ventasTotales); stockBajoEsperado=$($expectedLow -join ','); stockBajoAPI=$($actualLow -join ',')")

