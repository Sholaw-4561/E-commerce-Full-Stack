param(
    [string]$BaseUrl = "http://localhost:5085",
    [string]$AdminEmail = $env:ADMIN_SEED_EMAIL,
    [string]$AdminPassword = $env:ADMIN_SEED_PASSWORD,
    [Parameter(Mandatory = $true)][string]$SqlServer,
    [Parameter(Mandatory = $true)][string]$Database,
    [switch]$ConfirmarBaseDePruebas
)

$ErrorActionPreference = "Stop"
if (-not $ConfirmarBaseDePruebas) {
    throw "Usa exclusivamente una base aislada de pruebas y confirma con -ConfirmarBaseDePruebas."
}
if ([string]::IsNullOrWhiteSpace($AdminEmail) -or [string]::IsNullOrWhiteSpace($AdminPassword)) {
    throw "Configura ADMIN_SEED_EMAIL y ADMIN_SEED_PASSWORD."
}
if (-not (Get-Command sqlcmd -ErrorAction SilentlyContinue)) {
    throw "Se requiere sqlcmd para verificar el CHECK."
}

$worker = {
    param($url, $method, $body, $token, $ready, $release, $startAt)
    if ($null -ne $ready) {
        [void]$ready.Signal()
        if (-not $release.Wait([TimeSpan]::FromSeconds(30))) { throw "Tiempo de espera de la barrera agotado." }
    } else {
        while ([DateTime]::UtcNow -lt $startAt) { Start-Sleep -Milliseconds 10 }
    }
    $arguments = @{
        Uri = $url; Method = $method; UseBasicParsing = $true
        Headers = @{ Authorization = "Bearer $token" }
    }
    if ($null -ne $body) {
        $arguments.ContentType = "application/json"
        $arguments.Body = ConvertTo-Json -InputObject $body -Depth 20 -Compress
    }
    if ($PSVersionTable.PSVersion.Major -ge 7) { $arguments.SkipHttpErrorCheck = $true }
    $start = [DateTime]::UtcNow
    try {
        $response = Invoke-WebRequest @arguments
        $status = [int]$response.StatusCode
        $content = [string]$response.Content
    } catch {
        if ($null -eq $_.Exception.Response) { throw }
        $status = [int]$_.Exception.Response.StatusCode
        $reader = [System.IO.StreamReader]::new($_.Exception.Response.GetResponseStream())
        try { $content = $reader.ReadToEnd() } finally { $reader.Dispose() }
    }
    [pscustomobject]@{ Status = $status; Body = $content; StartedUtc = $start; EndedUtc = [DateTime]::UtcNow }
}

function Request([string]$Name, [string]$Method, [string]$Path, $Body, [string]$Token, [int]$Expected, [bool]$Secret = $false) {
    $result = & $worker "$BaseUrl$Path" $Method $Body $Token $null $null ([DateTime]::MinValue)
    Write-Host "[$Name] esperado HTTP $Expected; real HTTP $($result.Status)"
    if ($Secret) {
        Write-Host "[Respuesta de autenticacion omitida: contiene token y datos de acceso]"
    } else {
        Write-Host $result.Body
    }
    if ($result.Status -ne $Expected) { throw "${Name}: HTTP inesperado." }
    $json = if ($result.Body) { ConvertFrom-Json -InputObject $result.Body } else { $null }
    return [pscustomobject]@{ Status = $result.Status; Body = $result.Body; Json = $json }
}

function Assert($Condition, [string]$Message) {
    if (-not $Condition) { throw $Message }
}

