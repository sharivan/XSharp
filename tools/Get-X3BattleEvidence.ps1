#requires -Version 7.2
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Installation,
    [string]$OutputFile
)

# B397. Read only metadata and file hashes, including when the host mounts
# the music from XSharp.Assets.X3.dll. Never load or execute its code.
$ErrorActionPreference = 'Stop'
$root = (Get-Item -LiteralPath $Installation -ErrorAction Stop).FullName
if (-not [IO.Directory]::Exists($root)) { throw 'Expected a LevelSandbox installation directory.' }
$package = Join-Path $root 'XSharp.Assets.X3.dll'
$prefix = 'Sounds/Native/X3/Music/'
$resources = @{}
$stream = $null
$reader = $null

function Get-X3MusicItem([string]$Name) {
    if ($Name -notmatch '^[^/\\:*?"<>|]+[.](?:json|mp3|flac|wav)$') {
        throw 'Invalid X3 music file name in manifest.'
    }
    $resource = $prefix + $Name
    $loose = Join-Path $root ('Assets/' + $resource)
    $onDisk = [IO.File]::Exists($loose)
    $source = 'missing'
    $digest = $null
    $json = $null
    $size = $null
    if ($resources.ContainsKey($resource)) {
        $source = 'assembly'
        $offset = $resources[$resource]
        $section = $reader.GetSectionData($resourceArea.RelativeVirtualAddress)
        if ($offset -lt 0 -or $offset + 4 -gt $resourceArea.Size) { throw 'Invalid embedded resource offset.' }
        $size = [BitConverter]::ToInt32([byte[]]$section.GetContent($offset, 4), 0)
        if ($size -lt 0 -or $offset + 4 + $size -gt $resourceArea.Size) { throw 'Invalid embedded resource size.' }
        [byte[]]$data = $section.GetContent($offset + 4, $size)
        $digest = [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($data))
        if ($Name -eq 'manifest.json') { $json = [Text.Encoding]::UTF8.GetString($data).TrimStart([char]0xfeff) }
    }
    elseif ($onDisk) {
        $source = 'file'
        $size = (Get-Item -LiteralPath $loose).Length
        $digest = (Get-FileHash -LiteralPath $loose -Algorithm SHA256).Hash
        if ($Name -eq 'manifest.json') { $json = [IO.File]::ReadAllText($loose) }
    }
    return [pscustomobject]@{
        source = $source
        shadowedFile = $onDisk -and $source -eq 'assembly'
        bytes = $size
        sha256 = $digest
        json = $json
    }
}

function Get-X3HashField($Value) {
    if ($Value -match '^[0-9a-f]{64}$') { return $Value.ToUpperInvariant() }
}

try {
    if ([IO.File]::Exists($package)) {
        $stream = [IO.File]::OpenRead($package)
        $reader = [System.Reflection.PortableExecutable.PEReader]::new($stream)
        $metadata = [System.Reflection.Metadata.PEReaderExtensions]::GetMetadataReader($reader)
        $resourceArea = $reader.PEHeaders.CorHeader.ResourcesDirectory
        foreach ($handle in $metadata.ManifestResources) {
            $row = $metadata.GetManifestResource($handle)
            $key = $metadata.GetString($row.Name).Replace('\', '/')
            if (-not $key.StartsWith($prefix, [StringComparison]::OrdinalIgnoreCase)) { continue }
            if (-not $row.Implementation.IsNil) { throw 'External X3 music resource.' }
            $resources.Add($key, [int]$row.Offset)
        }
    }

    $manifest = Get-X3MusicItem 'manifest.json'
    $issues = [Collections.Generic.List[string]]::new()
    $entries = @()
    $catalog = $null
    $entry = $null
    $track = $null
    $declared = $null
    $banks = @()
    if ($manifest.source -eq 'missing') { $issues.Add('missing-manifest') }
    else {
        $catalog = ConvertFrom-Json -InputObject $manifest.json
        if ($catalog.schema -ne 3 -or $catalog.game -ne 'x3') { $issues.Add('unexpected-manifest') }
        $entries = @($catalog.entries | Where-Object { $_.id -eq 34 })
        if ($entries.Count -ne 1) { $issues.Add('missing-or-duplicate-command') }
        else {
            $entry = $entries[0]
            $banks = @($entry.captureBanks | Where-Object { $null -ne $_ } | ForEach-Object { [int]$_ })
            if ($banks -notcontains 81) { $issues.Add('bank-51-unconfirmed') }
            elseif (($banks -join ',') -ne '81,78,79,80,82') { $issues.Add('unexpected-bank-order') }
            $declared = Get-X3HashField $entry.sha256
            if (-not $declared) { $issues.Add('missing-declared-hash') }
            if ($entry.file) { $track = Get-X3MusicItem $entry.file }
            if (-not $track -or $track.source -eq 'missing') { $issues.Add('missing-track') }
            elseif ($declared -and $declared -ne $track.sha256) { $issues.Add('track-hash-mismatch') }
        }
    }
    $report = [ordered]@{
        case = 'B397'
        command = '0x22'
        manifestSource = $manifest.source
        manifestShadowsFile = $manifest.shadowedFile
        manifestSha256 = $manifest.sha256
        sourceManifestSha256 = Get-X3HashField $catalog.sourceManifestSha256
        matches = $entries.Count
        captureBanks = $banks
        trackSource = $track.source
        trackShadowsFile = $track.shadowedFile
        trackBytes = $track.bytes
        declaredSha256 = $declared
        trackSha256 = $track.sha256
        sourcePcmSha256 = Get-X3HashField $entry.sourcePcmSha256
        pcmSha256 = Get-X3HashField $entry.pcmSha256
        issues = $issues.ToArray()
    }
    $result = ConvertTo-Json -InputObject $report -Depth 4
    if ($OutputFile) {
        $destination = [IO.File]::Open([IO.Path]::GetFullPath($OutputFile), [IO.FileMode]::CreateNew)
        try {
            $bytes = [Text.Encoding]::UTF8.GetBytes($result + [Environment]::NewLine)
            $destination.Write($bytes, 0, $bytes.Length)
        }
        finally { $destination.Dispose() }
    }
    $result
}
finally {
    if ($reader) { $reader.Dispose() }
    if ($stream) { $stream.Dispose() }
}
