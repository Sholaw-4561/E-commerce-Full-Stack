param(
    [string]$BaseUrl = "http://localhost:5085",
    [string]$AdminEmail = $env:ADMIN_SEED_EMAIL,
    [string]$AdminPassword = $env:ADMIN_SEED_PASSWORD
)

$ErrorActionPreference = "Stop"
$script:CheckoutNumber = 0
$script:TokensByUserId = @{}
$script:AdminToken = $null

function GetExpectedStatus([string]$Name) {
    switch -Regex ($Name) {
        '^registro-' { return 201 }
        '^login-admin$|^login-valido$' { return 200 }
        '^login-invalido$|^perfil-sin-token$|^anonimo-inactivos-' { return 401 }
        '^cliente-admin-|^cliente-inactivos-' { return 403 }
        '^duplicado-mayusculas$' { return 409 }
        '^(correo-invalido|password-corta|carrito-cantidad-cero|carrito-mas-stock|imagen-url-abc|admin-filtrar-estado-invalido|estado-foo)$' { return 400 }
        '^perfil-campos$|^perfil-claims-no-query$' { return 200 }
        '^crear-categoria$' { return 201 }
        '^categoria-desactivar-' { return 204 }
        '^categoria-incluir-inactivas$|^categoria-catalogo-activo$' { return 200 }
        '^categoria-reactivar$' { return 200 }
        '^crear-producto-' { return 201 }
        '^imagen-(vacia|espacios)-guardada-null$' { return 200 }
        '^crear-direccion-' { return 201 }
        '^direccion-propia$|^direcciones-default$|^direcciones-sin-predeterminada$' { return 200 }
        '^direccion-put-predeterminada$|^direcciones-despues-put$' { return 200 }
        '^direccion-ajena-' { return 404 }
        '^direccion-asociada-pedido$' { return 409 }
        '^direccion-eliminar-default$' { return 204 }
        '^carrito-\d+-\d+$' { return 201 }
        '^stock-producto-' { return 200 }
        '^carrito-renglon-unico-suma$|^carrito-vacio-cero$' { return 200 }
        '^carrito-quitar-renglon$|^atomic-limpiar-item-' { return 204 }
        '^atomico-(antes|despues)-' { return 200 }
        '^checkout-Tarjeta-1$|^checkout-Transferencia-2$|^checkout-Tarjeta-7$' { return 201 }
        '^checkout-Tarjeta-3$|^checkout-Efectivo-5$|^checkout-Tarjeta-6$' { return 400 }
        '^checkout-Tarjeta-4$' { return 404 }
        '^stock-(antes-compra|despues-compra|despues-cancelar|final)$' { return 200 }
        '^stock-cancelar-una-vez$' { return 200 }
        '^stock-cancelar-segunda-vez$' { return 409 }
        '^pedido-ajeno-' { return 404 }
        '^pedido-fecha-utc$' { return 200 }
        '^estado-pendiente-enviado$|^estado-entregado-cancelado$|^estado-cancelado-pagado$' { return 409 }
        '^estado-pendiente-pagado$|^estado-pagado-enviado$|^estado-enviado-entregado$' { return 200 }
        '^estado-pedido-inexistente$' { return 404 }
        '^admin-filtrar-pendientes$|^admin-todos-pedidos$|^admin-resumen$|^admin-productos-incluyendo-inactivos$' { return 200 }
        '^inactivo-delete-' { return 204 }
        '^inactivo-get-404$|^ruta-inexistente-404$' { return 404 }
        '^inactivo-get-incluir$|^inactivo-catalogo$' { return 200 }
        default { return $null }
    }
}