function ParallelRequests([string]$Name, $Requests, [int[]]$Expected) {
    $jobs = @()
    $ready = $null
    $release = $null
    if ($PSVersionTable.PSVersion.Major -ge 7 -and (Get-Command Start-ThreadJob -ErrorAction SilentlyContinue)) {
        $ready = [System.Threading.CountdownEvent]::new($Requests.Count)
        $release = [System.Threading.ManualResetEventSlim]::new($false)
        $command = "Start-ThreadJob"
        $startAt = [DateTime]::MinValue
    } else {
        Write-Host "[paralelismo] PowerShell < 7 o ThreadJob no disponible: se usan procesos Start-Job."
        $command = "Start-Job"
        $startAt = [DateTime]::UtcNow.AddSeconds(8)
    }
    try {
        foreach ($request in $Requests) {
            $jobs += & $command -ScriptBlock $worker -ArgumentList @(
                "$BaseUrl$($request.Path)", $request.Method, $request.Body, $request.Token,
                $ready, $release, $startAt)
        }
        if ($null -ne $ready) {
            if (-not $ready.Wait([TimeSpan]::FromSeconds(30))) { throw "Los trabajos no alcanzaron la barrera." }
            $release.Set()
        }
        $results = @()
        foreach ($job in $jobs) {
            $null = Wait-Job -Job $job -Timeout 90
            if ($job.State -ne "Completed") { throw "Trabajo paralelo no completado: $($job.State)." }
            $results += Receive-Job -Job $job -ErrorAction Stop
        }
        $delta = [Math]::Abs(($results[0].StartedUtc - $results[1].StartedUtc).TotalMilliseconds)
        $overlap = $results[0].StartedUtc -lt $results[1].EndedUtc -and $results[1].StartedUtc -lt $results[0].EndedUtc
        Write-Host "[$Name] inicio separado por $delta ms; intervalos HTTP solapados=$overlap; esperado $($Expected -join ','); real $(($results.Status | Sort-Object) -join ',')"
        for ($i = 0; $i -lt $results.Count; $i++) {
            Write-Host "[$Name respuesta $($i + 1)] HTTP $($results[$i].Status)"
            Write-Host $results[$i].Body
        }
        Assert ($delta -lt 1000 -and $overlap) "${Name}: solicitudes sin solapamiento suficiente; resultado no confiable."
        Assert (($results.Status | Sort-Object) -join ',' -eq ($Expected | Sort-Object) -join ',') "${Name}: codigos inesperados."
        return $results
    } finally {
        foreach ($job in $jobs) {
            if ($job.State -eq "Running") { Stop-Job -Job $job }
            Remove-Job -Job $job -Force
        }
        if ($null -ne $ready) { $ready.Dispose(); $release.Dispose() }
    }
}

function NewUser([string]$Suffix) {
    $email = "fase7-$Suffix-$([guid]::NewGuid().ToString('N'))@example.test"
    $password = "Local-$([guid]::NewGuid().ToString('N'))"
    $registered = Request "registro-$Suffix" POST "/api/auth/registro" @{
        nombre = "Prueba"; apellidos = "Fase7"; email = $email; telefono = "5551234567"; password = $password
    } "" 201 $true
    $login = Request "login-$Suffix" POST "/api/auth/login" @{ email = $email; password = $password } "" 200 $true
    Assert ($login.Json.usuario.id -eq $registered.Json.usuario.id -and $login.Json.token) "Login de prueba invalido."
    $address = Request "direccion-$Suffix" POST "/api/direcciones" @{
        calle = "Prueba"; numeroExterior = "10"; colonia = "Centro"; ciudad = "CDMX"
        estado = "CDMX"; codigoPostal = "01000"; predeterminada = $true
    } $login.Json.token 201
    return [pscustomobject]@{ Token = $login.Json.token; AddressId = $address.Json.id; Id = $registered.Json.usuario.id }
}

function NewProduct([string]$Name, [decimal]$Price, [int]$Stock, [string]$Image = $null) {
    return (Request "producto-$Name" POST "/api/productos" @{
        nombre = "$Name-$tag"; descripcion = "Producto de pruebas"; precio = $Price
        stock = $Stock; imagenUrl = $Image; categoriaId = $categoryId; activo = $true
    } $adminToken 201).Json
}

function SetStock($Product, [int]$Stock) {
    Request "stock-ajuste-$($Product.id)" PUT "/api/productos/$($Product.id)" @{
        nombre = $Product.nombre; descripcion = $Product.descripcion; precio = $Product.precio
        stock = $Stock; imagenUrl = $Product.imagenUrl; categoriaId = $Product.categoriaId; activo = $Product.activo
    } $adminToken 200 | Out-Null
}

