param(
    [string]$BaseUrl = "http://localhost:5085",
    [string]$AdminEmail = $env:TEST_ADMIN_EMAIL,
    [string]$AdminPassword = $env:TEST_ADMIN_PASSWORD,
    [int]$ProductoPruebaId = 0
)

$ErrorActionPreference = "Stop"
if ($PSVersionTable.PSVersion.Major -lt 7) { throw "Este script requiere PowerShell 7." }
if ([bool]$AdminEmail -ne [bool]$AdminPassword) { throw "Configura ambas variables TEST_ADMIN_EMAIL y TEST_ADMIN_PASSWORD, o ninguna." }

function Assert($Condition, [string]$Message) {
    if (-not $Condition) { throw $Message }
}

function Request([string]$Name, [string]$Method, [string]$Path, $Body, [string]$Token, [int]$Expected, $Headers = @{}) {
    $argsRequest = @{
        Uri = "$BaseUrl$Path"; Method = $Method; SkipHttpErrorCheck = $true
        Headers = @{} + $Headers
    }
    if ($Token) { $argsRequest.Headers.Authorization = "Bearer $Token" }
    if ($null -ne $Body) {
        $argsRequest.ContentType = "application/json"
        $argsRequest.Body = ConvertTo-Json -InputObject $Body -Depth 20 -Compress
    }
    $response = Invoke-WebRequest @argsRequest
    $content = [string]$response.Content
    # Solo se muestra el prefijo del token; las credenciales nunca se imprimen.
    $display = [regex]::Replace($content, '("token"\s*:\s*")([^"]+)(")', {
        param($match)
        $value = $match.Groups[2].Value
        $prefix = $value.Substring(0, [Math]::Min(10, $value.Length))
        return $match.Groups[1].Value + $prefix + "..." + $match.Groups[3].Value
    })
    Write-Host "[$Name] esperado HTTP $Expected; real HTTP $([int]$response.StatusCode)"
    Write-Host $display
    Assert ([int]$response.StatusCode -eq $Expected) "${Name}: HTTP inesperado."
    $json = if ($content) { ConvertFrom-Json -InputObject $content } else { $null }
    return [pscustomobject]@{ Status = [int]$response.StatusCode; Body = $content; Json = $json; Headers = $response.Headers }
}

function Mensaje($Response, [string]$Expected) {
    Assert ($Response.Json.mensaje -ceq $Expected -and @($Response.Json.PSObject.Properties).Count -eq 1) "Cuerpo de error inesperado."
}

function NewUser([string]$Name) {
    $email = "fase6-$Name-$([guid]::NewGuid().ToString('N'))@example.test"
    $password = "PruebaLocal-$([guid]::NewGuid().ToString('N'))"
    $data = @{ nombre = "Prueba"; apellidos = "FaseSeis"; email = $email; telefono = "5551234567"; password = $password; rol = "Administrador" }
    $reg = Request "registro-$Name" POST "/api/auth/registro" $data "" 201
    Assert ($reg.Json.token -and $reg.Json.usuario.rol -ceq "Cliente" -and
        -not $reg.Json.usuario.PSObject.Properties["passwordHash"]) "Registro o rol incorrecto."
    $login = Request "login-$Name" POST "/api/auth/login" @{ email = $email; password = $password } "" 200
    Assert ($login.Json.token -and $login.Json.usuario.id -eq $reg.Json.usuario.id -and
        -not $login.Json.usuario.PSObject.Properties["passwordHash"]) "Login incorrecto."
    return [pscustomobject]@{ Id = $reg.Json.usuario.id; Email = $email; Password = $password; Token = $login.Json.token; Data = $data }
}

$a = NewUser "A"
$b = NewUser "B"
Request "registro-duplicado" POST "/api/auth/registro" $a.Data "" 409 | Out-Null
$wrong = Request "password-incorrecta" POST "/api/auth/login" @{ email = $a.Email; password = "Incorrecta-123" } "" 401
$missing = Request "correo-inexistente" POST "/api/auth/login" @{ email = "ausente-$([guid]::NewGuid().ToString('N'))@example.test"; password = "Incorrecta-123" } "" 401
Assert ($wrong.Body -ceq $missing.Body) "Login invalido debe devolver el mismo mensaje."