function Request {
    param(
        [string]$Name,
        [string]$Method,
        [string]$Path,
        [object]$Body = $null,
        [string]$TokenOverride = $null,
        [switch]$SinToken
    )

    $userIdForToken = $null
    if ($Path -match '[?&]usuarioId=(\d+)') {
        $userIdForToken = [int]$Matches[1]
    }

    $bodyToSend = $Body
    if ($Body -is [System.Collections.IDictionary] -and $Body.Contains("usuarioId")) {
        $userIdForToken = [int]$Body["usuarioId"]
        $bodyToSend = @{}
        foreach ($key in $Body.Keys) {
            if ($key -ne "usuarioId") {
                $bodyToSend[$key] = $Body[$key]
            }
        }
    }

    $Path = [regex]::Replace($Path, '([?&])usuarioId=\d+', '$1')
    $Path = $Path.Replace("?&", "?").TrimEnd("?", "&")

    $requestArgs = @{ Uri = "$BaseUrl$Path"; Method = $Method; UseBasicParsing = $true }
    $token = $null
    if (-not $SinToken) {
        if ($TokenOverride) {
            $token = $TokenOverride
        } elseif ($Path -match '^/api/admin/' -or
            ($Method -ne "GET" -and $Path -match '^/api/(categorias|productos)(/|$)') -or
            $Path -match 'incluirInactiv[oa]s=true') {
            $token = $script:AdminToken
        } elseif ($null -ne $userIdForToken -and
            $script:TokensByUserId.ContainsKey([string]$userIdForToken)) {
            $token = $script:TokensByUserId[[string]$userIdForToken]
        }
    }
    if ($token) {
        $requestArgs.Headers = @{ Authorization = "Bearer $token" }
    }

    if ($null -ne $bodyToSend) {
        $requestArgs.ContentType = "application/json"
        $requestArgs.Body = ConvertTo-Json -InputObject $bodyToSend -Depth 20 -Compress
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

    $expectedStatus = GetExpectedStatus $Name
    if ($null -eq $expectedStatus) {
        throw "No hay código esperado configurado para la prueba $Name."
    }

    $json = $null
    if ($content) {
        try { $json = ConvertFrom-Json -InputObject $content } catch { $json = $content }
    }
    $displayContent = $content
    if ($null -ne $json -and $json -isnot [string] -and
        $null -ne $json.PSObject.Properties["token"]) {
        $displayJson = ConvertFrom-Json -InputObject (ConvertTo-Json -InputObject $json -Depth 20 -Compress)
        $displayJson.token = "[redacted]"
        $displayContent = ConvertTo-Json -InputObject $displayJson -Depth 20 -Compress
    }

    [Console]::WriteLine("[$Name] esperado HTTP $expectedStatus; real HTTP $status")
    if ($displayContent) { [Console]::WriteLine($displayContent) }
    if ($status -ge 400) {
        $fields = @()
        if ($null -ne $json -and -not ($json -is [string])) {
            $fields = @($json.PSObject.Properties | ForEach-Object { $_.Name })
        }
        if ($fields.Count -ne 1 -or $fields[0] -cne "mensaje" -or
            [string]::IsNullOrWhiteSpace([string]$json.mensaje)) {
            throw "La respuesta de error de $Name debe tener únicamente la propiedad mensaje."
        }
    }
    if ($status -ne $expectedStatus) {
        throw "La prueba $Name esperaba HTTP $expectedStatus y recibió HTTP $status."
    }

    return [pscustomobject]@{ Status = $status; Body = $content; Json = $json }
}

function CreateUser([string]$Name) {
    $mail = "$Name.$([guid]::NewGuid().ToString('N'))@example.test"
    $r = Request "registro-$Name" POST "/api/auth/registro" @{
        nombre = "Prueba"; apellidos = $Name; email = $mail
        telefono = "5551234567"; password = "Local-Test-123"
    }
    if ($r.Status -ne 201 -or -not $r.Json.token -or -not $r.Json.usuario.id) {
        throw "Falló la creación del usuario de pruebas."
    }
    $expectedFields = @("apellidos", "email", "id", "nombre", "rol", "telefono")
    $actualFields = @($r.Json.usuario.PSObject.Properties.Name | Sort-Object)
    if ((Compare-Object $expectedFields $actualFields).Count -ne 0) {
        throw "El usuario autenticado debe contener exactamente los seis campos acordados."
    }
    $script:TokensByUserId[[string]$r.Json.usuario.id] = $r.Json.token
    return $r.Json.usuario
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
    $r = Request "crear-direccion-$Street" POST "/api/direcciones?usuarioId=$User" @{
        calle = $Street; numeroExterior = "10"; numeroInterior = $null
        colonia = "Centro"; ciudad = "CDMX"; estado = "CDMX"
        codigoPostal = "01000"; referencias = $null; predeterminada = $Default
    }
    if ($r.Status -ne 201) { throw "Falló la creación de la dirección $Street." }
    return $r.Json
}

function Checkout([int]$User, [int]$Address, [string]$Payment = "Tarjeta") {
    $script:CheckoutNumber++
    return Request "checkout-$Payment-$script:CheckoutNumber" POST "/api/pedidos" @{
        usuarioId = $User; direccionId = $Address; metodoPago = $Payment
    }
}

if ([string]::IsNullOrWhiteSpace($AdminEmail) -or [string]::IsNullOrWhiteSpace($AdminPassword)) {
    throw "Configura ADMIN_SEED_EMAIL y ADMIN_SEED_PASSWORD para ejecutar las pruebas protegidas."
}
$adminLogin = Request "login-admin" POST "/api/auth/login" @{
    email = $AdminEmail; password = $AdminPassword
}
if (-not $adminLogin.Json.token -or $adminLogin.Json.usuario.rol -ne "Administrador") {
    throw "El inicio de sesión del administrador no devolvió un token y rol válidos."
}
$script:AdminToken = $adminLogin.Json.token

$tag = [guid]::NewGuid().ToString("N").Substring(0, 8)
$user = CreateUser "fase3-$tag"
$other = CreateUser "otro-$tag"
$uid = [int]$user.id
$otherUid = [int]$other.id

$login = Request "login-valido" POST "/api/auth/login" @{
    email = $user.email; password = "Local-Test-123"
}
if (-not $login.Json.token -or $login.Json.usuario.id -ne $uid) {
    throw "El login válido debe devolver el usuario y el token."
}
Request "login-invalido" POST "/api/auth/login" @{
    email = $user.email; password = "Incorrecta-123"
} | Out-Null
Request "perfil-sin-token" GET "/api/auth/perfil" -SinToken | Out-Null
Request "cliente-admin-resumen" GET "/api/admin/resumen" -TokenOverride $script:TokensByUserId[[string]$uid] | Out-Null
Request "cliente-admin-categoria" POST "/api/categorias" @{
    nombre = "NoAutorizada-$tag"; descripcion = "No debe crearse"; activa = $true
} -TokenOverride $script:TokensByUserId[[string]$uid] | Out-Null
Request "anonimo-inactivos-categorias" GET "/api/categorias?incluirInactivas=true" -SinToken | Out-Null
Request "cliente-inactivos-categorias" GET "/api/categorias?incluirInactivas=true" -TokenOverride $script:TokensByUserId[[string]$uid] | Out-Null
Request "anonimo-inactivos-productos" GET "/api/productos?incluirInactivos=true" -SinToken | Out-Null
Request "cliente-inactivos-productos" GET "/api/productos?incluirInactivos=true" -TokenOverride $script:TokensByUserId[[string]$uid] | Out-Null
$profile = Request "perfil-campos" GET "/api/auth/perfil?usuarioId=$uid"
$expectedProfileFields = @("apellidos", "email", "id", "nombre", "rol", "telefono")
$actualProfileFields = @($profile.Json.PSObject.Properties.Name | Sort-Object)
if ((Compare-Object $expectedProfileFields $actualProfileFields).Count -ne 0) {
    throw "El perfil debe contener exactamente id, nombre, apellidos, email, telefono y rol."
}
$claimsProfile = Request "perfil-claims-no-query" GET "/api/auth/perfil?usuarioId=$otherUid" `
    -TokenOverride $script:TokensByUserId[[string]$uid]
if ($claimsProfile.Json.id -ne $uid) {
    throw "El perfil debe identificar al usuario desde el token e ignorar usuarioId externo."
}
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
$blankImageDetail = Request "imagen-vacia-guardada-null" GET "/api/productos/$($blankImage.id)?incluirInactivos=true"
if ($null -ne $blankImageDetail.Json.imagenUrl) {
    throw "Una imagen vacía debe persistirse como null."
}
if ($blankImageDetail.Body -notmatch '"fechaAlta":"[^"]+Z"') {
    throw "La fecha de alta del producto debe terminar en Z."
}
$spaceImage = CreateProduct "ImagenEspacios-$tag" $cid 10 5 "   "
$spaceImageDetail = Request "imagen-espacios-guardada-null" GET "/api/productos/$($spaceImage.id)?incluirInactivos=true"
if ($null -ne $spaceImageDetail.Json.imagenUrl) {
    throw "Una imagen compuesta por espacios debe persistirse como null."
}
Request "imagen-url-abc" POST "/api/productos" @{
    nombre = "ImagenInvalida-$tag"; descripcion = "URL inválida"; precio = 10
    stock = 1; imagenUrl = "abc"; categoriaId = $cid; activo = $true
} | Out-Null

$address = CreateAddress $uid "Calle-$tag" $true
$addressToPromote = CreateAddress $uid "EditarDefault-$tag"
$promotedAddress = Request "direccion-put-predeterminada" PUT "/api/direcciones/$($addressToPromote.id)?usuarioId=$uid" @{
    calle = $addressToPromote.calle; numeroExterior = $addressToPromote.numeroExterior
    numeroInterior = $addressToPromote.numeroInterior; colonia = $addressToPromote.colonia
    ciudad = $addressToPromote.ciudad; estado = $addressToPromote.estado
    codigoPostal = $addressToPromote.codigoPostal; referencias = $addressToPromote.referencias
    predeterminada = $true
}
$defaultsAfterPut = Request "direcciones-despues-put" GET "/api/direcciones?usuarioId=$uid"
$markedDefaultsAfterPut = @($defaultsAfterPut.Json | Where-Object { $_.predeterminada })
if (-not $promotedAddress.Json.predeterminada -or
    $markedDefaultsAfterPut.Count -ne 1 -or
    $markedDefaultsAfterPut[0].id -ne $addressToPromote.id) {
    throw "El PUT debe dejar exactamente una dirección predeterminada: la dirección editada."
}
$otherAddress = CreateAddress $otherUid "Ajena-$tag" $true
Request "direccion-propia" GET "/api/direcciones/$($address.id)?usuarioId=$uid" | Out-Null
Request "direccion-ajena-get" GET "/api/direcciones/$($address.id)?usuarioId=$otherUid" | Out-Null
Request "direccion-ajena-put" PUT "/api/direcciones/$($address.id)?usuarioId=$otherUid" @{
    calle = "No autorizada"; numeroExterior = "10"; colonia = "Centro"
    ciudad = "CDMX"; estado = "CDMX"; codigoPostal = "01000"; predeterminada = $true
} | Out-Null
Request "direccion-ajena-delete" DELETE "/api/direcciones/$($address.id)?usuarioId=$otherUid" | Out-Null
$default2 = CreateAddress $uid "Default2-$tag" $true
$defaultList = Request "direcciones-default" GET "/api/direcciones?usuarioId=$uid"
$markedDefaults = @($defaultList.Json | Where-Object { $_.predeterminada })
if ($markedDefaults.Count -ne 1 -or $markedDefaults[0].id -ne $default2.id) {
    throw "El usuario debe conservar exactamente una dirección predeterminada."
}
$deleteDefault = CreateAddress $uid "EliminarDefault-$tag" $true
Request "direccion-eliminar-default" DELETE "/api/direcciones/$($deleteDefault.id)?usuarioId=$uid" | Out-Null
$afterDefaultDelete = Request "direcciones-sin-predeterminada" GET "/api/direcciones?usuarioId=$uid"
if (@($afterDefaultDelete.Json | Where-Object { $_.predeterminada }).Count -ne 0) {
    throw "Al eliminar la dirección predeterminada no debe asignarse otra automáticamente."
}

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
if ($mergedCart.Json.items.Count -ne 1 -or $mergedCart.Json.items[0].cantidad -ne 3) {
    throw "Agregar dos veces el mismo producto debe sumar cantidad en un único renglón."
}
Request "carrito-quitar-renglon" DELETE "/api/carrito/items/$($mergedCart.Json.items[0].id)?usuarioId=$uid" | Out-Null
$emptyCart = Request "carrito-vacio-cero" GET "/api/carrito?usuarioId=$uid"
if ($emptyCart.Json.items.Count -ne 0 -or $emptyCart.Json.subtotal -ne 0 -or
    $emptyCart.Json.costoEnvio -ne 0 -or $emptyCart.Json.total -ne 0 -or
    $emptyCart.Body -notmatch '"items":\[\]' -or $emptyCart.Body -match '"detalles"') {
    throw "Un carrito vacío debe devolver items [] e importes en cero."
}

$p998 = CreateProduct "Precio998-$tag" $cid 998 3
$p999 = CreateProduct "Precio999-$tag" $cid 999 3
AddItem $uid $p998.id 1 | Out-Null
$order998 = Checkout $uid $default2.id
if ($order998.Json.subtotal -ne 998 -or $order998.Json.costoEnvio -ne 99 -or
    $order998.Json.total -ne 1097 -or $order998.Json.detalles[0].precioUnitario -ne 998) {
    throw "El checkout de 998 debe mantener subtotal 998, envío 99, total 1097 y precio unitario de BD."
}
$orderDetails = Request "pedido-fecha-utc" GET "/api/pedidos/$($order998.Json.id)?usuarioId=$uid"
if ($orderDetails.Body -notmatch '"fecha":"[^"]+Z"') {
    throw "La fecha del pedido debe terminar en Z."
}
$blockedAddressDelete = Request "direccion-asociada-pedido" DELETE "/api/direcciones/$($default2.id)?usuarioId=$uid"
if ($blockedAddressDelete.Body -cne '{"mensaje":"La direcci\u00F3n est\u00E1 asociada a pedidos y no puede eliminarse"}') {
    throw "El rechazo de borrado de una dirección usada por un pedido debe ser explícito."
}
AddItem $uid $p999.id 1 | Out-Null
$order999 = Checkout $uid $default2.id "Transferencia"
if ($order999.Json.subtotal -ne 999 -or $order999.Json.costoEnvio -ne 0 -or
    $order999.Json.total -ne 999 -or $order999.Json.detalles[0].precioUnitario -ne 999) {
    throw "El checkout de 999 debe mantener subtotal 999, envío 0, total 999 y precio unitario de BD."
}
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
$atomicCheckout = Checkout $uid $default2.id
$afterA = Request "atomico-despues-A" GET "/api/productos/$($atomicA.id)?incluirInactivos=true"
$afterB = Request "atomico-despues-B" GET "/api/productos/$($atomicB.id)?incluirInactivos=true"
$afterCart = Request "atomico-despues-carrito" GET "/api/carrito?usuarioId=$uid"
$afterOrders = Request "atomico-despues-pedidos" GET "/api/admin/pedidos"
[Console]::WriteLine("[atomicidad] A $($beforeA.Json.stock)->$($afterA.Json.stock); B $($beforeB.Json.stock)->$($afterB.Json.stock); carritoIgual=$($beforeCart.Body -ceq $afterCart.Body); pedidos $($beforeOrders.Json.Count)->$($afterOrders.Json.Count)")
if ($atomicCheckout.Status -ne 400 -or
    $beforeA.Json.stock -ne $afterA.Json.stock -or
    $beforeB.Json.stock -ne $afterB.Json.stock -or
    $beforeCart.Body -cne $afterCart.Body -or
    $beforeOrders.Json.Count -ne $afterOrders.Json.Count) {
    throw "El checkout fallido debe dejar stocks, carrito y número de pedidos sin cambios."
}
foreach ($item in $afterCart.Json.items) {
    Request "atomic-limpiar-item-$($item.id)" DELETE "/api/carrito/items/$($item.id)?usuarioId=$uid" | Out-Null
}

$stockProduct = CreateProduct "StockCancel-$tag" $cid 50 4
AddItem $uid $stockProduct.id 2 | Out-Null
$stockBeforePurchase = Request "stock-antes-compra" GET "/api/productos/$($stockProduct.id)?incluirInactivos=true"
if ($stockBeforePurchase.Json.stock -ne 4) { throw "El stock inicial debe ser cuatro." }
$stockOrder = Checkout $uid $default2.id
$stockAfterPurchase = Request "stock-despues-compra" GET "/api/productos/$($stockProduct.id)?incluirInactivos=true"
if ($stockAfterPurchase.Json.stock -ne 2) { throw "El checkout debe descontar exactamente dos unidades." }
Request "stock-cancelar-una-vez" PUT "/api/pedidos/$($stockOrder.Json.id)/cancelar?usuarioId=$uid" | Out-Null
$stockAfterCancel = Request "stock-despues-cancelar" GET "/api/productos/$($stockProduct.id)?incluirInactivos=true"
if ($stockAfterCancel.Json.stock -ne 4) { throw "La cancelación debe reponer exactamente dos unidades." }
Request "stock-cancelar-segunda-vez" PUT "/api/pedidos/$($stockOrder.Json.id)/cancelar?usuarioId=$uid" | Out-Null
$stockFinal = Request "stock-final" GET "/api/productos/$($stockProduct.id)?incluirInactivos=true"
if ($stockFinal.Json.stock -ne 4) { throw "Una segunda cancelación no debe volver a modificar el stock." }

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
$inactiveDetail = Request "inactivo-get-incluir" GET "/api/productos/$($inactive.id)?incluirInactivos=true"
$inactiveCatalog = Request "inactivo-catalogo" GET "/api/productos?buscar=Inactivo-$tag"
if ($inactiveDetail.Json.activo -ne $false -or
    @($inactiveCatalog.Json | Where-Object { $_.id -eq $inactive.id }).Count -ne 0) {
    throw "El producto desactivado debe conservarse con activo=false y quedar fuera del catálogo."
}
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
if ($sum -ne $summary.Json.ventasTotales -or
    (Compare-Object $expectedLow $actualLow).Count -ne 0) {
    throw "El resumen de ventas o productos con stock bajo no coincide con el cálculo manual."
}
[Console]::WriteLine("[persistencia-marker] email=$($user.email); usuarioId=$uid")

