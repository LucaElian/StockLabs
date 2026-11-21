# Ejecuta las pruebas de Productos.http y guarda todas las respuestas en un JSON.
# Requisitos: PowerShell 5.1+ y StockLab.Api en ejecucion (HTTPS local).
# Uso desde StockLabs: powershell -NoProfile -ExecutionPolicy Bypass -File .\tests\EjecutarProductos.ps1
# Opcional: agregá -SoloErrores para ejecutar únicamente casos con HTTP esperado >= 400.
# IMPORTANTE: las pruebas HTTP 201 insertan productos en la base de datos local.

param(
    [switch]$SoloErrores
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Net.Http -ErrorAction Stop
$archivoHttp = Join-Path $PSScriptRoot 'Productos.http'
$archivoSalida = Join-Path $PSScriptRoot 'ResultadosProductos.json'

if (-not (Test-Path -LiteralPath $archivoHttp)) {
    throw "No se encuentra Productos.http en $PSScriptRoot. Colocá ambos archivos en la carpeta tests."
}

$contenido = [System.IO.File]::ReadAllText($archivoHttp, [System.Text.Encoding]::UTF8)
$baseUrlMatch = [regex]::Match($contenido, '(?m)^@baseUrl[ \t]*=[ \t]*(https?://[^\s]+)')
if (-not $baseUrlMatch.Success) {
    throw 'No se encontró @baseUrl = https://... en Productos.http.'
}
$baseUrl = $baseUrlMatch.Groups[1].Value.TrimEnd('/')
$destino = [uri]$baseUrl
if ($destino.Host -notin @('localhost', '127.0.0.1', '::1')) {
    throw 'Por seguridad, este ejecutor solo admite localhost o 127.0.0.1. No ejecutes las pruebas contra producción.'
}
if (-not $SoloErrores) {
    Write-Warning 'Se ejecutarán también las solicitudes HTTP 201, que insertan productos en stocklab_db.'
}

# Cada bloque empieza por ###. Conservamos el cuerpo original, incluso cuando el JSON es inválido.
$bloques = [regex]::Split($contenido, '(?m)^###[ \t]*')
$resultados = [System.Collections.Generic.List[object]]::new()

# HttpClient NO lanza una excepción por HTTP 400/415. Así podemos leer
# el cuerpo de la respuesta sin depender del comportamiento de Invoke-WebRequest.
$handler = [System.Net.Http.HttpClientHandler]::new()
$handler.AllowAutoRedirect = $false
$httpClient = [System.Net.Http.HttpClient]::new($handler)
$httpClient.Timeout = [TimeSpan]::FromSeconds(15)

foreach ($bloque in $bloques) {
    $lineas = @($bloque -split '\r?\n')
    if ($lineas.Count -eq 0) { continue }
    $titulo = $lineas[0].Trim()

    # Solo procesamos casos numerados (01, 02, ... 53).
    $numeroMatch = [regex]::Match($titulo, '^(\d{2})[ \t]')
    if (-not $numeroMatch.Success) { continue }
    $numero = [int]$numeroMatch.Groups[1].Value

    $esperadoMatch = [regex]::Match($titulo, 'Esperado:[ \t]*HTTP[ \t]*(\d{3})')
    if (-not $esperadoMatch.Success) {
        throw "La prueba $numero no indica 'Esperado: HTTP NNN' en su título."
    }
    $esperado = [int]$esperadoMatch.Groups[1].Value
    if ($SoloErrores -and $esperado -lt 400) { continue }

    $indiceMetodo = -1
    $metodo = ''
    $ruta = ''
    for ($i = 1; $i -lt $lineas.Count; $i++) {
        $m = [regex]::Match($lineas[$i].Trim(), '^(GET|POST|PUT|PATCH|DELETE|HEAD|OPTIONS)[ \t]+(\S+)$')
        if ($m.Success) {
            $indiceMetodo = $i
            $metodo = $m.Groups[1].Value
            $ruta = $m.Groups[2].Value
            break
        }
    }
    if ($indiceMetodo -lt 0) { throw "No se encontró el método HTTP en la prueba $numero." }

    $cabeceras = @{}
    $indice = $indiceMetodo + 1
    while ($indice -lt $lineas.Count -and -not [string]::IsNullOrWhiteSpace($lineas[$indice])) {
        $h = [regex]::Match($lineas[$indice], '^([^:]+):[ \t]*(.*)$')
        if ($h.Success) {
            $cabeceras[$h.Groups[1].Value.Trim()] = $h.Groups[2].Value.Trim()
        }
        $indice++
    }
    if ($indice -lt $lineas.Count) { $indice++ } # Línea vacía entre headers y body.

    $cuerpo = ''
    if ($indice -lt $lineas.Count) {
        $cuerpo = [string]::Join("`n", [string[]]$lineas[$indice..($lineas.Count - 1)])
        $cuerpo = $cuerpo.TrimEnd([char[]]@("`r", "`n"))
    }

    $url = $ruta.Replace('{{baseUrl}}', $baseUrl)
    $tipoContenido = if ($cabeceras.ContainsKey('Content-Type')) { $cabeceras['Content-Type'] } else { 'application/json' }
    # UTF-8 es necesario para los nombres con acentos/ñ en PowerShell 5.1.
    if ($tipoContenido -notmatch '(?i)charset=') { $tipoContenido += '; charset=utf-8' }
    $estado = $null
    $respuestaTexto = ''
    $errorConexion = $null

    $request = $null
    $respuestaHttp = $null
    try {
        $request = [System.Net.Http.HttpRequestMessage]::new(
            [System.Net.Http.HttpMethod]::new($metodo),
            [uri]$url
        )

        # Bytes UTF-8 para conservar Ñ y acentos. También soporta cuerpos vacíos
        # y JSON mal formado, sin intentar corregirlos antes de enviarlos.
        $bytes = [System.Text.Encoding]::UTF8.GetBytes($cuerpo)
        $request.Content = [System.Net.Http.ByteArrayContent]::new($bytes)
        $request.Content.Headers.ContentType = [System.Net.Http.Headers.MediaTypeHeaderValue]::Parse($tipoContenido)

        $respuestaHttp = $httpClient.SendAsync($request).GetAwaiter().GetResult()
        $estado = [int]$respuestaHttp.StatusCode
        $respuestaTexto = $respuestaHttp.Content.ReadAsStringAsync().GetAwaiter().GetResult()
    }
    catch {
        $errorConexion = $_.Exception.Message
    }
    finally {
        if ($null -ne $respuestaHttp) { $respuestaHttp.Dispose() }
        if ($null -ne $request) { $request.Dispose() }
    }

    # La respuesta puede ser JSON (201/400/415) o texto (por ejemplo, un error 500).
    $respuesta = $respuestaTexto
    if (-not [string]::IsNullOrWhiteSpace($respuestaTexto)) {
        try { $respuesta = ConvertFrom-Json -InputObject $respuestaTexto -ErrorAction Stop }
        catch { $respuesta = $respuestaTexto }
    }
    else {
        $respuesta = $null
    }

    $coincide = ($null -ne $estado -and $estado -eq $esperado)
    $resultados.Add([ordered]@{
        numero = $numero
        prueba = $titulo
        esperadoHttp = $esperado
        recibidoHttp = $estado
        coincideHttp = $coincide
        solicitud = [ordered]@{
            metodo = $metodo
            url = $url
            cuerpo = $cuerpo
        }
        respuesta = $respuesta
        respuestaCapturada = (-not [string]::IsNullOrWhiteSpace($respuestaTexto))
        errorConexion = $errorConexion
    })

    $icono = if ($coincide) { 'OK' } else { 'REVISAR' }
    $estadoTexto = if ($null -eq $estado) { 'sin conexión' } else { "$estado" }
    Write-Host ("[{0:00}/53] {1,-7} HTTP {2} (esperado {3})" -f $numero, $icono, $estadoTexto, $esperado)
}

$httpClient.Dispose()
$handler.Dispose()

$total = $resultados.Count
$coincidentes = @($resultados | Where-Object { $_['coincideHttp'] }).Count
$noCoincidentes = $total - $coincidentes
$respuestas400SinCuerpo = @($resultados | Where-Object {
    $_['recibidoHttp'] -eq 400 -and -not $_['respuestaCapturada']
}).Count
$informe = [ordered]@{
    fecha = (Get-Date).ToString('o')
    baseUrl = $baseUrl
    total = $total
    codigosHttpCoincidentes = $coincidentes
    codigosHttpDiferentes = $noCoincidentes
    respuestas400SinCuerpo = $respuestas400SinCuerpo
    nota = 'coincideHttp solo compara codigos HTTP. respuestaCapturada indica si se obtuvo un cuerpo; este script no verifica mensajes ni persistencia.'
    pruebas = @($resultados.ToArray())
}

$json = ConvertTo-Json -InputObject $informe -Depth 30
[System.IO.File]::WriteAllText($archivoSalida, $json, [System.Text.UTF8Encoding]::new($false))
Write-Host ""
Write-Host "Finalizado: $coincidentes/$total codigos HTTP coinciden con lo esperado."
Write-Host "Respuestas HTTP 400 sin cuerpo capturado: $respuestas400SinCuerpo"
Write-Host "Resultados guardados en: $archivoSalida"
Write-Host 'Revisá los casos REVISAR y comprobá los registros insertados en pgAdmin.'

if ($noCoincidentes -gt 0) {
    exit 1
}

exit 0
