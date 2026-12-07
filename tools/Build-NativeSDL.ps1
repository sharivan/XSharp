param(
    [ValidateSet('x64', 'x86', 'arm64')][string]$Architecture = 'x64',
    [string]$OutputDirectory = (Join-Path $PSScriptRoot '../XSharpSDL/native'),
    [string]$CacheDirectory = (Join-Path $env:LOCALAPPDATA 'XSharp/BuildCache/SDL-2.32.10')
)
$ErrorActionPreference = 'Stop'
$revision = 'release-2.32.10'
$expectedHash = '7A3C207B8509EDC487D658DF357AD764CD852D68FE248D307B25C0741D52FDF0'
$patchVersion = 'xsharp-dxgi-adapter-v1'
$destination = Join-Path ([IO.Path]::GetFullPath($OutputDirectory)) "win-$Architecture"
$receipt = Join-Path $destination 'build.json'
if ((Test-Path -LiteralPath $receipt) -and (Test-Path -LiteralPath (Join-Path $destination 'SDL2.dll')) -and
    (Test-Path -LiteralPath (Join-Path $destination 'SDL2-LICENSE.txt'))) {
    $prior = Get-Content -LiteralPath $receipt -Raw | ConvertFrom-Json
    if ($prior.sourceSha256 -eq $expectedHash -and $prior.patch -eq $patchVersion -and $prior.architecture -eq $Architecture -and
        $prior.binarySha256 -eq (Get-FileHash -LiteralPath (Join-Path $destination 'SDL2.dll') -Algorithm SHA256).Hash) {
        Write-Output "Using cached SDL2 $revision / $Architecture ($patchVersion)."
        exit 0
    }
}
New-Item -ItemType Directory -Force $CacheDirectory, $destination | Out-Null
$archive = Join-Path $CacheDirectory "$revision.zip"
if (-not (Test-Path -LiteralPath $archive)) {
    Invoke-WebRequest "https://github.com/libsdl-org/SDL/archive/refs/tags/$revision.zip" -OutFile $archive
}
if ((Get-FileHash -LiteralPath $archive -Algorithm SHA256).Hash -ne $expectedHash) { throw 'SDL source archive hash mismatch.' }
$source = Join-Path $CacheDirectory "SDL-$revision"
if (-not (Test-Path -LiteralPath (Join-Path $source 'CMakeLists.txt'))) { Expand-Archive -LiteralPath $archive -DestinationPath $CacheDirectory -Force }
$nativeSource = Join-Path $source 'src/render/direct3d11/SDL_render_d3d11.c'
$text = [IO.File]::ReadAllText($nativeSource)
$old = 'result = IDXGIFactory2_EnumAdapters(data->dxgiFactory, 0, &data->dxgiAdapter);'
$replacement = @'
/* XSharp: the managed host resolves a physical DXGI adapter at startup.
       Keep upstream's index-zero default when no preference was supplied. */
    const char *xsharpAdapter = SDL_GetHint("XSHARP_D3D11_ADAPTER");
    const int xsharpAdapterIndex = xsharpAdapter ? SDL_atoi(xsharpAdapter) : 0;
    result = IDXGIFactory2_EnumAdapters(data->dxgiFactory, xsharpAdapterIndex, &data->dxgiAdapter);
    if (SUCCEEDED(result)) {
        SDL_SetHint("XSHARP_D3D11_ADAPTER_ACTIVE", xsharpAdapter ? xsharpAdapter : "0");
    }
'@
if ($text.Contains($old)) { [IO.File]::WriteAllText($nativeSource, $text.Replace($old, $replacement), [Text.UTF8Encoding]::new($false)) }
elseif (-not $text.Contains($replacement)) { throw 'Unexpected SDL adapter-selection source; refusing an unreviewed patch.' }
$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
$installation = (& $vswhere -latest -products '*' -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -format json | ConvertFrom-Json)[0]
if (-not $installation) { throw 'A Visual Studio C++ toolchain and Windows SDK are required to build native SDL.' }
$cmake = Join-Path $installation.installationPath 'Common7/IDE/CommonExtensions/Microsoft/CMake/CMake/bin/cmake.exe'
if (-not (Test-Path -LiteralPath $cmake)) { $cmake = (Get-Command cmake -ErrorAction Stop).Source }
$major = ([version]$installation.installationVersion).Major
$generator = switch ($major) { 18 { 'Visual Studio 18 2026' } 17 { 'Visual Studio 17 2022' } 16 { 'Visual Studio 16 2019' } default { throw "Unsupported Visual Studio version $major." } }
$platform = @{x64='x64';x86='Win32';arm64='ARM64'}[$Architecture]
$build = Join-Path $CacheDirectory "build-$Architecture-$patchVersion"
& $cmake -S $source -B $build -G $generator -A $platform -DSDL_SHARED=ON -DSDL_STATIC=OFF -DSDL_TEST=OFF -DSDL_TESTS=OFF -DSDL2_DISABLE_INSTALL=ON '-DCMAKE_POLICY_VERSION_MINIMUM=3.5' -DCMAKE_MSVC_RUNTIME_LIBRARY=MultiThreaded
if ($LASTEXITCODE -ne 0) { throw 'Native SDL configure failed.' }
& $cmake --build $build --config Release --target SDL2 --parallel 4
if ($LASTEXITCODE -ne 0) { throw 'Native SDL build failed.' }
Copy-Item -LiteralPath (Join-Path $build 'Release/SDL2.dll') -Destination (Join-Path $destination 'SDL2.dll') -Force
Copy-Item -LiteralPath (Join-Path $source 'LICENSE.txt') -Destination (Join-Path $destination 'SDL2-LICENSE.txt') -Force
[ordered]@{sourceRevision=$revision;sourceSha256=$expectedHash;patch=$patchVersion;architecture=$Architecture;
    binarySha256=(Get-FileHash -LiteralPath (Join-Path $destination 'SDL2.dll') -Algorithm SHA256).Hash;
    sourceUrl="https://github.com/libsdl-org/SDL/archive/refs/tags/$revision.zip"} |
    ConvertTo-Json | Set-Content -LiteralPath $receipt -Encoding utf8NoBOM
Write-Output "Built SDL2 with explicit DXGI adapter selection: $destination"