function Stock($Product, [string]$Name) {
    return (Request $Name GET "/api/productos/$($Product.id)" $null "" 200).Json.stock
}

function AddItem($User, $Product, [int]$Quantity) {
    Request "agregar-$($Product.id)-usuario-$($User.Id)" POST "/api/carrito/items" @{
        productoId = $Product.id; cantidad = $Quantity
    } $User.Token 201 | Out-Null
}

function Checkout($User, [string]$Name, [int]$Expected = 201) {
    return Request $Name POST "/api/pedidos" @{ direccionId = $User.AddressId; metodoPago = "Tarjeta" } $User.Token $Expected
}

function OrderCount($User, [string]$Name) {
    return @((Request $Name GET "/api/pedidos" $null $User.Token 200).Json).Count
}

$backend = Split-Path -Parent $PSScriptRoot
$previousConnection = $env:ConnectionStrings__DefaultConnection
try {
    $env:ConnectionStrings__DefaultConnection = "Server=$SqlServer;Database=$Database;Integrated Security=True;TrustServerCertificate=True"
    Push-Location $backend
    try {
        Write-Host "[migraciones] dotnet ef migrations list"
        $migrations = & dotnet ef migrations list --no-build 2>&1
        $migrations | ForEach-Object { Write-Host $_ }
        if ($LASTEXITCODE -ne 0) { throw "No se pudieron consultar las migraciones." }
        Assert (@($migrations | Where-Object { "$_" -match '^\d+_ConcurrenciaStock$' }).Count -eq 1) "ConcurrenciaStock no aparece aplicada."
    } finally { Pop-Location }

    Write-Host "[CHECK y datos existentes] consulta de catalogo"
    $check = & sqlcmd -S $SqlServer -d $Database -E -C -b -h -1 -W -Q "SET NOCOUNT ON; SELECT COUNT(*) FROM sys.check_constraints WHERE parent_object_id = OBJECT_ID(N'dbo.Productos') AND name = N'CK_Productos_Stock_NoNegativo' AND is_disabled = 0 AND is_not_trusted = 0; SELECT COUNT(*) FROM dbo.Productos WHERE Stock < 0;"
    $check | ForEach-Object { Write-Host $_ }
    if ($LASTEXITCODE -ne 0) { throw "No se pudo consultar el CHECK." }
    $numbers = @($check | Where-Object { "$_" -match '^\d+$' })
    Assert ($numbers.Count -eq 2 -and $numbers[0] -eq '1' -and $numbers[1] -eq '0') "CHECK ausente/no confiable o existen productos con stock negativo."

    $admin = Request "login-admin" POST "/api/auth/login" @{ email = $AdminEmail; password = $AdminPassword } "" 200 $true
    $adminToken = $admin.Json.token
    Assert ($adminToken -and $admin.Json.usuario.rol -eq "Administrador") "Login de administrador invalido."
    $tag = [guid]::NewGuid().ToString('N').Substring(0, 8)
    $category = Request "categoria" POST "/api/categorias" @{
        nombre = "Fase7-$tag"; descripcion = "Categoria de pruebas"; activa = $true
    } $adminToken 201
    $categoryId = [int]$category.Json.id
    $u1 = NewUser "uno"
    $u2 = NewUser "dos"

    foreach ($price in @(998, 999)) {
        $image = if ($price -eq 998) { "https://example.test/imagen.jpg" } else { $null }
        $product = NewProduct "envio-$price" $price 1 $image
        AddItem $u1 $product 1
        $order = Checkout $u1 "checkout-$price"
        $shipping = if ($price -eq 998) { 99 } else { 0 }
        Assert ($order.Json.subtotal -eq $price -and $order.Json.costoEnvio -eq $shipping -and
            $order.Json.total -eq ($price + $shipping) -and $order.Json.detalles[0].precioUnitario -eq $price) "Regresion de envio."
        Assert ($order.Json.detalles[0].PSObject.Properties["imagenUrl"] -and
            $order.Json.detalles[0].imagenUrl -ceq $image) "La imagen del detalle no coincide con el producto."
        $detail = Request "detalle-imagen-$price" GET "/api/pedidos/$($order.Json.id)" $null $u1.Token 200
        Assert ($detail.Json.detalles[0].PSObject.Properties["imagenUrl"] -and
            $detail.Json.detalles[0].imagenUrl -ceq $image) "La imagen del pedido consultado no coincide."
        if ($price -eq 998) {
            Request "desactivar-producto-imagen" DELETE "/api/productos/$($product.id)" $null $adminToken 204 | Out-Null
            $inactiveDetail = Request "detalle-imagen-inactivo" GET "/api/pedidos/$($order.Json.id)" $null $u1.Token 200
            Assert ($inactiveDetail.Json.detalles[0].imagenUrl -ceq $image) "La imagen debe conservarse al desactivar el producto."
            $path = "/api/admin/pedidos/$($order.Json.id)/estado"
            Request "pendiente-enviado" PUT $path @{ estado = "Enviado" } $adminToken 409 | Out-Null
            Request "pendiente-pagado" PUT $path @{ estado = "Pagado" } $adminToken 200 | Out-Null
            Request "pagado-enviado" PUT $path @{ estado = "Enviado" } $adminToken 200 | Out-Null
            Request "enviado-entregado" PUT $path @{ estado = "Entregado" } $adminToken 200 | Out-Null
            Request "entregado-cancelado" PUT $path @{ estado = "Cancelado" } $adminToken 409 | Out-Null
        }
    }

    $a = NewProduct "atomico-A" 30 5
    $b = NewProduct "atomico-B" 40 1
    AddItem $u1 $a 1
    AddItem $u1 $b 1
    SetStock $b 0
    $beforeA = Stock $a "antes-A"
    $beforeB = Stock $b "antes-B"
    $beforeCart = Request "antes-carrito" GET "/api/carrito" $null $u1.Token 200
    $beforeOrders = OrderCount $u1 "antes-pedidos"
    $failedCheckout = Checkout $u1 "checkout-atomico" 400
    Assert ($failedCheckout.Json.mensaje -like "*$($b.nombre)*") "El error debe nombrar el producto sin stock."
    $afterA = Stock $a "despues-A"
    $afterB = Stock $b "despues-B"
    $afterCart = Request "despues-carrito" GET "/api/carrito" $null $u1.Token 200
    $afterOrders = OrderCount $u1 "despues-pedidos"
    Write-Host "[atomicidad] A $beforeA->$afterA; B $beforeB->$afterB; pedidos $beforeOrders->$afterOrders; carrito igual: $($beforeCart.Body -ceq $afterCart.Body)"
    Assert ($beforeA -eq $afterA -and $beforeB -eq $afterB -and $beforeOrders -eq $afterOrders -and
        $beforeCart.Body -ceq $afterCart.Body) "Checkout fallido no fue atomico."
    foreach ($item in $afterCart.Json.items) {
        Request "limpiar-$($item.id)" DELETE "/api/carrito/items/$($item.id)" $null $u1.Token 204 | Out-Null
    }

    $sameCartProduct = NewProduct "mismo-carrito" 10 5
    AddItem $u1 $sameCartProduct 1
    $sameCartBefore = OrderCount $u1 "mismo-carrito-antes-pedidos"
    $sameCartRequest = @{ Path = "/api/pedidos"; Method = "POST"; Body = @{ direccionId = $u1.AddressId; metodoPago = "Tarjeta" }; Token = $u1.Token }
    $null = ParallelRequests "mismo-carrito" @($sameCartRequest, $sameCartRequest) @(201, 400)
    $sameCartStock = Stock $sameCartProduct "mismo-carrito-stock"
    $sameCartAfter = OrderCount $u1 "mismo-carrito-despues-pedidos"
    Write-Host "[mismo-carrito resultado] stock=$sameCartStock; pedidos nuevos=$($sameCartAfter - $sameCartBefore)"
    Assert ($sameCartStock -eq 4 -and $sameCartAfter - $sameCartBefore -eq 1) "El mismo carrito produjo pedidos duplicados."

    for ($i = 1; $i -le 5; $i++) {
        $product = NewProduct "compra-$i" 10 1
        AddItem $u1 $product 1
        AddItem $u2 $product 1
        $before1 = OrderCount $u1 "compra-$i-antes-u1"
        $before2 = OrderCount $u2 "compra-$i-antes-u2"
        $results = @(ParallelRequests "compra-$i" @(
            @{ Path = "/api/pedidos"; Method = "POST"; Body = @{ direccionId = $u1.AddressId; metodoPago = "Tarjeta" }; Token = $u1.Token },
            @{ Path = "/api/pedidos"; Method = "POST"; Body = @{ direccionId = $u2.AddressId; metodoPago = "Tarjeta" }; Token = $u2.Token }
        ) @(201, 400))
        $final = Stock $product "compra-$i-stock-final"
        $after1 = OrderCount $u1 "compra-$i-despues-u1"
        $after2 = OrderCount $u2 "compra-$i-despues-u2"
        Write-Host "[compra-$i resultado] stock=$final; pedidos nuevos=$(($after1 + $after2) - ($before1 + $before2))"
        Assert ($final -eq 0 -and ($after1 + $after2) - ($before1 + $before2) -eq 1) "Compra concurrente inconsistente."
        $loser = if ($results[0].Status -eq 400) { $u1 } else { $u2 }
        $cart = Request "compra-$i-carrito-perdedor" GET "/api/carrito" $null $loser.Token 200
        Assert (@($cart.Json.items).Count -eq 1 -and $cart.Json.items[0].productoId -eq $product.id) "El carrito del perdedor no se conservo."
        Request "compra-$i-limpiar" DELETE "/api/carrito/items/$($cart.Json.items[0].id)" $null $loser.Token 204 | Out-Null
    }

    foreach ($mode in @("cliente-cliente", "admin-cliente")) {
        for ($i = 1; $i -le 5; $i++) {
            $product = NewProduct "$mode-$i" 10 5
            AddItem $u1 $product 2
            $order = Checkout $u1 "$mode-$i-checkout"
            $remaining = Stock $product "$mode-$i-antes"
            Assert ($remaining -eq 3) "Stock despues de checkout incorrecto."
            $clientRequest = @{ Path = "/api/pedidos/$($order.Json.id)/cancelar"; Method = "PUT"; Body = $null; Token = $u1.Token }
            $secondRequest = if ($mode -eq "admin-cliente") {
                @{ Path = "/api/admin/pedidos/$($order.Json.id)/estado"; Method = "PUT"; Body = @{ estado = "Cancelado" }; Token = $adminToken }
            } else { $clientRequest }
            $null = ParallelRequests "$mode-$i" @($clientRequest, $secondRequest) @(200, 409)
            $final = Stock $product "$mode-$i-despues"
            Write-Host "[$mode-$i resultado] stock inicial=5; tras compra=$remaining; tras cancelaciones=$final"
            Assert ($final -eq 5) "La cancelacion no devolvio exactamente dos unidades."
            if ($i -eq 1) {
                Request "$mode-secuencial" PUT "/api/pedidos/$($order.Json.id)/cancelar" $null $u1.Token 409 | Out-Null
                Assert ((Stock $product "$mode-secuencial-stock") -eq 5) "La segunda cancelacion altero el stock."
                Request "$mode-estado-invalido" PUT "/api/admin/pedidos/$($order.Json.id)/estado" @{ estado = "Pagado" } $adminToken 409 | Out-Null
                Request "$mode-estado-inexistente" PUT "/api/admin/pedidos/$($order.Json.id)/estado" @{ estado = "Foo" } $adminToken 400 | Out-Null
            }
        }
    }
    Write-Host "FASE 7: todas las verificaciones terminaron correctamente."
} finally {
    $env:ConnectionStrings__DefaultConnection = $previousConnection
}
