param([string]$Root, [string]$Report, [ValidateSet('X1','X2','X3')][string]$OnlyGame)
$ErrorActionPreference = 'Stop'
if (!$Root) { $Root = Join-Path (Split-Path $PSScriptRoot -Parent) 'XSharp\Assets\Sounds\Native' }
$Root = [IO.Path]::GetFullPath($Root)
$checked = @{}
$reports = @()
foreach ($game in @('X1','X2','X3')) {
    if ($OnlyGame -and $game -ne $OnlyGame) { continue }
    $base = Join-Path $Root $game
    $catalog = Get-Content -LiteralPath (Join-Path $base 'source-catalog.json') -Raw | ConvertFrom-Json
    if ($catalog.Game -ne $game.ToLowerInvariant()) { throw "Source catalog mismatch: $game" }
    $music = [pscustomobject]@{Path='Music'; Ids=@($catalog.Songs | ForEach-Object {$_.Id}); Banks=@(); Kind='music'}
    $contexts = @($music) + @($catalog.EffectContexts | ForEach-Object {
        [pscustomobject]@{Path=('Sfx\'+$_.Name); Ids=@($_.Ids); Banks=@($_.Banks); Kind='sfx'}
    })
    $musicCount = 0; $effectReferences = 0; $silent = 0; $limited = 0; $references = @{}
    $canonicalState = $null
    $musicFiles = @{}
    $musicHashes = @{}
    $effectHashes = @{}
    foreach ($context in $contexts) {
        $directory = Join-Path $base $context.Path
        $manifest = Get-Content -LiteralPath (Join-Path $directory 'manifest.json') -Raw | ConvertFrom-Json
        $profile = if ($context.Kind -eq 'music') { 'native-music-bootstrap-v1' } else { 'canonical-apu-v1' }
        if ($manifest.schema -ne 2 -or $manifest.captureProfile -ne $profile -or
            $manifest.romSha1 -ne $catalog.RomSha1 -or $manifest.kind -ne $context.Kind -or
            ($manifest.extraBanks -join ',') -ne ($context.Banks -join ',') -or
            (($manifest.entries | ForEach-Object {$_.id}) -join ',') -ne ($context.Ids -join ',')) {
            throw "Manifest/source mismatch: $directory"
        }
        if ($context.Kind -eq 'sfx') {
            if ($manifest.canonicalStateSha256 -notmatch '^[A-Fa-f0-9]{64}$') { throw "Missing canonical state: $directory" }
            if (!$canonicalState) { $canonicalState = $manifest.canonicalStateSha256 }
            if ($canonicalState -ne $manifest.canonicalStateSha256) { throw "Effect capture baseline drift: $directory" }
        }
        foreach ($entry in $manifest.entries) {
            if (!$entry.file) {
                if ($entry.end -ne 'no-audio' -or $entry.audioFrames -ne 0) { throw "Invalid silent entry: $directory" }
                $silent++; continue
            }
            $file = [IO.Path]::GetFullPath((Join-Path $directory $entry.file))
            if (!$file.StartsWith($base + [IO.Path]::DirectorySeparatorChar, [StringComparison]::OrdinalIgnoreCase)) { throw "Escaping asset path: $file" }
            if (!$checked.ContainsKey($file)) {
                $hash = (Get-FileHash -LiteralPath $file -Algorithm SHA256).Hash
                $reader = New-Object IO.BinaryReader([IO.File]::OpenRead($file))
                try {
                    $riff = [Text.Encoding]::ASCII.GetString($reader.ReadBytes(4))
                    $size = $reader.ReadUInt32()
                    $signature = [Text.Encoding]::ASCII.GetString($reader.ReadBytes(8))
                    $fmtSize = $reader.ReadUInt32(); $format = $reader.ReadUInt16(); $channels = $reader.ReadUInt16()
                    $rate = $reader.ReadUInt32(); $byteRate = $reader.ReadUInt32(); $align = $reader.ReadUInt16(); $bits = $reader.ReadUInt16()
                    $dataTag = [Text.Encoding]::ASCII.GetString($reader.ReadBytes(4)); $dataSize = $reader.ReadUInt32()
                    if ($riff -ne 'RIFF' -or $signature -ne 'WAVEfmt ' -or $fmtSize -ne 16 -or $format -ne 1 -or
                        $channels -ne 2 -or $bits -ne 16 -or $align -ne 4 -or $byteRate -ne $rate*4 -or
                        $dataTag -ne 'data' -or $dataSize%4 -ne 0 -or $size+8 -ne $reader.BaseStream.Length -or
                        $dataSize+44 -ne $reader.BaseStream.Length -or !$dataSize) { throw "Invalid PCM16 stereo WAV: $file" }
                    $checked[$file] = [pscustomobject]@{Hash=$hash; Frames=($dataSize/4); Rate=$rate; Bytes=$reader.BaseStream.Length}
                } finally { $reader.Dispose() }
            }
            $info = $checked[$file]
            if ($info.Hash -ne $entry.sha256 -or $info.Frames -ne $entry.audioFrames -or $info.Rate -ne $manifest.coreSampleRate) { throw "WAV/manifest mismatch: $file" }
            $references[$file] = $true
            if ($context.Kind -eq 'music') {
                $musicCount++
                if ($musicHashes.ContainsKey($entry.sha256) -and $musicHashes[$entry.sha256] -ne $file) {
                    throw "Identical music payload stored twice: $file"
                }
                $musicHashes[$entry.sha256] = $file
                $musicFiles[$file] = $true
            } else {
                $effectReferences++
                if ($effectHashes.ContainsKey($entry.sha256) -and $effectHashes[$entry.sha256] -ne $file) {
                    throw "Identical effect payload stored twice: $file"
                }
                $effectHashes[$entry.sha256] = $file
            }
            if ($entry.end -eq 'duration-limit') { $limited++ }
        }
    }
    $files = @(Get-ChildItem -LiteralPath $base -Recurse -Filter '*.wav')
    foreach ($file in $files) { if (!$references.ContainsKey($file.FullName)) { throw "Unreferenced audio: $($file.FullName)" } }
    $reports += [pscustomobject]@{
        game=$game; romSha1=$catalog.RomSha1; musicCandidates=$catalog.Songs.Count; musicFiles=$musicFiles.Count; musicReferences=$musicCount
        effectContexts=$catalog.EffectContexts.Count; effectReferences=$effectReferences; uniqueEffectFiles=($files.Count-$musicFiles.Count)
        silentEntries=$silent; durationLimitedEntries=$limited; wavFiles=$files.Count
        bytes=($files | Measure-Object Length -Sum).Sum; hashesAndWaveHeadersValid=$true
        captureProfile='canonical-apu-v1'; canonicalStateSha256=$canonicalState; canonicalBaselinesVerified=$true
    }
}
$result = [pscustomobject]@{schema=1; games=$reports; scope='All catalog entries accounted for; every WAV header, sample count, reference and SHA256 verified. Bounded captures do not imply loop detection or hardware parity.'}
if ($Report) {
    $utf8 = New-Object Text.UTF8Encoding($false)
    [IO.File]::WriteAllText([IO.Path]::GetFullPath($Report), ($result | ConvertTo-Json -Depth 10), $utf8)
}
$result | ConvertTo-Json -Depth 10