foreach ($path in @("/api/carrito", "/api/pedidos", "/api/direcciones", "/api/auth/perfil", "/api/admin/resumen")) {
    $r = Request "anonimo-$path" GET $path $null "" 401
    Mensaje $r "Debes iniciar sesión"
}
foreach ($path in @("/api/admin/pedidos", "/api/admin/resumen")) {
    $r = Request "cliente-$path" GET $path $null $a.Token 403
    Mensaje $r "No tienes permiso para realizar esta acción"
}
$r = Request "cliente-crear-producto" POST "/api/productos" @{} $a.Token 403
Mensaje $r "No tienes permiso para realizar esta acción"
$parts = $a.Token.Split('.')
$parts[2] = $(if ($parts[2][0] -eq 'A') { 'B' } else { 'A' }) + $parts[2].Substring(1)
$r = Request "firma-alterada" GET "/api/auth/perfil" $null ($parts -join '.') 401
Mensaje $r "Debes iniciar sesión"
$payloadText = $a.Token.Split('.')[1].Replace('-', '+').Replace('_', '/')
$payloadText += '=' * ((4 - $payloadText.Length % 4) % 4)
$payload = [Text.Encoding]::UTF8.GetString([Convert]::FromBase64String($payloadText)) | ConvertFrom-Json
Assert ($payload.sub -and $payload.role -ceq "Cliente" -and $payload.exp -and -not $payload.PSObject.Properties["passwordHash"]) "Claims incorrectos."
Write-Host "[claims] sub, role y exp presentes; passwordHash ausente"

$addressData = @{ calle = "Calle Prueba"; numeroExterior = "10"; colonia = "Centro"; ciudad = "CDMX"; estado = "CDMX"; codigoPostal = "01000"; predeterminada = $true; usuarioId = $b.Id }
$address = Request "direccion-A" POST "/api/direcciones?usuarioId=$($b.Id)" $addressData $a.Token 201
foreach ($method in @("GET", "PUT", "DELETE")) {
    $body = if ($method -eq "PUT") { $addressData } else { $null }
    Request "direccion-ajena-$method" $method "/api/direcciones/$($address.Json.id)?usuarioId=$($a.Id)" $body $b.Token 404 | Out-Null
}
$own = Request "direcciones-B-query-ajena" GET "/api/direcciones?usuarioId=$($a.Id)" $null $b.Token 200
Assert (@($own.Json).Count -eq 0) "El usuarioId de query no debe cambiar la identidad."
$profile = Request "perfil-query-ajena" GET "/api/auth/perfil?usuarioId=$($b.Id)" $null $a.Token 200
Assert ($profile.Json.id -eq $a.Id) "El perfil debe provenir del token."
$cartB = Request "carrito-B-query-ajena" GET "/api/carrito?usuarioId=$($a.Id)" $null $b.Token 200
Assert (@($cartB.Json.items).Count -eq 0) "El carrito debe pertenecer al token."

foreach ($identity in @(@{ name = "anonimo"; token = "" }, @{ name = "cliente"; token = $a.Token })) {
    $categoriasPublicas = Request "catalogo-categorias-$($identity.name)" GET "/api/categorias?incluirInactivas=true" $null $identity.token 200
    $productosPublicos = Request "catalogo-productos-$($identity.name)" GET "/api/productos?incluirInactivos=true" $null $identity.token 200
    Assert (@($categoriasPublicas.Json | Where-Object { -not $_.activa }).Count -eq 0) "El catalogo publico contiene categorias inactivas."
    Assert (@($productosPublicos.Json | Where-Object { -not $_.activo }).Count -eq 0) "El catalogo publico contiene productos inactivos."
    foreach ($producto in $productosPublicos.Json) {
        Assert (@($categoriasPublicas.Json | Where-Object id -eq $producto.categoriaId).Count -eq 1) "El catalogo contiene productos de una categoria inactiva."
    }
}

