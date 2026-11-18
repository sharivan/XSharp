param(
    [string]$Configuration = 'Release',
    [string]$Report
)
$ErrorActionPreference = 'Stop'
$repoRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$sourceRoot = [IO.Path]::GetFullPath((Join-Path $repoRoot 'XSharp/Assets'))
$results = @()
foreach ($game in @('X1','X2','X3')) {
    $assemblyPath = Join-Path $repoRoot "XSharp.Assets.$game/bin/$Configuration/net9.0/XSharp.Assets.$game.dll"
    $assembly = [Reflection.Assembly]::LoadFrom($assemblyPath)
    if (@($assembly.DefinedTypes).Count -ne 0) { throw "Asset assembly declares types: $game" }
    if (@($assembly.GetReferencedAssemblies() | Where-Object Name -Like 'XSharp*').Count -ne 0) { throw "Asset assembly depends on gameplay: $game" }
    foreach ($required in @("Profiles/$game/player.json","Profiles/$game/buster.json","Profiles/$game/common-audio.json","Profiles/$game/physics.json","Sounds/Native/$game/Sfx/Common/manifest.json")) {
        if ($required -notin ($assembly.GetManifestResourceNames().Replace('\','/'))) { throw "Missing required asset: $required" }
    }
    $count = 0
    $bytes = 0L
    foreach ($resource in $assembly.GetManifestResourceNames()) {
        $relative = $resource.Replace('\','/')
        if ($relative.StartsWith("Profiles/$game/",[StringComparison]::Ordinal)) {
            $sourcePath = [IO.Path]::GetFullPath((Join-Path $repoRoot "XSharp.Assets.$game/Profiles/$([IO.Path]::GetFileName($relative))"))
            $allowedRoot = [IO.Path]::GetFullPath((Join-Path $repoRoot "XSharp.Assets.$game/Profiles"))
        } else {
            $sourcePath = [IO.Path]::GetFullPath((Join-Path $sourceRoot $relative))
            $allowedRoot = $sourceRoot
        }
        if (-not $sourcePath.StartsWith($allowedRoot + [IO.Path]::DirectorySeparatorChar, [StringComparison]::OrdinalIgnoreCase)) { throw 'Resource escapes source root' }
        if (-not (Test-Path -LiteralPath $sourcePath -PathType Leaf)) { throw "Missing resource source: $relative" }
        $stream = $assembly.GetManifestResourceStream($resource)
        try {
            $length = $stream.Length
            $hash = [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($stream))
            if ($hash -ne (Get-FileHash -LiteralPath $sourcePath -Algorithm SHA256).Hash) { throw "Resource checksum mismatch: $relative" }
            $bytes += $length
            $count++
        } finally { $stream.Dispose() }
    }
    if ($count -eq 0) { throw "Empty resource assembly: $game" }
    $results += [ordered]@{ game=$game; resourceCount=$count; sourceBytes=$bytes; definedTypes=0; engineReferences=0; allSourceHashesMatch=$true }
}
$document = [ordered]@{ schema=1; packages=$results }
$json = $document | ConvertTo-Json -Depth 5
if ($Report) { [IO.File]::WriteAllText([IO.Path]::GetFullPath($Report),$json+[Environment]::NewLine,[Text.UTF8Encoding]::new($false)) }
$json
