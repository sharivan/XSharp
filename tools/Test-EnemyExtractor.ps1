param(
    [Parameter(Mandatory)][string]$Extractor,
    [Parameter(Mandatory)][string]$X1Rom,
    [string]$OutputDirectory = (Join-Path ([IO.Path]::GetTempPath()) ('XSharp-Extractor-Smoke-' + [Guid]::NewGuid().ToString('N')))
)

$ErrorActionPreference = 'Stop'
$extractorPath = (Resolve-Path -LiteralPath $Extractor).Path
$romPath = (Resolve-Path -LiteralPath $X1Rom).Path
$outputPath = [IO.Path]::GetFullPath($OutputDirectory)
if (Test-Path -LiteralPath $outputPath) { throw 'Choose a fresh smoke-test directory.' }
New-Item -ItemType Directory -Path $outputPath | Out-Null

function Invoke-Extractor([int]$ExpectedExitCode, [string[]]$ToolArguments) {
    & $extractorPath @ToolArguments
    if ($LASTEXITCODE -ne $ExpectedExitCode) { throw "Expected exit $ExpectedExitCode, got $LASTEXITCODE." }
}

Invoke-Extractor 0 @('--help')
Invoke-Extractor 2 @()
Invoke-Extractor 1 @('--unknown-option')
Invoke-Extractor 1 @('--ids', 'FFFFFFFFFF')
Invoke-Extractor 1 @('--instruction-limit', '99999999999999')

$invalidRom = Join-Path $outputPath 'unsupported.sfc'
[IO.File]::WriteAllBytes($invalidRom, [byte[]]::new(0x8000))
$invalidOutput = Join-Path $outputPath 'invalid'
Invoke-Extractor 1 @('--rom', $invalidRom, '--output', $invalidOutput)
if (Test-Path -LiteralPath $invalidOutput) { throw 'Invalid revision created output.' }
Invoke-Extractor 1 @('--rom', $romPath, '--ids', '100', '--output', $invalidOutput)
if (Test-Path -LiteralPath $invalidOutput) { throw 'Invalid object ID created output.' }
Invoke-Extractor 1 @('--rom', $romPath, '--rom', $romPath, '--output', $invalidOutput)
if (Test-Path -LiteralPath $invalidOutput) { throw 'Duplicate game created output.' }

$raw = [IO.File]::ReadAllBytes($romPath)
if ($raw.Length % 0x8000 -eq 512) { $raw = $raw[512..($raw.Length - 1)] }
$headered = [byte[]]::new($raw.Length + 512)
[Array]::Fill[byte]($headered, 0xAB, 0, 512)
[Array]::Copy($raw, 0, $headered, 512, $raw.Length)
$headeredRom = Join-Path $outputPath 'headered.sfc'
[IO.File]::WriteAllBytes($headeredRom, $headered)
$firstOutput = Join-Path $outputPath 'first'
$secondOutput = Join-Path $outputPath 'headered'
$thirdOutput = Join-Path $outputPath 'repeat'
$packetOptions = @('--ids', '10,1D', '--instruction-limit', '256', '--call-depth', '0', '--all-palettes')
Invoke-Extractor 0 (@('--rom', $romPath, '--output', $firstOutput) + $packetOptions)
Invoke-Extractor 0 (@('--rom', $headeredRom, '--output', $secondOutput) + $packetOptions)
Invoke-Extractor 0 (@('--rom', $romPath, '--output', $thirdOutput) + $packetOptions)

$catalog = Get-Content -LiteralPath (Join-Path $secondOutput 'x1/catalog.json') -Raw | ConvertFrom-Json
if ($catalog.copier_header_bytes -ne 512) { throw 'Copier header was not recorded.' }
$count = 0
foreach ($packet in (Get-ChildItem -LiteralPath (Join-Path $firstOutput 'x1') -Directory)) {
    foreach ($file in (Get-ChildItem -LiteralPath $packet.FullName -File)) {
        $relative = Join-Path (Join-Path 'x1' $packet.Name) $file.Name
        $expected = (Get-FileHash -LiteralPath $file.FullName -Algorithm SHA256).Hash
        foreach ($other in @($secondOutput, $thirdOutput)) {
            $actual = (Get-FileHash -LiteralPath (Join-Path $other $relative) -Algorithm SHA256).Hash
            if ($actual -ne $expected) { throw "Nondeterministic or header-dependent packet: $relative" }
        }
        $count++
    }
}
Invoke-Extractor 1 (@('--rom', $romPath, '--output', $firstOutput) + $packetOptions)
foreach ($file in (Get-ChildItem -LiteralPath (Join-Path $firstOutput 'x1') -Filter manifest.json -Recurse)) {
    $relative = [IO.Path]::GetRelativePath($firstOutput, $file.FullName)
    if ((Get-FileHash -LiteralPath $file.FullName).Hash -ne (Get-FileHash -LiteralPath (Join-Path $thirdOutput $relative)).Hash) {
        throw 'Refused overwrite changed a manifest.'
    }
}
Write-Output "PASS standalone console, exit codes, revision/ID/duplicate rejection, copier header, all-palettes, $count deterministic packet files and overwrite protection."
Write-Output "Artifacts retained in $outputPath"
