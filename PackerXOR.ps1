param (
    [string]$SourceFolder = ".\tools",
    [string]$OutputFolder = ".\Resources",
    [string]$OutputFile = "tools.bin",
    [byte]$XorKey = 0x5A,
    [int64]$MaxPartSizeBytes = 90MB
)

$ErrorActionPreference = "Stop"

# 1. Rutas absolutas para trabajar seguro
$SourcePath = Resolve-Path $SourceFolder -ErrorAction SilentlyContinue
if (-not $SourcePath) {
    Write-Error "La carpeta fuente '$SourceFolder' no existe. Crea la carpeta y pon tus ejecutables alli."
    exit 1
}

$OutputDir = New-Item -ItemType Directory -Path $OutputFolder -Force
$TempZip = Join-Path $OutputDir.FullName "temp.zip"
$FinalBin = Join-Path $OutputDir.FullName $OutputFile

# Limpiar archivos previos del mismo patron para evitar residuos
Get-ChildItem -Path $OutputDir.FullName -Filter "$OutputFile.*" -File -ErrorAction SilentlyContinue |
    Remove-Item -Force -ErrorAction SilentlyContinue

if (Test-Path $FinalBin) {
    Remove-Item $FinalBin -Force
}

# 2. Comprimir la carpeta en temp.zip
Write-Host "Comprimiendo la carpeta '$SourceFolder' en un archivo temporal..."
if (Test-Path $TempZip) { Remove-Item $TempZip -Force }
Compress-Archive -Path "$($SourcePath.Path)\*" -DestinationPath $TempZip -Force

# 3. Leer el zip como array de bytes
Write-Host "Leyendo el archivo temporal y aplicando XOR con clave 0x$($XorKey.ToString('X2'))..."
$bytes = [System.IO.File]::ReadAllBytes($TempZip)

# 4. Aplicar XOR a cada byte
for ($i = 0; $i -lt $bytes.Length; $i++) {
    $bytes[$i] = $bytes[$i] -bxor $XorKey
}

# 5. Guardar el binario en un solo archivo o en partes de 90MB
if ($bytes.Length -le $MaxPartSizeBytes) {
    Write-Host "Guardando el archivo final en '$FinalBin'..."
    [System.IO.File]::WriteAllBytes($FinalBin, $bytes)
}
else {
    Write-Host "Tamano total mayor al limite de 90MB. Iniciando split multipart..."

    $totalParts = [int][Math]::Ceiling($bytes.Length / [double]$MaxPartSizeBytes)

    for ($partIndex = 0; $partIndex -lt $totalParts; $partIndex++) {
        $offset = [int64]$partIndex * $MaxPartSizeBytes
        $remaining = [int64]$bytes.Length - $offset
        $currentPartSize = [int][Math]::Min($MaxPartSizeBytes, $remaining)

        $partBytes = New-Object byte[] $currentPartSize
        [System.Buffer]::BlockCopy($bytes, [int]$offset, $partBytes, 0, $currentPartSize)

        $partNumber = ($partIndex + 1).ToString("000")
        $partFile = Join-Path $OutputDir.FullName "$OutputFile.$partNumber"

        Write-Host "Guardando parte $($partIndex + 1)/$totalParts en '$partFile'..."
        [System.IO.File]::WriteAllBytes($partFile, $partBytes)
    }
}

# 6. Limpiar archivos temporales
Write-Host "Limpiando archivo temporal..."
Remove-Item $TempZip -Force

Write-Host "Proceso completado exitosamente."