foreach ($origin in @("http://localhost:5173", "http://evil.example")) {
    $preflight = Request "cors-$origin" OPTIONS "/api/productos" $null "" 204 @{
        Origin = $origin; "Access-Control-Request-Method" = "GET"
    }
    $allowed = [string]($preflight.Headers["Access-Control-Allow-Origin"] -join '')
    Write-Host "[cors] origen=$origin; Access-Control-Allow-Origin=$allowed"
    if ($origin -eq "http://localhost:5173") { Assert ($allowed -ceq $origin) "CORS permitido incorrecto." }
    else { Assert (-not $allowed) "CORS acepto un origen ajeno." }
}
$notFound = Request "ruta-inexistente" GET "/api/ruta-inexistente" $null "" 404
Mensaje $notFound "La ruta solicitada no existe"

$swagger = Request "swagger" GET "/swagger/v1/swagger.json" $null "" 200
Assert ($swagger.Json.components.securitySchemes.Bearer.scheme -ceq "bearer") "Falta el esquema bearer."
$expectedOperations = @{
    "/api/auth/registro" = @("post"); "/api/auth/login" = @("post"); "/api/auth/perfil" = @("get", "put")
    "/api/categorias" = @("get", "post"); "/api/categorias/{id}" = @("get", "put", "delete")
    "/api/productos" = @("get", "post"); "/api/productos/{id}" = @("get", "put", "delete")
    "/api/direcciones" = @("get", "post"); "/api/direcciones/{id}" = @("get", "put", "delete")
    "/api/carrito" = @("get"); "/api/carrito/items" = @("post"); "/api/carrito/items/{detalleId}" = @("put", "delete")
    "/api/pedidos" = @("get", "post"); "/api/pedidos/{id}" = @("get"); "/api/pedidos/{id}/cancelar" = @("put")
    "/api/admin/pedidos" = @("get"); "/api/admin/pedidos/{id}/estado" = @("put"); "/api/admin/resumen" = @("get")
}
foreach ($path in $expectedOperations.Keys) {
    Assert ($swagger.Json.paths.PSObject.Properties[$path]) "Swagger no incluye $path."
    foreach ($method in $expectedOperations[$path]) {
        Assert ($swagger.Json.paths.$path.PSObject.Properties[$method]) "Swagger no incluye $method $path."
    }
}
foreach ($path in @("/api/productos", "/api/productos/{id}", "/api/categorias", "/api/categorias/{id}")) {
    $parameters = $swagger.Json.paths.$path.get.parameters
    Assert (@($parameters | Where-Object { $_.name -in @("incluirInactivos", "incluirInactivas") -and $_.description -match "administradores" }).Count -eq 1) "Falta descripcion de administradores en $path."
}
Write-Host "[swagger] esquema bearer, 18 rutas, 30 operaciones y descripciones comprobados"

if (-not $AdminEmail) {
    if ($ProductoPruebaId -gt 0) {
        $cart = Request "agregar-A-sin-admin" POST "/api/carrito/items" @{ productoId = $ProductoPruebaId; cantidad = 1; usuarioId = $b.Id } $a.Token 201
        $itemId = $cart.Json.items[0].id
        foreach ($method in @("PUT", "DELETE")) {
            $body = if ($method -eq "PUT") { @{ cantidad = 1; usuarioId = $a.Id } } else { $null }
            Request "renglon-ajeno-$method" $method "/api/carrito/items/$itemId" $body $b.Token 404 | Out-Null
        }
        $order = Request "checkout-A-sin-admin" POST "/api/pedidos" @{ direccionId = $address.Json.id; metodoPago = "Tarjeta"; usuarioId = $b.Id } $a.Token 201
        Request "ver-pedido-A" GET "/api/pedidos/$($order.Json.id)" $null $a.Token 200 | Out-Null
        Request "pedido-ajeno" GET "/api/pedidos/$($order.Json.id)?usuarioId=$($a.Id)" $null $b.Token 404 | Out-Null
        Request "cancelacion-ajena" PUT "/api/pedidos/$($order.Json.id)/cancelar" $null $b.Token 404 | Out-Null
        Request "cancelar-A" PUT "/api/pedidos/$($order.Json.id)/cancelar" $null $a.Token 200 | Out-Null
    } else {
        Write-Host "OMITIDO: flujo de compra y accesos ajenos por detalle/pedido (requieren -ProductoPruebaId o administrador)."
    }
    Write-Host "OMITIDO: pruebas que requieren administrador (catalogo inactivo, descripciones y categoria inactiva)."
    exit 0
}

