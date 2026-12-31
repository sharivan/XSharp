param(
    [Parameter(Mandatory=$true)][string]$X1Rom,
    [Parameter(Mandatory=$true)][string]$X2Rom,
    [Parameter(Mandatory=$true)][string]$X3Rom,
    [string]$Core = "$env:LOCALAPPDATA\XSharp\AudioExtractor\core\snes9x_libretro.dll",
    [string]$Output,
    [ValidateRange(1,1800)][int]$MusicSeconds = 1800,
    [ValidateRange(1,1800)][int]$EffectSeconds = 15,
    [switch]$Resume,
    [switch]$MetadataOnly,
    [ValidateSet('X1','X2','X3')][string]$OnlyGame,
    [switch]$NoBuild,
    [ValidateSet('wav','flac','mp3')][string]$Format = 'flac',
    [string]$Ffmpeg,
    [ValidateRange(0,9)][int]$Mp3Quality = 2,
    [string]$NameMap,
    [string]$ExtractorAssembly
)
# Reproducible local asset import. The emulator runs only in AudioExtractor;
# this script arranges its output and shares byte-identical clips across contexts.
$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot -Parent
if (!$Output) { $Output = Join-Path $repo 'XSharp\Assets\Sounds\Native' }
$Output = [IO.Path]::GetFullPath($Output)
$Core = [IO.Path]::GetFullPath($Core)
if (!$MetadataOnly -and !$Ffmpeg -and $Format -ne 'wav') {
    $Ffmpeg = (Get-ChildItem -LiteralPath (Join-Path $env:LOCALAPPDATA 'XSharp\AudioExtractor\ffmpeg') -Recurse -Filter ffmpeg.exe -ErrorAction SilentlyContinue | Select-Object -First 1).FullName
}
if (!$MetadataOnly -and $Format -ne 'wav' -and !(Test-Path -LiteralPath $Ffmpeg -PathType Leaf)) { throw 'Provide -Ffmpeg or run tools/Get-AudioEncoder.ps1.' }
if (!$MetadataOnly -and !(Test-Path -LiteralPath $Core -PathType Leaf)) { throw "Core absent: $Core" }
if ((Test-Path -LiteralPath $Output) -and (Get-ChildItem -LiteralPath $Output -Force | Select-Object -First 1) -and !$Resume -and !$MetadataOnly) {
    throw 'Output must be empty; use -Resume to validate and retain completed batches.'
}
if (!$NoBuild) {
    & dotnet build (Join-Path $repo 'AudioExtractor') -c Release --nologo
    if ($LASTEXITCODE -ne 0) { throw 'AudioExtractor build failed.' }
}
$extractor = if ($ExtractorAssembly) { [IO.Path]::GetFullPath($ExtractorAssembly) } else { Join-Path $repo 'AudioExtractor\bin\Release\net9.0\XSharp.Tools.Audio.dll' }
$coreHash = if ($MetadataOnly) { $null } else { (Get-FileHash -LiteralPath $Core -Algorithm SHA256).Hash }
$utf8 = New-Object System.Text.UTF8Encoding($false)
function Write-Json($path, $value) {
    [IO.File]::WriteAllText($path, ($value | ConvertTo-Json -Depth 25), $utf8)
}
function Write-ContextAliases($gamePath, $catalog) {
    $contextAliases = [ordered]@{}
    foreach ($context in $catalog.EffectContexts) {
        foreach ($alias in $context.Aliases) { $contextAliases[$alias] = $context.Name }
    }
    Write-Json (Join-Path $gamePath 'Sfx\context-aliases.json') ([ordered]@{ schema = 1; aliases = $contextAliases })
}
function Read-Manifest($path) {
    $manifest = Get-Content -LiteralPath $path -Raw | ConvertFrom-Json
    # Earlier schema-1 captures used System.Text.Json's base64 byte[] format.
    # Normalize those source bank bytes to readable numeric arrays on import.
    if ($manifest.extraBanks -is [string]) {
        $manifest.extraBanks = @([Convert]::FromBase64String($manifest.extraBanks) | ForEach-Object { [int]$_ })
    }
    return $manifest
}
# Earlier X3 captures of $22 did not include the bank left by the stage.
# Refresh one verified entry. Keep any other commands sharing its file intact.
function Update-X3BattleMusic($rom, $catalog, $path, $seconds, $manifest, $old, $expectedBanks) {
    $work = Join-Path $path ('.capture-' + [guid]::NewGuid().ToString('N'))
    [IO.Directory]::CreateDirectory($work) | Out-Null
    $preserve = $false
    try {
        Capture $rom $catalog $work $seconds @(0x22) @() $true
        $batch = Read-Manifest (Join-Path $work 'manifest.json')
        $track = $batch.entries[0]
        if ($batch.entries.Count -ne 1 -or $track.id -ne 0x22 -or
            ($track.captureBanks -join ',') -ne $expectedBanks -or !$track.file -or
            [IO.Path]::GetFileName($track.file) -ne $track.file -or
            [IO.Path]::GetExtension($track.file) -ne ".$Format") {
            throw 'The new X3 battle capture is missing its resident bank or output file.'
        }
        foreach ($key in 'romSha1','coreSha256','canonicalStateSha256','format','encoderSha256','bootFrames','loopPolicy','captureProfile') {
            if ($manifest.$key -ne $batch.$key) { throw "X3 battle capture mismatch: $key" }
        }
        if ($Format -eq 'mp3' -and $manifest.mp3Quality -ne $batch.mp3Quality) {
            throw 'Resume MP3 quality differs from the original batch.'
        }
        $source = Join-Path $work $track.file
        if ((Get-FileHash -LiteralPath $source -Algorithm SHA256).Hash -ne $track.sha256) {
            throw 'Invalid replacement X3 battle capture.'
        }
        $shared = @($manifest.entries | Where-Object { $_.file -eq $old.file }).Count -gt 1
        if (!$old.file -or [IO.Path]::GetFileName($old.file) -ne $old.file -or
            [IO.Path]::GetExtension($old.file) -ne ".$Format") {
            throw 'Unexpected path for old X3 battle capture.'
        }
        $track.file = if ($shared) { "x3-music-22-bank51.$Format" } else { $old.file }
        $target = Join-Path $path $track.file
        $manifest.entries = @($manifest.entries | ForEach-Object { if ($_.id -eq 0x22) { $track } else { $_ } })
        $updated = Join-Path $work 'updated.json'
        Write-Json $updated $manifest
        $backup = Join-Path $work 'old'
        if ($shared) { [IO.File]::Move($source, $target) }
        else { [IO.File]::Replace($source, $target, $backup) }
        try {
            [IO.File]::Replace($updated, (Join-Path $path 'manifest.json'), (Join-Path $work 'old.json'))
        } catch {
            if ($shared) { [IO.File]::Move($target, $source) }
            else {
                $preserve = $true
                [IO.File]::Replace($backup, $target, $source)
                $preserve = $false
            }
            throw
        }
        Write-Host 'X3 battle music $22 refreshed with its stage instrument bank.'
    } finally {
        if ($preserve) { Write-Warning "Could not restore previous X3 audio. Backup retained at $work" }
        else { Remove-Item -LiteralPath $work -Recurse -Force }
    }
}
function Capture($rom, $catalog, $path, $seconds, $ids, $banks, $music) {
    $manifestPath = Join-Path $path 'manifest.json'
    if (Test-Path -LiteralPath $manifestPath) {
        if (!$Resume) { throw "Batch already exists: $path" }
        $manifest = Read-Manifest $manifestPath
        $profile = if ($music) { 'canonical-music-v1' } else { 'canonical-apu-v1' }
        if ($manifest.schema -ne 3 -or $manifest.captureProfile -ne $profile -or $manifest.format -ne $Format -or
            $manifest.romSha1 -ne $catalog.RomSha1 -or $manifest.coreSha256 -ne $coreHash -or $manifest.seconds -ne $seconds -or
            ($manifest.extraBanks -join ',') -ne ($banks -join ',') -or
            (($manifest.entries | ForEach-Object { $_.id }) -join ',') -ne ($ids -join ',')) {
            throw "Resume settings differ: $path"
        }
        foreach ($entry in $manifest.entries) {
            if ($entry.file) {
                $file = Join-Path $path $entry.file
                if (!(Test-Path -LiteralPath $file) -or (Get-FileHash -LiteralPath $file -Algorithm SHA256).Hash -ne $entry.sha256) {
                    throw "Missing or altered capture: $file"
                }
            }
        }
        if ($music -and $catalog.Game -eq 'x3' -and $ids -contains 0x22) {
            $track = $manifest.entries | Where-Object { $_.id -eq 0x22 }
            $song = $catalog.Songs | Where-Object { $_.Id -eq 0x22 }
            $expected = (@(0x51) + $song.Banks) -join ','
            if ($null -eq $track.captureBanks) {
                Update-X3BattleMusic $rom $catalog $path $seconds $manifest $track $expected
                return
            }
            if (($track.captureBanks -join ',') -ne $expected) { throw "X3 battle capture banks differ: $path" }
        }
        Write-Json $manifestPath $manifest
        return
    }
    $arguments = @($extractor, '--rom', $rom, '--core', $Core, '--output', $path, '--seconds', "$seconds", '--ids', ($ids -join ','), '--format', $Format, '--mp3-quality', "$Mp3Quality")
    if ($Ffmpeg) { $arguments += @('--ffmpeg', $Ffmpeg) }
    if (!$music) { $arguments += @('--clip-store', (Join-Path (Split-Path $path -Parent) 'Clips')) }
    if ($music) { $arguments += '--music' }
    if ($banks.Count) { $arguments += @('--banks', ($banks -join ',')) }
    & dotnet @arguments
    if ($LASTEXITCODE -ne 0) { throw "Extraction failed: $path" }
    Write-Json $manifestPath (Read-Manifest $manifestPath)
}
$games = @(@('X1',$X1Rom), @('X2',$X2Rom), @('X3',$X3Rom))
foreach ($game in $games) {
    $name, $rom = $game
    if ($OnlyGame -and $name -ne $OnlyGame) { continue }
    $rom = [IO.Path]::GetFullPath($rom)
    $catalogText = & dotnet $extractor --rom $rom --catalog
    if ($LASTEXITCODE -ne 0) { throw "Catalog failed: $name" }
    $catalog = $catalogText -join "`n" | ConvertFrom-Json
    if ($catalog.Game -ne $name.ToLowerInvariant()) { throw "Wrong source ROM for $name" }
    $gamePath = Join-Path $Output $name
    if ($MetadataOnly) {
        # This path must never change the identity or shape of an existing capture.
        $oldCatalog = Get-Content -LiteralPath (Join-Path $gamePath 'source-catalog.json') -Raw | ConvertFrom-Json
        $oldContexts = $oldCatalog.EffectContexts | Select-Object Name,Banks,Ids | ConvertTo-Json -Depth 10 -Compress
        $newContexts = $catalog.EffectContexts | Select-Object Name,Banks,Ids | ConvertTo-Json -Depth 10 -Compress
        if ($oldCatalog.Game -ne $catalog.Game -or $oldCatalog.RomSha1 -ne $catalog.RomSha1 -or
            $oldContexts -ne $newContexts -or
            ($oldCatalog.Songs | Select-Object Id,Sequence,Banks | ConvertTo-Json -Depth 10 -Compress) -ne
            ($catalog.Songs | Select-Object Id,Sequence,Banks | ConvertTo-Json -Depth 10 -Compress)) {
            throw "Metadata-only update would change the capture's ROM, presets or canonical contexts: $name"
        }
        foreach ($context in $catalog.EffectContexts) {
            if (!(Test-Path -LiteralPath (Join-Path $gamePath ('Sfx\' + $context.Name + '\manifest.json')) -PathType Leaf)) {
                throw "Missing canonical context manifest: $name $($context.Name)"
            }
        }
        Write-Json (Join-Path $gamePath 'source-catalog.json') $catalog
        Write-ContextAliases $gamePath $catalog
        Write-Host "$name context metadata refreshed; audio captures unchanged."
        continue
    }
    [IO.Directory]::CreateDirectory($gamePath) | Out-Null
    Write-Json (Join-Path $gamePath 'source-catalog.json') $catalog
    $musicPath = Join-Path $gamePath 'Music'
    Capture $rom $catalog $musicPath $MusicSeconds @($catalog.Songs | ForEach-Object { $_.Id }) @() $true
    $musicManifestPath = Join-Path $musicPath 'manifest.json'
    $musicManifest = Read-Manifest $musicManifestPath
    $musicFiles = @{}
    foreach ($entry in $musicManifest.entries) {
        if (!$entry.file) { continue }
        if ($musicFiles.ContainsKey($entry.sha256)) {
            $canonical = $musicFiles[$entry.sha256]
            if ($entry.file -ne $canonical) {
                Remove-Item -LiteralPath (Join-Path $musicPath $entry.file)
                $entry.file = $canonical
            }
        } else { $musicFiles[$entry.sha256] = $entry.file }
    }
    Write-Json $musicManifestPath $musicManifest
    $clips = Join-Path $gamePath 'Sfx\Clips'
    [IO.Directory]::CreateDirectory($clips) | Out-Null
    foreach ($context in $catalog.EffectContexts) {
        $contextPath = Join-Path $gamePath ('Sfx\' + $context.Name)
        Capture $rom $catalog $contextPath $EffectSeconds @($context.Ids) @($context.Banks) $false
        $manifestPath = Join-Path $contextPath 'manifest.json'
        $manifest = Read-Manifest $manifestPath
        foreach ($entry in $manifest.entries) {
            if (!$entry.file -or $entry.file.StartsWith('../Clips/')) { continue }
            $source = Join-Path $contextPath $entry.file
            $clipName = $entry.sha256.ToLowerInvariant() + '.wav'
            $destination = Join-Path $clips $clipName
            if (Test-Path -LiteralPath $destination) {
                if ((Get-FileHash -LiteralPath $destination -Algorithm SHA256).Hash -ne $entry.sha256) { throw 'Clip hash collision or corruption.' }
                # Only this just-verified duplicate file is removed. No recursive cleanup.
                Remove-Item -LiteralPath $source
            } else { Move-Item -LiteralPath $source -Destination $destination }
            $entry.file = '../Clips/' + $clipName
        }
        Write-Json $manifestPath $manifest
        Write-Host "$name $($context.Name): captured and deduplicated."
    }
    # Equal native bank sets share recordings, while every preset name stays usable.
    # Publish only after the canonical context manifests have been completed.
    Write-ContextAliases $gamePath $catalog
    Write-Host "$name complete."
}
if ($MetadataOnly) { return }

# Naming is a post-processing operation: content hashes and native IDs remain stable.
if (!$NameMap) {
    $nativeSource = [IO.Path]::GetFullPath((Join-Path $repo 'XSharp\Assets\Sounds\Native'))
    $NameMap = if ($Output.TrimEnd('\') -eq $nativeSource.TrimEnd('\')) {
        Join-Path $repo 'docs\native-audio-renames.json'
    } else { Join-Path $Output 'sound-renames.json' }
}
& dotnet $extractor --name-assets $Output --name-map $NameMap
if ($LASTEXITCODE -ne 0) { throw "Native audio semantic naming failed." }
