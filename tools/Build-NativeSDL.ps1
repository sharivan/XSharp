param(
    [ValidateSet('x64', 'x86', 'arm64')][string]$Architecture = 'x64',
    [string]$OutputDirectory = (Join-Path $PSScriptRoot '../XSharpSDL/native'),
    [string]$CacheDirectory = (Join-Path $env:LOCALAPPDATA 'XSharp/BuildCache/SDL-2.32.10')
)
$ErrorActionPreference = 'Stop'
# Windows PowerShell5.1 is sufficient for builds launched from Visual Studio.
if ($PSVersionTable.PSVersion.Major -lt 6) {
    # A parent PowerShell7 process may have supplied its incompatible module path.
    $env:PSModulePath = (Join-Path $PSHOME 'Modules') + [IO.Path]::PathSeparator + $env:PSModulePath
    [Net.ServicePointManager]::SecurityProtocol = [Net.ServicePointManager]::SecurityProtocol -bor [Net.SecurityProtocolType]::Tls12
}
$revision = 'release-2.32.10'
$expectedHash = '7A3C207B8509EDC487D658DF357AD764CD852D68FE248D307B25C0741D52FDF0'
$patchVersion = 'xsharp-color-lut-v2'
$patchSourceFingerprint = (@('NativeSDL.Patch.ps1', 'NativeSDL.ColorLookup.ps1', 'native/ColorLookup.hlsl') |
    ForEach-Object { (Get-FileHash -LiteralPath (Join-Path $PSScriptRoot $_) -Algorithm SHA256).Hash }) -join ':'
$destination = Join-Path ([IO.Path]::GetFullPath($OutputDirectory)) "win-$Architecture"
$receipt = Join-Path $destination 'build.json'
if ((Test-Path -LiteralPath $receipt) -and (Test-Path -LiteralPath (Join-Path $destination 'SDL2.dll')) -and
    (Test-Path -LiteralPath (Join-Path $destination 'SDL2-LICENSE.txt'))) {
    $prior = Get-Content -LiteralPath $receipt -Raw | ConvertFrom-Json
    if ($prior.sourceSha256 -eq $expectedHash -and $prior.patch -eq $patchVersion -and $prior.patchSourceFingerprint -eq $patchSourceFingerprint -and $prior.architecture -eq $Architecture -and
        $prior.binarySha256 -eq (Get-FileHash -LiteralPath (Join-Path $destination 'SDL2.dll') -Algorithm SHA256).Hash) {
        Write-Output "Using cached SDL2 $revision / $Architecture ($patchVersion)."
        exit 0
    }
}
New-Item -ItemType Directory -Force $CacheDirectory, $destination | Out-Null
$archive = Join-Path $CacheDirectory "$revision.zip"
if (-not (Test-Path -LiteralPath $archive)) {
    Invoke-WebRequest "https://github.com/libsdl-org/SDL/archive/refs/tags/$revision.zip" -UseBasicParsing -OutFile $archive
}
if ((Get-FileHash -LiteralPath $archive -Algorithm SHA256).Hash -ne $expectedHash) { throw 'SDL source archive hash mismatch.' }
$source = Join-Path $CacheDirectory "SDL-$revision"
if (-not (Test-Path -LiteralPath (Join-Path $source 'CMakeLists.txt'))) { Expand-Archive -LiteralPath $archive -DestinationPath $CacheDirectory -Force }
$nativeSource = Join-Path $source 'src/render/direct3d11/SDL_render_d3d11.c'
. (Join-Path $PSScriptRoot 'NativeSDL.Patch.ps1')
Set-XSharpSdlAdapterSource -Path $nativeSource
. (Join-Path $PSScriptRoot 'NativeSDL.ColorLookup.ps1')
Set-XSharpSdlColorLookupSource -Source $source
$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
$installation = (& $vswhere -latest -products '*' -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -format json | ConvertFrom-Json)[0]
if (-not $installation) { throw 'A Visual Studio C++ toolchain and Windows SDK are required to build native SDL.' }
$cmake = Join-Path $installation.installationPath 'Common7/IDE/CommonExtensions/Microsoft/CMake/CMake/bin/cmake.exe'
if (-not (Test-Path -LiteralPath $cmake)) { $cmake = (Get-Command cmake -ErrorAction Stop).Source }
$major = ([version]$installation.installationVersion).Major
$generator = switch ($major) { 18 { 'Visual Studio 18 2026' } 17 { 'Visual Studio 17 2022' } 16 { 'Visual Studio 16 2019' } default { throw "Unsupported Visual Studio version $major." } }
$platform = @{x64='x64';x86='Win32';arm64='ARM64'}[$Architecture]
$build = Join-Path $CacheDirectory "build-$Architecture-$patchVersion"
# Compile the checked-in HLSL into an embedded native header. No shader compiler
# or first-use compilation is needed by the distributed executable.
$sdkRoot = Join-Path ${env:ProgramFiles(x86)} 'Windows Kits/10/bin'
$fxc = Get-ChildItem -LiteralPath $sdkRoot -Directory | Sort-Object Name -Descending |
    ForEach-Object { Join-Path $_.FullName 'x64/fxc.exe' } | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
if (-not $fxc) { throw 'The Windows SDK HLSL compiler (fxc.exe) is required to build native SDL.' }
& $fxc /nologo /T ps_4_0_level_9_1 /E main /Vn XSharp_ColorLookup /Fh (Join-Path $source 'src/render/direct3d11/XSharp_ColorLookup.h') (Join-Path $PSScriptRoot 'native/ColorLookup.hlsl')
if ($LASTEXITCODE -ne 0) { throw 'Native SDL color lookup shader compilation failed.' }
& $cmake -S $source -B $build -G $generator -A $platform -DSDL_SHARED=ON -DSDL_STATIC=OFF -DSDL_TEST=OFF -DSDL_TESTS=OFF -DSDL2_DISABLE_INSTALL=ON '-DCMAKE_POLICY_VERSION_MINIMUM=3.5' -DCMAKE_MSVC_RUNTIME_LIBRARY=MultiThreaded
if ($LASTEXITCODE -ne 0) { throw 'Native SDL configure failed.' }
& $cmake --build $build --config Release --target SDL2 --parallel 4
if ($LASTEXITCODE -ne 0) { throw 'Native SDL build failed.' }
Copy-Item -LiteralPath (Join-Path $build 'Release/SDL2.dll') -Destination (Join-Path $destination 'SDL2.dll') -Force
Copy-Item -LiteralPath (Join-Path $source 'LICENSE.txt') -Destination (Join-Path $destination 'SDL2-LICENSE.txt') -Force
$metadata = [ordered]@{sourceRevision=$revision;sourceSha256=$expectedHash;patch=$patchVersion;architecture=$Architecture;
    patchSourceFingerprint=$patchSourceFingerprint;
    binarySha256=(Get-FileHash -LiteralPath (Join-Path $destination 'SDL2.dll') -Algorithm SHA256).Hash;
    sourceUrl="https://github.com/libsdl-org/SDL/archive/refs/tags/$revision.zip"} |
    ConvertTo-Json
[IO.File]::WriteAllText($receipt, $metadata + [Environment]::NewLine, [Text.UTF8Encoding]::new($false))
Write-Output "Built SDL2 with explicit DXGI adapter selection: $destination"