$admin = Request "login-admin" POST "/api/auth/login" @{ email = $AdminEmail; password = $AdminPassword } "" 200
Assert ($admin.Json.usuario.rol -ceq "Administrador" -and $admin.Json.token) "Admin invalido."
$adminToken = $admin.Json.token
$r = Request "admin-carrito" GET "/api/carrito" $null $adminToken 403
Mensaje $r "No tienes permiso para realizar esta acción"
Request "admin-resumen" GET "/api/admin/resumen" $null $adminToken 200 | Out-Null

$tag = [guid]::NewGuid().ToString('N').Substring(0, 8)
$categories = @()
foreach ($kind in @("null", "vacia", "ausente")) {
    $categoryData = @{ nombre = "Fase6-$kind-$tag"; activa = $true }
    if ($kind -eq "null") { $categoryData.descripcion = $null }
    if ($kind -eq "vacia") { $categoryData.descripcion = "" }
    $category = Request "categoria-post-$kind" POST "/api/categorias" $categoryData $adminToken 201
    Assert ($category.Json.descripcion -ceq "") "Descripcion de categoria no normalizada."
    $updated = Request "categoria-put-$kind" PUT "/api/categorias/$($category.Json.id)" $categoryData $adminToken 200
    Assert ($updated.Json.descripcion -ceq "") "Descripcion de categoria no normalizada en PUT."
    $categories += $category.Json
    $productData = @{ nombre = "Producto-$kind-$tag"; precio = 10; stock = 5; categoriaId = $category.Json.id; activo = $true }
    if ($kind -eq "null") { $productData.descripcion = $null }
    if ($kind -eq "vacia") { $productData.descripcion = "" }
    $product = Request "producto-post-$kind" POST "/api/productos" $productData $adminToken 201
    Assert ($product.Json.descripcion -ceq "") "Descripcion de producto no normalizada."
    $updatedProduct = Request "producto-put-$kind" PUT "/api/productos/$($product.Json.id)" $productData $adminToken 200
    Assert ($updatedProduct.Json.descripcion -ceq "") "Descripcion de producto no normalizada en PUT."
    if ($kind -eq "null") { $activeProduct = $product.Json; $activeData = $productData }
    if ($kind -eq "vacia") { $inactiveProduct = $product.Json; $inactiveData = $productData }
    if ($kind -eq "ausente") { $categoryProduct = $product.Json }
}
$inactiveData.activo = $false
Request "desactivar-producto" PUT "/api/productos/$($inactiveProduct.id)" $inactiveData $adminToken 200 | Out-Null
$categoryId = $categories[2].id
Request "desactivar-categoria" DELETE "/api/categorias/$categoryId" $null $adminToken 204 | Out-Null
$stillActive = Request "producto-conserva-activo" GET "/api/productos/$($categoryProduct.id)?incluirInactivos=true" $null $adminToken 200
Assert ($stillActive.Json.activo) "Desactivar una categoria no debe modificar sus productos."
$reactivateProduct = @{ nombre = $categoryProduct.nombre; precio = $categoryProduct.precio; stock = $categoryProduct.stock; categoriaId = $categoryId; activo = $true }
Request "activar-producto-categoria-inactiva" PUT "/api/productos/$($categoryProduct.id)" $reactivateProduct $adminToken 400 | Out-Null

