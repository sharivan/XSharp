param()
$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot -Parent
$temporaryRoot = [IO.Path]::GetFullPath([IO.Path]::GetTempPath())
$testRoot = Join-Path $temporaryRoot ('XSharp-NativeAudioCopy-' + [Guid]::NewGuid().ToString('N'))
$testRoot = [IO.Path]::GetFullPath($testRoot)
if (!(($testRoot + [IO.Path]::DirectorySeparatorChar).StartsWith($temporaryRoot, [StringComparison]::OrdinalIgnoreCase))) {
    throw 'Unexpected temporary fixture path.'
}
try {
    $source = Join-Path $testRoot 'source'
    $nested = Join-Path $source 'X1/Music'
    New-Item -ItemType Directory -Path $nested -Force | Out-Null
    [IO.File]::WriteAllText((Join-Path $nested 'manifest.json'), '{"fixture":true}')
    [IO.File]::WriteAllBytes((Join-Path $nested 'synthetic.flac'), [byte[]](1, 2, 3, 4))
    $sfx = Join-Path $source 'X1/Sfx/Common'
    New-Item -ItemType Directory -Path $sfx -Force | Out-Null
    [IO.File]::WriteAllText((Join-Path $sfx 'manifest.json'), '{"fixture":true}')
    foreach ($project in @('XSharpDemo', 'XSharp.LevelSandbox')) {
        foreach ($mode in @('Output', 'Publish')) {
            $destination = Join-Path $testRoot "$project-$mode"
            $arguments = @('msbuild', (Join-Path $repo "$project/$project.csproj"), '-nologo', '-v:q',
                "-t:CopyXSharpNativeAudioTo$mode", "-p:XSharpNativeAudioRoot=$source", '-p:XSharpNativeMusicFormat=source')
            if ($mode -eq 'Output') { $arguments += "-p:TargetDir=$destination/" }
            else { $arguments += "-p:PublishDir=$destination/" }
            & dotnet @arguments
            if ($LASTEXITCODE -ne 0) { throw "$project $mode target failed." }
            foreach ($name in @('manifest.json', 'synthetic.flac')) {
                $original = Join-Path $nested $name
                $copied = Join-Path $destination "Assets/Sounds/Native/X1/Music/$name"
                if ($project -eq 'XSharpDemo') {
                    if (Test-Path -LiteralPath $copied) { throw "Unused Demo music was copied: $copied" }
                    continue
                }
                if (!(Test-Path -LiteralPath $copied) -or
                    (Get-FileHash -LiteralPath $original).Hash -ne (Get-FileHash -LiteralPath $copied).Hash) {
                    throw "Missing or changed host asset: $copied"
                }
            }
            $common = Join-Path $destination 'Assets/Sounds/Native/X1/Sfx/Common/manifest.json'
            if ($project -eq 'XSharpDemo') {
                if (Test-Path -LiteralPath $common) { throw "Duplicate Demo bank: $common" }
                continue
            }
            if (!(Test-Path -LiteralPath $common) -or
                (Get-FileHash -LiteralPath $common).Hash -ne
                (Get-FileHash -LiteralPath (Join-Path $sfx 'manifest.json')).Hash) {
                throw "Missing or changed host SFX metadata: $common"
            }
        }
    }
    # Query the real SDK's transitive copy list: native audio must not be
    # exported by the engine library to dependent libraries or tests.
    $copyItems = & dotnet msbuild (Join-Path $repo 'XSharp/XSharp.csproj') -nologo -v:q `
        -t:GetCopyToOutputDirectoryItems -getTargetResult:GetCopyToOutputDirectoryItems
    if ($LASTEXITCODE -ne 0) { throw 'Library copy-item query failed.' }
    if (($copyItems -join "`n") -match 'Sounds[\\/]+Native') {
        throw 'Native audio still propagates from the engine library.'
    }
    Write-Output 'Passed: only Sandbox copies loose SFX metadata and native music for build/publish; engine transitive items exclude native audio.'
}
finally {
    # This root was created by this invocation, under the validated temp root.
    if (Test-Path -LiteralPath $testRoot) {
        $resolved = (Resolve-Path -LiteralPath $testRoot).Path
        if ($resolved -ne $testRoot -or !(Split-Path $resolved -Leaf).StartsWith('XSharp-NativeAudioCopy-')) {
            throw 'Refusing to remove an unexpected fixture directory.'
        }
        if (Get-ChildItem -LiteralPath $resolved -Recurse -Force | Where-Object { $_.Attributes -band [IO.FileAttributes]::ReparsePoint }) {
            throw 'Refusing to traverse a fixture reparse point.'
        }
        Remove-Item -LiteralPath $resolved -Recurse -Force
    }
}
