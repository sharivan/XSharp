param(
    [ValidateSet('X1','X2','X3')][string]$Game = 'X3',
    [string]$Rom,
    [string]$NativeRoot,
    [string]$Core = "$env:LOCALAPPDATA\XSharp\AudioExtractor\core\snes9x_libretro.dll",
    [string]$Ffmpeg,
    [string]$ExtractorAssembly,
    [string]$NameMap
)
$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot -Parent
if (!$Rom) { $Rom = Join-Path $repo $(switch ($Game) { X1 { 'XSharp\Assets\ROMs\ShittyDash.mmx' } X2 { 'XSharp\Assets\ROMs\BestGame.mmx' } X3 { 'XSharp\Assets\ROMs\ZeroIsJegue.mmx' } }) }
$command = if ($Game -eq 'X1') { 174 } else { 91 }
if (!$NativeRoot) { $NativeRoot = Join-Path $repo 'XSharp\Assets\Sounds\Native' }
$NativeRoot = [IO.Path]::GetFullPath($NativeRoot)
if (!$NameMap) {
    $defaultRoot = [IO.Path]::GetFullPath((Join-Path $repo 'XSharp\Assets\Sounds\Native'))
    $NameMap = if ($NativeRoot.TrimEnd('\') -eq $defaultRoot.TrimEnd('\')) { Join-Path $repo 'docs\native-audio-renames.json' } else { Join-Path $NativeRoot 'sound-renames.json' }
}
if (!$Ffmpeg) { $Ffmpeg = (Get-ChildItem -LiteralPath "$env:LOCALAPPDATA\XSharp\AudioExtractor\ffmpeg" -Recurse -Filter ffmpeg.exe | Select-Object -First 1).FullName }
if (!$ExtractorAssembly) {
    & dotnet build (Join-Path $repo 'AudioExtractor') -c Release --nologo -v quiet
    if ($LASTEXITCODE) { throw 'AudioExtractor build failed.' }
    $ExtractorAssembly = Join-Path $repo 'AudioExtractor\bin\Release\net9.0\XSharp.Tools.Audio.dll'
}
$sfx = Join-Path $NativeRoot "$Game\Sfx"
$clips = [IO.Path]::GetFullPath((Join-Path $sfx 'Clips'))
$common = Join-Path $sfx 'Common\manifest.json'
$oldManifest = Get-Content -LiteralPath $common -Raw | ConvertFrom-Json
$oldEntry = @($oldManifest.entries | Where-Object id -eq $command)
if ($oldEntry.Count -ne 1 -or !$oldEntry[0].file) { throw "Expected one audible $Game common command $command." }
$oldEntry = $oldEntry[0]
function Resolve-Clip($manifest, $relative) {
    $path = [IO.Path]::GetFullPath((Join-Path (Split-Path $manifest -Parent) $relative))
    if (!$path.StartsWith($clips + [IO.Path]::DirectorySeparatorChar, [StringComparison]::OrdinalIgnoreCase)) {
        throw "Clip escapes the intended shared directory: $path"
    }
    return $path
}
$oldClip = Resolve-Clip $common $oldEntry.file
if ((Get-FileHash -LiteralPath $oldClip -Algorithm SHA256).Hash -ne $oldEntry.sha256) { throw 'Old capsule clip hash differs.' }
$temporary = Join-Path ([IO.Path]::GetTempPath()) ('xsharp-capsule-loop-' + [guid]::NewGuid().ToString('N'))
$format = [IO.Path]::GetExtension($oldClip).TrimStart('.')
try {
    & dotnet $ExtractorAssembly --rom $Rom --core $Core --output $temporary --ids $command --seconds 20 --format $format --ffmpeg $Ffmpeg --clip-store $clips
    if ($LASTEXITCODE) { throw 'Capsule theme extraction failed.' }
    $capturePath = Join-Path $temporary 'manifest.json'
    $capture = Get-Content -LiteralPath $capturePath -Raw | ConvertFrom-Json
    $entry = $capture.entries[0]
    if ($capture.romSha1 -ne $oldManifest.romSha1 -or $capture.coreSha256 -ne $oldManifest.coreSha256 -or
        $entry.loop.periodTicks -ne $(if ($Game -eq 'X2') { 768 } else { 1536 }) -or
        $entry.loop.introTicks -ne $(switch ($Game) { X1 { 0 } X2 { 8 } X3 { 24 } }) -or
        $entry.end -ne 'native-sequence-loop') { throw 'Unexpected capsule sequence provenance or loop.' }
    $newClip = Resolve-Clip $capturePath $entry.file
    if ((Get-FileHash -LiteralPath $newClip -Algorithm SHA256).Hash -ne $entry.sha256) { throw 'New capsule clip hash differs.' }
    $entry.file = '../Clips/' + [IO.Path]::GetFileName($newClip)
    $utf8 = [Text.UTF8Encoding]::new($false)
    $updates = @()
    # Publish Common last. An interrupted run can resume using its old identity.
    $paths = @(Get-ChildItem -LiteralPath $sfx -Filter manifest.json -Recurse | Where-Object FullName -ne $common | ForEach-Object FullName) + @($common)
    foreach ($path in $paths) {
        $manifest = Get-Content -LiteralPath $path -Raw | ConvertFrom-Json
        for ($i = 0; $i -lt $manifest.entries.Count; $i++) {
            $target = $manifest.entries[$i]
            if ($target.id -ne $command -or $target.sha256 -ne $oldEntry.sha256) { continue }
            if ($manifest.romSha1 -ne $capture.romSha1 -or $manifest.coreSha256 -ne $capture.coreSha256) { throw "Source mismatch: $path" }
            if ((Get-FileHash -LiteralPath (Resolve-Clip $path $target.file) -Algorithm SHA256).Hash -ne $oldEntry.sha256) { throw 'Aliased clip changed.' }
            $manifest.entries[$i] = $entry
            $updates += [pscustomobject]@{ Path = $path; Text = ($manifest | ConvertTo-Json -Depth 40) }
        }
    }
    foreach ($update in $updates) { [IO.File]::WriteAllText($update.Path, $update.Text, $utf8) }
    $referenced = @(Get-ChildItem -LiteralPath $sfx -Filter manifest.json -Recurse | ForEach-Object {
        $path = $_.FullName
        (Get-Content -LiteralPath $path -Raw | ConvertFrom-Json).entries | Where-Object file | ForEach-Object { Resolve-Clip $path $_.file }
    })
    if ($oldClip -ne $newClip -and $oldClip -notin $referenced) {
        # Exact files only; Resolve-Clip above verified their absolute directory.
        Remove-Item -LiteralPath $oldClip
        if (Test-Path -LiteralPath ($oldClip + '.clip.json')) { Remove-Item -LiteralPath ($oldClip + '.clip.json') }
    }
    & dotnet $ExtractorAssembly --name-assets $NativeRoot --name-map $NameMap
    if ($LASTEXITCODE) { throw 'Native audio naming failed.' }
    Write-Output "Updated $($updates.Count) capsule theme contexts: $($entry.audioFrames) frames, loop $($entry.loop.startFrame)..$($entry.loop.endFrameExclusive)."
} finally {
    # Only generated files directly inside this unique capture directory.
    if (Test-Path -LiteralPath $temporary) {
        Get-ChildItem -LiteralPath $temporary -File | Remove-Item
        [IO.Directory]::Delete($temporary)
    }
}