foreach ($identity in @(@{ name = "anonimo"; token = "" }, @{ name = "cliente"; token = $a.Token }, @{ name = "admin"; token = $adminToken })) {
    $p = Request "productos-inactivos-$($identity.name)" GET "/api/productos?incluirInactivos=true" $null $identity.token 200
    $c = Request "categorias-inactivas-$($identity.name)" GET "/api/categorias?incluirInactivas=true" $null $identity.token 200
    $all = $identity.name -eq "admin"
    Assert ((@($p.Json | Where-Object id -eq $inactiveProduct.id).Count -eq 1) -eq $all) "Filtro producto inactivo incorrecto."
    Assert ((@($p.Json | Where-Object id -eq $categoryProduct.id).Count -eq 1) -eq $all) "Filtro categoria inactiva incorrecto."
    Assert ((@($c.Json | Where-Object id -eq $categoryId).Count -eq 1) -eq $all) "Filtro categoria incorrecto."
    $status = if ($all) { 200 } else { 404 }
    Request "producto-categoria-inactiva-$($identity.name)" GET "/api/productos/$($categoryProduct.id)?incluirInactivos=true" $null $identity.token $status | Out-Null
    Request "categoria-inactiva-$($identity.name)" GET "/api/categorias/$($categoryId)?incluirInactivas=true" $null $identity.token $status | Out-Null
}
$reactivateData = @{ nombre = $categories[2].nombre; descripcion = ""; activa = $true }
Request "reactivar-categoria" PUT "/api/categorias/$categoryId" $reactivateData $adminToken 200 | Out-Null
$item = Request "agregar-categoria" POST "/api/carrito/items" @{ productoId = $categoryProduct.id; cantidad = 1; usuarioId = $b.Id } $a.Token 201
$itemId = $item.Json.items[0].id
foreach ($method in @("PUT", "DELETE")) {
    $body = if ($method -eq "PUT") { @{ cantidad = 1; usuarioId = $a.Id } } else { $null }
    Request "renglon-ajeno-$method" $method "/api/carrito/items/$itemId" $body $b.Token 404 | Out-Null
}
Request "desactivar-categoria-otra-vez" DELETE "/api/categorias/$categoryId" $null $adminToken 204 | Out-Null
$r = Request "carrito-categoria-inactiva-agregar" POST "/api/carrito/items" @{ productoId = $categoryProduct.id; cantidad = 1 } $a.Token 400
Assert ($r.Json.mensaje -match "categoría.*inactiva") "Falta mensaje de categoria inactiva."
$r = Request "carrito-categoria-inactiva-actualizar" PUT "/api/carrito/items/$itemId" @{ cantidad = 1 } $a.Token 400
Assert ($r.Json.mensaje -match "categoría.*inactiva") "Falta mensaje de categoria inactiva."
$r = Request "checkout-categoria-inactiva" POST "/api/pedidos" @{ direccionId = $address.Json.id; metodoPago = "Tarjeta" } $a.Token 400
Assert ($r.Json.mensaje -match "categoría.*inactiva") "Falta mensaje de categoria inactiva."
Request "quitar-item" DELETE "/api/carrito/items/$itemId" $null $a.Token 204 | Out-Null

Request "carrito-A" POST "/api/carrito/items" @{ productoId = $activeProduct.id; cantidad = 1 } $a.Token 201 | Out-Null
$order = Request "checkout-A" POST "/api/pedidos" @{ direccionId = $address.Json.id; metodoPago = "Tarjeta"; usuarioId = $b.Id } $a.Token 201
Request "ver-pedido-A" GET "/api/pedidos/$($order.Json.id)" $null $a.Token 200 | Out-Null
Request "pedido-ajeno" GET "/api/pedidos/$($order.Json.id)?usuarioId=$($a.Id)" $null $b.Token 404 | Out-Null
Request "cancelacion-ajena" PUT "/api/pedidos/$($order.Json.id)/cancelar" $null $b.Token 404 | Out-Null
Request "cancelar-A" PUT "/api/pedidos/$($order.Json.id)/cancelar" $null $a.Token 200 | Out-Null
Write-Host "FASE 6: verificaciones completadas."
