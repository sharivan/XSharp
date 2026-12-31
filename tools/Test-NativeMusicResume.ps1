# Exercise the importer without a ROM, an emulator, a codec or any recorded audio.
param([string]$Importer = (Join-Path $PSScriptRoot "Import-NativeAudio.ps1"))
$ErrorActionPreference = 'Stop'
$root = Join-Path ([IO.Path]::GetTempPath()) ("x3-resume-" + [guid]::NewGuid().ToString("N"))
$music = Join-Path $root "X3/Music"
$manifest = Join-Path $music 'manifest.json'
$mock = @{ mode = 'ok'; calls = 0 }
function Save-TestManifest($path, $data) {
    [IO.File]::WriteAllText($path, ($data | ConvertTo-Json -Depth 12))
}
function New-TestEntry($directory, $id, $value) {
    $name = 'x3-music-{0:X2}.wav' -f $id
    $file = Join-Path $directory $name
    [IO.File]::WriteAllText($file, $value)
    return @{ id = $id; file = $name; sha256 = (Get-FileHash -LiteralPath $file).Hash }
}
try {
    [IO.Directory]::CreateDirectory($music) | Out-Null
    [IO.Directory]::CreateDirectory((Join-Path $root 'X3/Sfx')) | Out-Null
    $coreFile = Join-Path $root 'dummy-core'
    [IO.File]::WriteAllText($coreFile, 'core marker')
    $settings = @{
        schema=3; game='x3'; captureProfile='canonical-music-v1'; format='wav'
        romSha1='fixture'; coreSha256=(Get-FileHash -LiteralPath $coreFile).Hash
        extraBanks=@(); seconds=1800; canonicalStateSha256='fixed'; loopPolicy='intro-and-one-native-control-flow-cycle'
    }
    $base = $settings.Clone()
    $base.entries = @((New-TestEntry $music 23 'stage'),(New-TestEntry $music 34 'old'))
    Save-TestManifest $manifest $base

    function dotnet {
        Set-Variable -Name LASTEXITCODE -Scope 1 -Value 0
        if ($args -contains '--catalog') {
            return '{"Game":"x3","RomSha1":"fixture","EffectContexts":[],"Songs":[{"Id":23},{"Id":34,"Banks":[78,79,80,82]}]}'
        }
        if ($args -contains '--name-assets') { return }
        if ($args -notcontains '--music' -or $args[[array]::IndexOf($args,'--ids')+1] -ne '34') {
            throw 'Importer requested more than the affected track.'
        }
        $mock.calls++
        $where = $args[[array]::IndexOf($args,'--output')+1]
        [IO.Directory]::CreateDirectory($where) | Out-Null
        $updated = New-TestEntry $where 34 'corrected'
        $updated.captureBanks = @(81,78,79,80,82)
        if ($mock.mode -eq 'corrupt') { $updated.sha256 = 'incorrect' }
        $batch = $settings.Clone()
        $batch.entries = @($updated)
        Save-TestManifest (Join-Path $where 'manifest.json') $batch
    }

    $parameters = @{
        X1Rom=$coreFile; X2Rom=$coreFile; X3Rom=$coreFile; Core=$coreFile; Resume=$true
        Output=$root; NoBuild=$true; OnlyGame='X3'; Format='wav'; ExtractorAssembly=$coreFile
    }
    $mock.mode = 'corrupt'
    $failure = $null
    try { & $Importer @parameters } catch { $failure = $_ }
    if (!$failure -or $mock.calls -ne 1) { throw 'A bad replacement must fail before publication.' }
    if ([IO.File]::ReadAllText((Join-Path $music 'x3-music-22.wav')) -ne 'old') { throw 'Lost old track.' }
    $mock.mode = 'ok'
    & $Importer @parameters
    & $Importer @parameters
    $result = [IO.File]::ReadAllText($manifest) | ConvertFrom-Json
    if ($mock.calls -ne 2 -or $result.entries.Count -ne 2 -or
        ($result.entries[1].captureBanks -join ',') -ne '81,78,79,80,82' -or
        [IO.File]::ReadAllText((Join-Path $music $result.entries[1].file)) -ne 'corrected' -or
        [IO.File]::ReadAllText((Join-Path $music $result.entries[0].file)) -ne 'stage') {
        throw 'Wrong resume result.'
    }
    # An old deduplicated file may have more than one owner.
    $base.entries[1].sha256 = $base.entries[0].sha256
    $base.entries[1].file = $base.entries[0].file
    Save-TestManifest $manifest $base
    & $Importer @parameters
    $result = [IO.File]::ReadAllText($manifest) | ConvertFrom-Json
    if ($mock.calls -ne 3 -or $result.entries[0].file -eq $result.entries[1].file -or
        [IO.File]::ReadAllText((Join-Path $music $result.entries[0].file)) -ne 'stage' -or
        [IO.File]::ReadAllText((Join-Path $music $result.entries[1].file)) -ne 'corrected') {
        throw 'A shared audio file was replaced.'
    }
    Write-Host 'Stale X3 capture, failed replacement, selective update, repeated resume and shared files passed.'
} finally {
    if (Test-Path -LiteralPath $root) { Remove-Item -LiteralPath $root -Force -Recurse }
}
