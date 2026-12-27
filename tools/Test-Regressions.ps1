param(
    [string]$OutputDirectory = (Join-Path ([IO.Path]::GetTempPath()) ("XSharp-regressions/" + [DateTime]::UtcNow.ToString('yyyyMMdd-HHmmss-fff'))),
    [switch]$NoRestore,
    [ValidateNotNullOrEmpty()][string]$TestFilter,
    [ValidatePattern('^[a-zA-Z0-9_.-]+[.]Tests$')][string]$TestProject = 'XSharp.Tests'
)

$ErrorActionPreference = 'Stop'
$focused = $PSBoundParameters.ContainsKey('TestFilter')
if ($PSBoundParameters.ContainsKey('TestProject') -and -not $focused) {
    throw 'Use -TestFilter with -TestProject. Omit both for the full run.'
}
if ($focused -and [string]::IsNullOrWhiteSpace($TestFilter)) { throw 'Specify a non-empty test filter.' }
$repo = Split-Path $PSScriptRoot -Parent
$output = [IO.Path]::GetFullPath($OutputDirectory)
if (Test-Path -LiteralPath $output) { throw 'Choose a new regression output directory.' }
New-Item -ItemType Directory -Path $output -Force | Out-Null
$results = [Collections.Generic.List[object]]::new()
$saved = @{}
Push-Location $repo
try {
    # Existing explicit source paths take priority. Local native checks must not
    # silently lose their source coverage when the supported ROMs are available.
    foreach ($game in 'X1', 'X2', 'X3') {
        $key = "XSHARP_TEST_ROM_$game"
        $saved[$key] = [Environment]::GetEnvironmentVariable($key, 'Process')
        $name = @{ X1 = 'ShittyDash.mmx'; X2 = 'BestGame.mmx'; X3 = 'ZeroIsJegue.mmx' }[$game]
        $path = Join-Path $repo "XSharp/Assets/ROMs/$name"
        if (-not $saved[$key] -and (Test-Path -LiteralPath $path -PathType Leaf)) {
            [Environment]::SetEnvironmentVariable($key, $path, 'Process')
        }
    }
    # Exercise real files and the output device when locally available. Device
    # tests use zero volume/silent PCM. An explicit value of 0 opts out.
    $defaults = @{
        XSHARP_TEST_NATIVE_AUDIO = (Join-Path $repo 'XSharp/Assets/Sounds/Native')
        XSHARP_TEST_NATIVE_MP3_MANIFEST = (Join-Path $env:LOCALAPPDATA 'XSharp/Tests/NativeMp3/X1-regression-v1/manifest.json')
        XSHARP_TEST_NATIVE_AUDIO_REPORT = (Join-Path $output 'native-audio.json')
        XSHARP_TEST_AUDIO_DEVICE = '1'
    }
    foreach ($key in $defaults.Keys) {
        $saved[$key] = [Environment]::GetEnvironmentVariable($key, 'Process')
        if ($saved[$key]) { continue }
        $value = $defaults[$key]
        if ($key -in 'XSHARP_TEST_NATIVE_AUDIO', 'XSHARP_TEST_NATIVE_MP3_MANIFEST' -and -not (Test-Path -LiteralPath $value)) {
            $results.Add([pscustomobject]@{ name = $key; skipped = $true; reason = "External asset unavailable: $value" })
            Write-Warning "External coverage unavailable: $key ($value)"
            continue
        }
        [Environment]::SetEnvironmentVariable($key, $value, 'Process')
    }
    function Add-MovieSkip([string]$Name, [string]$Reason) {
        $results.Add([pscustomobject]@{ name = $Name; skipped = $true; reason = $Reason })
        Write-Warning "$Name skipped. $Reason"
    }
    function Test-MovieFixture([string]$Name, [string]$Path) {
        if (Test-Path -LiteralPath $Path -PathType Leaf) { return $true }
        Add-MovieSkip $Name "External movie not found: $Path"
        return $false
    }
    $movies = if ($env:XSHARP_TEST_MOVIES) { $env:XSHARP_TEST_MOVIES } else { Join-Path $env:ProgramFiles 'BizHawk/Movies' }
    # Resolve the shared corpus and individually usable fixtures before the
    # focused-test branch. Keep explicit selections and restore the caller's
    # environment in finally, including when a managed test fails.
    # The common folder can include other systems and XSharp replays.
    # Reserve the dedicated override for strict import of every file.
    $key = 'XSHARP_TEST_MOVIES'
    $saved[$key] = [Environment]::GetEnvironmentVariable($key, 'Process')
    if (-not $env:XSHARP_TEST_BIZHAWK_MOVIES) {
        if ((Test-Path -LiteralPath $movies -PathType Container) -and
            (Get-ChildItem -LiteralPath $movies -Filter '*.bk2' -File | Select-Object -First 1)) {
            [Environment]::SetEnvironmentVariable($key, $movies, 'Process')
        }
        else { Add-MovieSkip 'managed-bizhawk-corpus' "No BK2 files in $movies" }
    }
    $key = 'XSHARP_TEST_PENGUIN_BEGIN'
    $saved[$key] = [Environment]::GetEnvironmentVariable($key, 'Process')
    $penguinBegin = Join-Path $movies 'Penguin Stage (begin).bk2'
    if (-not $saved[$key] -and (Test-MovieFixture 'managed-penguin-begin' $penguinBegin)) {
        [Environment]::SetEnvironmentVariable($key, $penguinBegin, 'Process')
    }
    $key = 'XSHARP_TEST_X1_WALL_MOVIE'
    $saved[$key] = [Environment]::GetEnvironmentVariable($key, 'Process')
    if (-not $saved[$key]) {
        $wallFolder = if ($env:XSHARP_TEST_BIZHAWK_MOVIES) { $env:XSHARP_TEST_BIZHAWK_MOVIES } else { $movies }
        $wallMovie = Join-Path $wallFolder 'X Physics Collision Regresion in XSharp.bk2'
        if (Test-MovieFixture 'managed-x1-wall' $wallMovie) {
            [Environment]::SetEnvironmentVariable($key, $wallMovie, 'Process')
        }
    }
    function Set-CaptureDefault([string]$Key, [string]$Folder, [string[]]$Required) {
        $saved[$Key] = [Environment]::GetEnvironmentVariable($Key, 'Process')
        if ($saved[$Key]) { return }
        foreach ($file in $Required) {
            if (-not (Test-Path -LiteralPath (Join-Path $Folder $file) -PathType Leaf)) {
                Add-MovieSkip $Key "Incomplete capture in $Folder. Missing $file"
                return
            }
        }
        [Environment]::SetEnvironmentVariable($Key, $Folder, 'Process')
    }
    if ($env:XSHARP_TEST_X1_INTRO_VIDEO) {
        $paired = @('normal/frames.csv', 'stepped/frames.csv')
        Set-CaptureDefault 'XSHARP_TEST_X1_FALLING_FLOOR_VIDEO' (Join-Path $env:XSHARP_TEST_X1_INTRO_VIDEO '2') $paired
        Set-CaptureDefault 'XSHARP_TEST_X1_JAMMINGER_VIDEO' (Join-Path $env:XSHARP_TEST_X1_INTRO_VIDEO '3') $paired
    }
    if ($env:XSHARP_TEST_X2_CAPTURES) {
        $moth = foreach ($route in 'neons', 'burner') {
            "Moth Stage (begin with $route)/source.bk2"
            "Moth Stage (begin with $route)/scene-memory.bin"
        }
        Set-CaptureDefault 'XSHARP_TEST_X2_OPENINGS' $env:XSHARP_TEST_X2_CAPTURES $moth
    }
    if ($env:XSHARP_TEST_X3_CAPTURES) {
        Set-CaptureDefault 'XSHARP_TEST_X3_OPENING' (Join-Path $env:XSHARP_TEST_X3_CAPTURES 'Catfish Stage (begin)') @('source.bk2', 'scene-memory.bin')
    }
    $x3PaletteMovies = @('Catfish Stage (heart tank)', 'Catfish Stage (climbing to body armor)',
        'Catfish Stage (neons to heart tank)', 'Tornado Fang')
    # Managed tests read every file in their game's set whenever its variable is
    # defined. LevelSmoke can still use individual movies from a partial folder.
    $managedMovies = @{
        X2 = @('Basic Movements', 'Gator Capsule', 'Moth Stage (reaching the capsule)',
            'Moth Stage (capsule)', 'Moth Stage (slope jumps)')
        X3 = $x3PaletteMovies + 'Frost Shield'
    }
    $movieFolders = @{}
    foreach ($game in 'X2', 'X3') {
        $key = "XSHARP_TEST_${game}_MOVIES"
        $saved[$key] = [Environment]::GetEnvironmentVariable($key, 'Process')
        $folder = if ($saved[$key]) { $saved[$key] } else { $movies }
        if (-not (Test-Path -LiteralPath $folder -PathType Container)) {
            [Environment]::SetEnvironmentVariable($key, $null, 'Process')
            Add-MovieSkip "$game-movies" "$game movie directory unavailable: $folder"
            continue
        }
        $folder = (Resolve-Path -LiteralPath $folder).ProviderPath
        $movieFolders[$game] = $folder
        $missing = @(foreach ($movie in $managedMovies[$game]) {
            if (-not (Test-Path -LiteralPath (Join-Path $folder "$movie.bk2") -PathType Leaf)) { "$movie.bk2" }
        })
        if ($missing.Count) {
            [Environment]::SetEnvironmentVariable($key, $null, 'Process')
            Add-MovieSkip "$game-managed-movies" "$game managed tests use synthetic data. Missing movies in $folder are $($missing -join ', ')"
        }
        else {
            [Environment]::SetEnvironmentVariable($key, $folder, 'Process')
        }
    }
    function Invoke-RegressionPhase([string]$Name, [string]$Program, [string[]]$CommandArguments) {
        $log = Join-Path $output "$Name.log"
        Write-Host "Running $Name..."
        $timer = [Diagnostics.Stopwatch]::StartNew()
        & $Program @CommandArguments > $log 2>&1
        $code = $LASTEXITCODE
        $timer.Stop()
        $results.Add([pscustomobject]@{ name = $Name; exitCode = $code; log = $log; elapsedMs = $timer.ElapsedMilliseconds })
        if ($code -ne 0) { Get-Content -LiteralPath $log -Tail 35; throw "$Name failed ($code). See $log" }
        Get-Content -LiteralPath $log -Tail 3
    }
    function Invoke-ManagedTests([IO.FileInfo]$Project) {
        $name = 'dotnet-' + $Project.BaseName
        if ($focused) { $name = 'focused-' + $name }
        $arguments = @('test', $Project.FullName, '--verbosity', 'quiet', '--logger', 'trx;LogFileName=regressions.trx', '--results-directory', (Join-Path $output $name))
        if ($NoRestore) { $arguments += '--no-restore' }
        if ($focused) {
            $arguments += @('-c', 'Release', '--filter', $TestFilter, '--', 'RunConfiguration.TreatNoTestsAsError=true')
        }
        Invoke-RegressionPhase $name 'dotnet' $arguments
    }
    function Invoke-PlayerStartupTest([string]$Name, [string[]]$Options, [hashtable]$Settings) {
        # Isolate launch overrides without changing the caller's environment.
        $prior = @{}
        try {
            $keys = @('XSHARP_PLAYER','XSHARP_PHYSICS','XSHARP_BUSTER','XSHARP_COMMON_AUDIO','XSHARP_PAUSE_MENU',
                'XSHARP_X3_HEAD_GUNNER','XSHARP_CVAR_SV_X3_HEAD_GUNNER',
                'XSHARP_CVAR_PLAYER_PROFILE','XSHARP_CVAR_PLAYER_PHYSICS','XSHARP_CVAR_PLAYER_BUSTER',
                'XSHARP_CVAR_COMMON_AUDIO','XSHARP_CVAR_PAUSE_MENU',
                'XSHARP_WEAPONS','XSHARP_WEAPON','XSHARP_ARMOR_ABILITY','XSHARP_MUTE_AUDIO','XSHARP_CVAR_SV_CHEATS',
                'XSHARP_Z_SABER','XSHARP_HADOUKEN','XSHARP_SHORYUKEN','XSHARP_PLAYER_MAX_HEALTH')
            foreach ($part in 'HELMET','BODY','ARMS','LEGS') { $keys += "XSHARP_ARMOR_$part" }
            foreach ($property in 'ARMOR_HELMET','ARMOR_BODY','ARMOR_ARMS','ARMOR_LEGS','MAX_HEALTH',
                'Z_SABER','HADOUKEN','SHORYUKEN','WEAPONS','WEAPON') { $keys += "XSHARP_CVAR_PLAYER_$property" }
            foreach ($key in $keys) {
                $prior[$key] = [Environment]::GetEnvironmentVariable($key, 'Process')
                if ($null -eq $Settings[$key]) { Remove-Item -LiteralPath "Env:$key" -ErrorAction SilentlyContinue }
                else { [Environment]::SetEnvironmentVariable($key, $Settings[$key], 'Process') }
            }
            $env:XSHARP_MUTE_AUDIO = '1'
            Invoke-RegressionPhase $Name 'dotnet' (@($env:XSHARP_TEST_LEVEL_SMOKE) + $Options)
        }
        finally {
            foreach ($key in $prior.Keys) {
                if ($null -eq $prior[$key]) { Remove-Item -LiteralPath "Env:$key" -ErrorAction SilentlyContinue }
                else { [Environment]::SetEnvironmentVariable($key, $prior[$key], 'Process') }
            }
        }
    }
    # Native menu/resource lifecycle tests use the host's existing assets rather
    # than duplicating regenerated audio into every test output directory.
    foreach ($key in 'XSHARP_TEST_GRAPHICS_HOST','XSHARP_TEST_LEVEL_SMOKE','XSHARP_TEST_NATIVE_DISTRIBUTION_HOST') {
        $saved[$key] = [Environment]::GetEnvironmentVariable($key, 'Process')
    }
    $graphicsHost = if ($saved['XSHARP_TEST_GRAPHICS_HOST']) { $saved['XSHARP_TEST_GRAPHICS_HOST'] } else {
        $configuration = if ($focused) { 'Release' } else { 'Debug' }
        Join-Path $repo "XSharp.LevelSandbox/bin/$configuration/net9.0-windows7.0"
    }
    $graphicsReady = (Test-Path -LiteralPath (Join-Path $graphicsHost 'Assets/Sounds/Native') -PathType Container)
    foreach ($game in 'X1','X2','X3') {
        $graphicsReady = $graphicsReady -and (Test-Path -LiteralPath (Join-Path $graphicsHost "XSharp.Assets.$game.dll") -PathType Leaf)
    }
    if ($graphicsReady -and -not $saved['XSHARP_TEST_NATIVE_DISTRIBUTION_HOST'] -and
        (Test-Path -LiteralPath (Join-Path $graphicsHost 'Assets/Sounds/Native/X1/Music/manifest.json')) -and
        (Get-ChildItem -LiteralPath (Join-Path $graphicsHost 'Assets/Sounds/Native/X1/Music') -Filter '*.mp3' -Recurse -File | Select-Object -First 1)) {
        $env:XSHARP_TEST_NATIVE_DISTRIBUTION_HOST = $graphicsHost
    }
    if ($focused) {
        # Resolve optional fixtures without rebuilding hosts for a filtered test.
        if ($graphicsReady) { $env:XSHARP_TEST_GRAPHICS_HOST = $graphicsHost }
        $smoke = Join-Path $repo 'tests/XSharp.LevelSmoke/bin/Release/net9.0-windows7.0/XSharp.LevelSmoke.dll'
        if (-not $saved['XSHARP_TEST_LEVEL_SMOKE'] -and (Test-Path -LiteralPath $smoke -PathType Leaf)) {
            $env:XSHARP_TEST_LEVEL_SMOKE = $smoke
        }
        Write-Host "Focused run only ($TestProject): $TestFilter"
        $saved['XSHARP_MUTE_AUDIO'] = $env:XSHARP_MUTE_AUDIO
        $env:XSHARP_MUTE_AUDIO = '1'
        Set-Content -LiteralPath (Join-Path $output 'filter.txt') -Value $TestFilter -Encoding utf8
        Invoke-ManagedTests (Get-Item -LiteralPath (Join-Path $repo "$TestProject/$TestProject.csproj"))
        return
    }
    $demoRoot = @('Debug', 'Release') | ForEach-Object {
        Join-Path $repo "XSharpDemo/bin/$_/net9.0-windows7.0"
    } | Where-Object { Test-Path -LiteralPath (Join-Path $_ 'XSharpDemo.dll') -PathType Leaf } | Select-Object -First 1
    if ($graphicsReady -or $demoRoot) {
        if (-not $saved['XSHARP_TEST_LEVEL_SMOKE']) {
            $build = @('build', (Join-Path $repo 'tests/XSharp.LevelSmoke/XSharp.LevelSmoke.csproj'), '--verbosity', 'quiet')
            if ($NoRestore) { $build += '--no-restore' }
            Invoke-RegressionPhase 'native-graphics-host-build' 'dotnet' $build
            [Environment]::SetEnvironmentVariable('XSHARP_TEST_LEVEL_SMOKE', (Join-Path $repo 'tests/XSharp.LevelSmoke/bin/Debug/net9.0-windows7.0/XSharp.LevelSmoke.dll'), 'Process')
        }
    }
    if ($demoRoot) {
        $previousBuster = $env:XSHARP_BUSTER
        $previousMute = $env:XSHARP_MUTE_AUDIO
        try {
            $env:XSHARP_BUSTER = 'x1'
            $env:XSHARP_MUTE_AUDIO = '1'
            $demoAssets = @("--content-root=$demoRoot", "--asset-package=$(Join-Path $demoRoot 'XSharp.Assets.X1.dll')")
            Invoke-PlayerStartupTest 'demo-unarmored' (@('--penguin','0','--demo-assets-only','--demo-strict-x1') + $demoAssets) @{}
            Invoke-PlayerStartupTest 'demo-strict-profile-precedence' (@('--penguin','0','--demo-assets-only','--demo-strict-x1') + $demoAssets) @{
                XSHARP_CVAR_PLAYER_PROFILE = 'x3'
                XSHARP_CVAR_PLAYER_BUSTER = 'x2'
                XSHARP_CVAR_PLAYER_PHYSICS = 'x3'
                XSHARP_CVAR_PAUSE_MENU = 'x2'
                XSHARP_CVAR_COMMON_AUDIO = 'x2'
            }
            Invoke-PlayerStartupTest 'demo-invalid-launch-profiles' (@('--penguin','0','--demo-assets-only','--demo-strict-x1') + $demoAssets) @{
                XSHARP_PLAYER = 'unknown'
                XSHARP_PHYSICS = 'unknown'
                XSHARP_BUSTER = 'unknown'
                XSHARP_PAUSE_MENU = 'unknown'
                XSHARP_COMMON_AUDIO = 'unknown'
            }
            Invoke-PlayerStartupTest 'demo-penguin-capsule-release' (@(
                '--penguin','0','--demo-assets-only','--penguin-capsule-walkout'
            ) + $demoAssets) @{}
            Invoke-PlayerStartupTest 'demo-penguin-capsule-walkout' (@(
                '--penguin','0','--demo-assets-only','--penguin-capsule-walkout','--hold-right'
            ) + $demoAssets) @{}
            Invoke-PlayerStartupTest 'demo-initial-armor' (@(
                '--penguin','0','--demo-assets-only','--demo-initial-armor',
                "--asset-package=$((Resolve-Path -LiteralPath $env:XSHARP_TEST_LEVEL_SMOKE).Path)",
                '--player-profile-asset=Profiles/Tests/demo-armor.json'
            ) + $demoAssets) @{
                XSHARP_CVAR_SV_CHEATS = '0'
                XSHARP_ARMOR_LEGS = 'x1'
                XSHARP_CVAR_PLAYER_ARMOR_LEGS = 'x3'
                XSHARP_ARMOR_ARMS = 'none'
                XSHARP_CVAR_PLAYER_ARMOR_BODY = 'x3:enhanced'
            }
            Invoke-RegressionPhase 'demo-penguin-native-audio' 'dotnet' (@(
                $env:XSHARP_TEST_LEVEL_SMOKE, '--penguin', '0', '--penguin-native-audio'
            ) + $demoAssets)
            foreach ($mode in @('direct', 'group')) {
                $branchArgs = @($env:XSHARP_TEST_LEVEL_SMOKE, '--penguin', '0', '--branch-listener', '--demo-assets-only')
                if ($mode -eq 'group') { $branchArgs += '--branch-group' }
                Invoke-RegressionPhase "demo-branch-listener-$mode" 'dotnet' ($branchArgs + $demoAssets)
            }
            Invoke-RegressionPhase 'demo-door-outputs' 'dotnet' (@(
                $env:XSHARP_TEST_LEVEL_SMOKE, '--penguin', '2', '--door-outputs'
            ) + $demoAssets)
            Invoke-RegressionPhase 'demo-penguin-victory' 'dotnet' (@(
                $env:XSHARP_TEST_LEVEL_SMOKE, '--penguin', '2', '--boss-victory'
            ) + $demoAssets)
        }
        finally {
            $env:XSHARP_BUSTER = $previousBuster
            $env:XSHARP_MUTE_AUDIO = $previousMute
        }
    }
    else {
        $results.Add([pscustomobject]@{ name = 'demo-audio-fixture'; skipped = $true; reason = 'Build XSharpDemo to check its reduced audio package.' })
    }
    if ($graphicsReady) {
        [Environment]::SetEnvironmentVariable('XSHARP_TEST_GRAPHICS_HOST', $graphicsHost, 'Process')
        $sandboxLevels = Join-Path $repo 'XSharp.LevelSandbox/Assets/Levels'
        Invoke-RegressionPhase 'sandbox-stage-selector' 'dotnet' @(
            $env:XSHARP_TEST_LEVEL_SMOKE, (Join-Path $sandboxLevels 'X1/08.xlevel'), '0',
            "--sandbox-level-selector=$sandboxLevels", "--content-root=$graphicsHost",
            "--asset-package=$(Join-Path $graphicsHost 'XSharp.Assets.X1.dll')",
            "--asset-package=$(Join-Path $graphicsHost 'XSharp.Assets.X2.dll')",
            "--asset-package=$(Join-Path $graphicsHost 'XSharp.Assets.X3.dll')"
        )
        Invoke-PlayerStartupTest 'sandbox-victory-after-map-switch' @(
            (Join-Path $sandboxLevels 'X1/03.xlevel'), '2', '--boss-victory',
            "--switch-level=$(Join-Path $sandboxLevels 'X1/08.xlevel')", "--content-root=$graphicsHost",
            "--asset-package=$(Join-Path $graphicsHost 'XSharp.Assets.X1.dll')",
            "--asset-package=$(Join-Path $graphicsHost 'XSharp.Assets.X2.dll')",
            "--asset-package=$(Join-Path $graphicsHost 'XSharp.Assets.X3.dll')"
        ) @{}
        $startupSwitch = @(
            (Join-Path $sandboxLevels 'X3/02.xlevel'), '0', '--sandbox-profile-switch', '--startup-from-environment',
            "--switch-level=$(Join-Path $sandboxLevels 'X1/08.xlevel')", "--content-root=$graphicsHost",
            "--asset-package=$(Join-Path $graphicsHost 'XSharp.Assets.X1.dll')",
            "--asset-package=$(Join-Path $graphicsHost 'XSharp.Assets.X2.dll')",
            "--asset-package=$(Join-Path $graphicsHost 'XSharp.Assets.X3.dll')"
        )
        $startupSettings = @{
            XSHARP_CVAR_PLAYER_PROFILE = 'x3'
            XSHARP_PHYSICS = 'x3'
            XSHARP_CVAR_PLAYER_PHYSICS = 'x1'
            XSHARP_Z_SABER = '1'
            XSHARP_ARMOR_LEGS = 'x3:enhanced'
            XSHARP_CVAR_PLAYER_ARMOR_ARMS = 'x3'
        }
        Invoke-PlayerStartupTest 'sandbox-startup-map-switch' $startupSwitch $startupSettings
        $invalidOverrides = $startupSettings.Clone()
        $invalidOverrides.XSHARP_PHYSICS = 'bogus'
        $invalidOverrides.XSHARP_BUSTER = 'bogus'
        $invalidOverrides.XSHARP_CVAR_PLAYER_BUSTER = 'x2'
        $invalidOverrides.XSHARP_COMMON_AUDIO = 'bogus'
        $invalidOverrides.XSHARP_PAUSE_MENU = 'bogus'
        Invoke-PlayerStartupTest 'sandbox-invalid-profile-overrides' $startupSwitch $invalidOverrides
        foreach ($slots in $false, $true) {
            $bladeArgs = @(
                '--penguin', '0', '--spinning-blade', "--content-root=$graphicsHost",
                "--asset-package=$(Join-Path $graphicsHost 'XSharp.Assets.X1.dll')",
                "--asset-package=$(Join-Path $graphicsHost 'XSharp.Assets.X2.dll')",
                "--asset-package=$(Join-Path $graphicsHost 'XSharp.Assets.X3.dll')"
            )
            if ($slots) { $bladeArgs += '--original-object-slots' }
            Invoke-PlayerStartupTest "spinning-blade-slots-$slots" $bladeArgs @{
                XSHARP_PLAYER = 'x3'
                XSHARP_BUSTER = 'x3'
                XSHARP_ARMOR_ARMS = 'x3'
            }
            $bombArgs = @((Join-Path $sandboxLevels 'X3/01.xlevel'), '0', '--parasitic-bomb') + $bladeArgs[3..($bladeArgs.Count - 1)]
            Invoke-PlayerStartupTest "parasitic-bomb-slots-$slots" $bombArgs @{
                XSHARP_PLAYER = 'x3'
                XSHARP_BUSTER = 'x3'
                XSHARP_ARMOR_ARMS = 'x3'
            }
            foreach ($weapon in 'bubble-splash', 'speed-burner') {
                $x2Args = $bombArgs.Clone()
                $x2Args[0] = Join-Path $sandboxLevels 'X2/01.xlevel'
                $x2Args[2] = "--$weapon"
                Invoke-PlayerStartupTest "$weapon-slots-$slots" $x2Args @{
                    XSHARP_PLAYER = 'x2'
                    XSHARP_BUSTER = 'x2'
                    XSHARP_ARMOR_ARMS = 'x2'
                }
            }
            $rayArgs = $bombArgs.Clone()
            $rayArgs[2] = '--ray-splasher'
            Invoke-PlayerStartupTest "ray-splasher-slots-$slots" $rayArgs @{
                XSHARP_PLAYER = 'x3'
                XSHARP_BUSTER = 'x3'
                XSHARP_ARMOR_ARMS = 'x3'
            }
            foreach ($acidStage in @('01', '04')) {
                $acidArgs = $bombArgs.Clone()
                $acidArgs[0] = Join-Path $sandboxLevels "X3/$acidStage.xlevel"
                $acidArgs[2] = '--acid-burst'
                Invoke-PlayerStartupTest "acid-burst-$acidStage-slots-$slots" $acidArgs @{
                    XSHARP_PLAYER = 'x3'
                    XSHARP_BUSTER = 'x3'
                    XSHARP_ARMOR_ARMS = 'x3'
                }
            }
            if (!$slots) {
                $bombArgs[2] = '--stage-variants'
                Invoke-PlayerStartupTest "stage-variants" $bombArgs @{ XSHARP_PLAYER = 'x3' }
            }
        }
        $inventoryEnvironment = @{}
        try {
            foreach ($key in 'XSHARP_CVAR_PLAYER_WEAPONS','XSHARP_WEAPONS','XSHARP_WEAPON','XSHARP_ARMOR_ABILITY','XSHARP_ARMOR_ARMS') {
                $inventoryEnvironment[$key] = [Environment]::GetEnvironmentVariable($key, 'Process')
            }
            $env:XSHARP_CVAR_PLAYER_WEAPONS = 'x1,x2'
            $env:XSHARP_WEAPONS = 'x3'
            $env:XSHARP_WEAPON = 'boomerang_cutter'
            $env:XSHARP_ARMOR_ABILITY = $null
            $env:XSHARP_ARMOR_ARMS = 'x1'
            Invoke-RegressionPhase 'cross-game-weapon-replay' 'dotnet' @(
                $env:XSHARP_TEST_LEVEL_SMOKE, '--penguin', '0', '--boomerang-cutter',
                "--content-root=$graphicsHost", "--asset-package=$(Join-Path $graphicsHost 'XSharp.Assets.X1.dll')",
                "--asset-package=$(Join-Path $graphicsHost 'XSharp.Assets.X2.dll')",
                "--asset-package=$(Join-Path $graphicsHost 'XSharp.Assets.X3.dll')"
            )
        }
        finally {
            foreach ($key in $inventoryEnvironment.Keys) {
                [Environment]::SetEnvironmentVariable($key, $inventoryEnvironment[$key], 'Process')
            }
        }
        # Reentry after distance retirement and destruction after a save/restore
        # must agree in both the default Sandbox and original object slot modes.
        foreach ($case in @(
            @{ Actor = 'gunvolt'; Game = 'X1'; Stage = '00' }
            @{ Actor = 'aclanda'; Game = 'X2'; Stage = '02' }
        )) {
            $game = $case.Game
            $activation = @(
                (Join-Path $sandboxLevels "$game/$($case.Stage).xlevel"), '0', '--native-event-activation',
                "--content-root=$graphicsHost", "--asset-package=$(Join-Path $graphicsHost "XSharp.Assets.$game.dll")"
            )
            foreach ($native in $false, $true) {
                $options = if ($native) { $activation + '--original-object-slots' } else { $activation }
                Invoke-PlayerStartupTest "native-event-$($case.Actor)-slots-$native" $options @{}
            }
        }
        Invoke-RegressionPhase 'x1-bee-blader' 'dotnet' @(
            $env:XSHARP_TEST_LEVEL_SMOKE, 'XSharp.LevelSandbox/Assets/Levels/X1/00.xlevel', '0',
            '--x1-bee-blader', '--original-object-slots',
            "--content-root=$graphicsHost", "--asset-package=$(Join-Path $graphicsHost 'XSharp.Assets.X1.dll')"
        )
        Invoke-RegressionPhase 'x1-bee-blader-recoil' 'dotnet' @(
            $env:XSHARP_TEST_LEVEL_SMOKE, 'XSharp.LevelSandbox/Assets/Levels/X1/00.xlevel', '0',
            '--x1-bee-blader',
            "--content-root=$graphicsHost", "--asset-package=$(Join-Path $graphicsHost 'XSharp.Assets.X1.dll')"
        )
        Invoke-RegressionPhase 'x1-intro-rescue' 'dotnet' @(
            $env:XSHARP_TEST_LEVEL_SMOKE, 'XSharp.LevelSandbox/Assets/Levels/X1/00.xlevel', '0',
            '--x1-intro-rescue', '--original-object-slots',
            "--content-root=$graphicsHost", "--asset-package=$(Join-Path $graphicsHost 'XSharp.Assets.X1.dll')"
        )
        # Exercise the packaged maps as well as the controller fixtures. The
        # first Moth arena needs the bounds established by checkpoint 1.
        $enemyAssets = @("--content-root=$graphicsHost")
        foreach ($game in 'X1','X2','X3') {
            $enemyAssets += "--asset-package=$(Join-Path $graphicsHost "XSharp.Assets.$game.dll")"
        }
        Invoke-PlayerStartupTest 'x1-snowball' (@('--penguin', '0', '--snowball') + $enemyAssets[0..1]) @{
            XSHARP_PLAYER = 'x1'
            XSHARP_BUSTER = 'x1'
        }
        # The first checkpoint below the entrance places X beside Sea Canthller.
        $seaArgs = @((Join-Path $sandboxLevels 'X2/03.xlevel'), '1', '--sea-canthller') + $enemyAssets
        $x2Equipment = @{ XSHARP_PLAYER = 'x2'; XSHARP_BUSTER = 'x2' }
        # Cross the camera column after the checkpoint warmup, then approach on foot.
        # The neutral Rabbit in 06 and the boarding enemy in 08 share a vehicle slot.
        foreach ($rabbitStage in '06', '08') {
            $rabbitArgs = @((Join-Path $sandboxLevels "X2/$rabbitStage.xlevel"), '0',
                '--x2-rabbit', '--settings-profile=x2') + $enemyAssets
            $rabbitProfile = @{ XSHARP_PLAYER = 'x2'; XSHARP_PHYSICS = 'x2'; XSHARP_BUSTER = 'x2' }
            Invoke-PlayerStartupTest "x2-rabbit-$rabbitStage" $rabbitArgs $rabbitProfile
            Invoke-PlayerStartupTest "x2-rabbit-$rabbitStage-slots" ($rabbitArgs + '--original-object-slots') $rabbitProfile
        }
        Invoke-PlayerStartupTest 'x2-basic-buster-slots' (@(
            (Join-Path $sandboxLevels 'X2/01.xlevel'), '0', '--buster-profile', '--original-object-slots'
        ) + $enemyAssets) @{ XSHARP_PLAYER = 'x2'; XSHARP_PHYSICS = 'x2'; XSHARP_BUSTER = 'x2' }
        foreach ($stage in 'X1/08', 'X2/01', 'X3/03') {
            $captureProfile = $stage.Split('/')[0].ToLowerInvariant()
            Invoke-PlayerStartupTest "player-capture-$captureProfile" (@(
                (Join-Path $sandboxLevels "$stage.xlevel"), '0', '--player-capture'
            ) + $enemyAssets) @{ XSHARP_PLAYER = $captureProfile; XSHARP_BUSTER = $captureProfile }
        }
        foreach ($slots in $false, $true) {
            $chainArgs = @('--penguin', '0', '--strike-chain') + $enemyAssets
            if ($slots) { $chainArgs += '--original-object-slots' }
            Invoke-PlayerStartupTest "strike-chain-slots-$slots" $chainArgs @{
                XSHARP_PLAYER = 'x2'
                XSHARP_BUSTER = 'x2'
                XSHARP_ARMOR_ARMS = 'x2'
            }
        }
        $desert = Join-Path $sandboxLevels 'X2/07.xlevel'
        foreach ($checkpoint in 0..2) {
            Invoke-PlayerStartupTest "x2-desert-background-$checkpoint" (@($desert, "$checkpoint", '--x2-desert-background', '--original-object-slots') + $enemyAssets) $x2Equipment
        }
        Invoke-PlayerStartupTest 'x2-sea-canthller' $seaArgs $x2Equipment
        Invoke-PlayerStartupTest 'x2-sea-canthller-slots' ($seaArgs + '--original-object-slots') $x2Equipment
        $sponge = Join-Path $sandboxLevels 'X2/02.xlevel'
        Invoke-PlayerStartupTest 'x2-item-tracer' (@($sponge, '0', '--x2-item-tracer') + $enemyAssets) $x2Equipment
        # The capsule contact fixture needs Sponge's floor and ceiling at the spawn point.
        Invoke-PlayerStartupTest 'x3-capsule-solid-contacts' (@($sponge, '0', '--capsule-solid-contacts') + $enemyAssets) $x2Equipment
        Invoke-PlayerStartupTest 'x2-giga-crush' (@($sponge, '0', '--x2-giga-crush') + $enemyAssets) $x2Equipment
        $hornet = Join-Path $sandboxLevels 'X3/01.xlevel'
        Invoke-PlayerStartupTest 'x3-head-gunner-customer' (@($hornet, '0', '--head-gunner-customer') + $enemyAssets) @{
            XSHARP_X3_HEAD_GUNNER = 'customer'
        }
        Invoke-PlayerStartupTest 'x3-head-gunner-masspro' (@($hornet, '0', '--head-gunner-masspro') + $enemyAssets) @{
            XSHARP_CVAR_SV_X3_HEAD_GUNNER = 'masspro'
        }
        Invoke-PlayerStartupTest 'x3-head-gunner-masspro-slots' (@(
            $hornet, '0', '--head-gunner-masspro', '--original-object-slots'
        ) + $enemyAssets) @{ XSHARP_CVAR_SV_X3_HEAD_GUNNER = 'masspro' }
        foreach ($ability in 'x3-hyper-charge', 'x3-helmet-recovery') {
            Invoke-PlayerStartupTest $ability (@($hornet, '0', "--$ability") + $enemyAssets) @{
                XSHARP_PLAYER = 'x3'
                XSHARP_BUSTER = 'x3'
            }
        }
        $iceArgs = @('--penguin', '0', '--shotgun-ice') + $enemyAssets[0..1]
        Invoke-PlayerStartupTest 'x1-shotgun-ice-unlock' $iceArgs @{ XSHARP_ARMOR_ARMS = 'x1' }
        Invoke-PlayerStartupTest 'x1-shotgun-ice-slots' ($iceArgs + '--original-object-slots') @{ XSHARP_ARMOR_ARMS = 'x1' }
        Invoke-PlayerStartupTest 'x1-shotgun-ice-selected' $iceArgs @{
            XSHARP_ARMOR_ARMS = 'x1'; XSHARP_WEAPONS = 'shotgun_ice'; XSHARP_WEAPON = 'shotgun_ice'
        }
        $stingArgs = @('--penguin', '0', '--chameleon-sting') + $enemyAssets[0..1]
        Invoke-PlayerStartupTest 'x1-chameleon-sting' $stingArgs @{ XSHARP_ARMOR_ARMS = 'x1' }
        Invoke-PlayerStartupTest 'x1-chameleon-sting-slots' ($stingArgs + '--original-object-slots') @{
            XSHARP_ARMOR_ARMS = 'x1'; XSHARP_WEAPONS = 'chameleon_sting'; XSHARP_WEAPON = 'chameleon_sting'
        }
        Invoke-PlayerStartupTest 'x1-placed-sub-tank' (@(
            (Join-Path $sandboxLevels 'X1/03.xlevel'), '0', '--x1-placed-sub-tank', '--original-object-slots'
        ) + $enemyAssets) @{ XSHARP_PLAYER = 'x1-strict'; XSHARP_BUSTER = 'x1-strict' }
        Invoke-PlayerStartupTest 'x1-armor-terrain' (@(
            (Join-Path $sandboxLevels 'X1/01.xlevel'), '0', '--x1-armor-terrain'
        ) + $enemyAssets) @{ XSHARP_PLAYER = 'x1'; XSHARP_BUSTER = 'x1' }
        foreach ($slots in 0, 1) {
            $arguments = @((Join-Path $sandboxLevels 'X1/07.xlevel'), '0', '--x1-slide-cannon') + $enemyAssets
            if ($slots) { $arguments += '--original-object-slots' }
            Invoke-PlayerStartupTest "x1-slide-cannon-$slots" $arguments @{ XSHARP_PLAYER = 'x1-strict'; XSHARP_BUSTER = 'x1-strict' }
        }
        foreach ($case in '05 0', '05 1', '06 0') {
            $level, $checkpoint = $case.Split(' ')
            $scene = Join-Path $sandboxLevels "X1/$level.xlevel"
            Invoke-PlayerStartupTest "x1-scenery-background-$level-$checkpoint" (@(
                $scene, $checkpoint, '--x1-scenery-background', '--original-object-slots'
            ) + $enemyAssets) @{ XSHARP_PLAYER = 'x1-strict'; XSHARP_BUSTER = 'x1-strict' }
        }
        foreach ($case in @(
            @('moth', 'X2/01', $env:XSHARP_TEST_X2_CAPTURES, 'Moth Stage (reaching the capsule)', 'x2'),
            @('catfish-heart', 'X3/05', $env:XSHARP_TEST_X3_CAPTURES, 'Catfish Stage (heart tank)', 'x3'),
            @('catfish-neons', 'X3/05', $env:XSHARP_TEST_X3_CAPTURES, 'Catfish Stage (neons to heart tank)', 'x3'),
            @('catfish-climb', 'X3/05', $env:XSHARP_TEST_X3_CAPTURES, 'Catfish Stage (climbing to body armor)', 'x3')
        )) {
            if (!$case[2]) { continue }
            $folder = Join-Path $case[2] $case[3]
            if (-not (Test-MovieFixture "movie-charge-$($case[0])" (Join-Path $folder 'source.bk2')) -or
                -not (Test-MovieFixture "movie-charge-$($case[0])" (Join-Path $folder 'scene-memory.bin'))) { continue }
            $arguments = @((Join-Path $sandboxLevels "$($case[1]).xlevel"), '0',
                "--movie-held-charge=$folder", '--original-object-slots') + $enemyAssets
            if ($case[4] -eq 'x2') { $arguments += '--native-camera-bounds' }
            Invoke-PlayerStartupTest "movie-charge-$($case[0])" $arguments @{
                XSHARP_PLAYER = $case[4]; XSHARP_PHYSICS = $case[4]; XSHARP_BUSTER = $case[4]
            }
        }
        if ($movieFolders.X2) {
            foreach ($fixture in '01 Moth Stage (begin with neons)', '01 Moth Stage (begin with burner)',
                '02 Basic Movements', '08 Gator Capsule') {
                $id, $movie = $fixture -split ' ', 2
                $path = Join-Path $movieFolders.X2 "$movie.bk2"
                $label = $movie -replace '[^a-zA-Z]+','-'
                if (-not (Test-MovieFixture "x2-opening-$label" $path)) { continue }
                $playback = @((Join-Path $sandboxLevels "X2/$id.xlevel"), '0', "--x2-opening=$path") + $enemyAssets
                if ($id -eq '01' -and $env:XSHARP_TEST_X2_OPENINGS) {
                    $playback += "--opening-capture=$(Join-Path $env:XSHARP_TEST_X2_OPENINGS $movie)"
                }
                $openingProfile = @{
                    XSHARP_PLAYER = 'x2'
                    XSHARP_BUSTER = 'x2'
                    XSHARP_PHYSICS = 'x2'
                }
                Invoke-PlayerStartupTest "x2-opening-$label" $playback $openingProfile
                if ($id -eq '01' -and $env:XSHARP_TEST_X2_OPENINGS) {
                    Invoke-PlayerStartupTest "x2-opening-$label-slots" ($playback + '--original-object-slots') $openingProfile
                }
            }
            foreach ($fixture in @(
                '01 Moth Stage (reaching the capsule)'
                '01 Moth Stage (capsule)'
                '01 Moth Stage (slope jumps)'
                '02 Gap Jumps'
                '03 Sea Canthller'
                '04 Stag Final Climb'
            )) {
                $id, $movie = $fixture -split ' ', 2
                $path = Join-Path $movieFolders.X2 "$movie.bk2"
                $label = $movie -replace '[^a-zA-Z]+','-'
                if (-not (Test-MovieFixture "x2-palette-$label" $path)) { continue }
                $playback = @((Join-Path $sandboxLevels "X2/$id.xlevel"), '0', "--x2-palette-movie=$path") + $enemyAssets
                if ($id -ne '01') { $playback += '--original-object-slots' }
                Invoke-PlayerStartupTest "x2-palette-$label" $playback @{
                    XSHARP_PLAYER = 'x2'
                    XSHARP_BUSTER = 'x2'
                    XSHARP_PHYSICS = 'x2'
                }
            }
        }
        $x3Profile = @{ XSHARP_PLAYER = 'x3'; XSHARP_BUSTER = 'x3'; XSHARP_PHYSICS = 'x3' }
        Invoke-PlayerStartupTest 'x3-buster-trails' (@(
            (Join-Path $sandboxLevels 'X3/09.xlevel'), '0', '--x3-buster-trails'
        ) + $enemyAssets) $x3Profile
        Invoke-PlayerStartupTest 'x3-neon-movies' (@('--penguin', '0', '--saber-neon') + $enemyAssets) $x3Profile
        foreach ($case in 'item_tracer', 'giga_crush', 'hyper_charge', 'missing-chip', 'conflict') {
            $equipment = $x3Profile.Clone()
            $equipment.XSHARP_WEAPONS = 'spin_wheel'
            $equipment.XSHARP_ARMOR_HELMET = 'x2'
            $equipment.XSHARP_ARMOR_BODY = 'x2'
            $equipment.XSHARP_ARMOR_ARMS = if ($case -eq 'missing-chip') { 'x3' } else { 'x3:enhanced' }
            $equipment.XSHARP_ARMOR_ABILITY = if ($case -in 'missing-chip', 'conflict') { 'hyper_charge' } else { $case }
            if ($case -eq 'conflict') { $equipment.XSHARP_WEAPON = 'spin_wheel' }
            Invoke-PlayerStartupTest "sandbox-armor-$case" (@(
                '--penguin', '0', "--startup-armor-ability=$case"
            ) + $enemyAssets) $equipment
        }
        # Run the Catfish movie groups once, independently of the stage's enemy cases.
        $catfishLevel = Join-Path $sandboxLevels 'X3/05.xlevel'
        if ($env:XSHARP_TEST_X3_OPENING) {
            $playback = @($catfishLevel, '0', "--catfish-opening=$env:XSHARP_TEST_X3_OPENING") + $enemyAssets
            Invoke-PlayerStartupTest 'catfish-opening' $playback $x3Profile
            Invoke-PlayerStartupTest 'catfish-opening-slots' ($playback + '--original-object-slots') $x3Profile
            Invoke-PlayerStartupTest 'catfish-controllers' ($playback + '--original-object-slots' + '--catfish-controllers') $x3Profile
        }
        if ($movieFolders.X3) {
            foreach ($movie in $x3PaletteMovies) {
                $path = Join-Path $movieFolders.X3 "$movie.bk2"
                $label = $movie -replace '[^a-zA-Z]+','-'
                if (-not (Test-MovieFixture "catfish-palette-$label" $path)) { continue }
                $playback = @($catfishLevel, '0', "--catfish-palette-movie=$path") + $enemyAssets
                if ($movie -ne 'Tornado Fang') { $playback += '--original-object-slots' }
                Invoke-PlayerStartupTest "catfish-palette-$label" $playback $x3Profile
            }
        }
        $previousBuster = $env:XSHARP_BUSTER
        try {
            foreach ($case in @(
                'X1/08 2 entity-io'
                'X1/08 2 logic-case'
                'X1/02 2 chameleon'
                'X1/11 0 chameleon'
                'X1/05 1 eagle'
                'X1/10 0 penguin-rematch'
                'X1/10 1 eagle'
                'X1/10 3 rangda'
                'X1/01 2 octopus'
                'X1/11 0 octopus'
                'X1/04 2 mammoth'
                'X1/11 0 mammoth'
                'X1/11 5 boss-handoff'
                'X1/01 0 player-water'
                'X1/02 0 player-water'
                'X1/11 0 player-water'
                'X2/03 0 player-water'
                'X2/10 0 player-water'
                'X3/04 0 player-water'
                'X3/11 0 player-water'
                'X1/03 0 mine-cart'
                'X1/03 2 armadillo'
                'X1/11 0 armadillo'
                'X1/06 2 mandrill'
                'X1/11 2 mandrill'
                'X1/07 2 kuwanger'
                'X1/09 3 kuwanger'
                'X2/01 1 pararoid-s38'
                'X2/01 0 cannon-driver-light'
                'X2/01 0 cannon-driver-heavy'
                'X2/00 0 cannon-driver-intro'
                'X2/01 0 cannon-driver-body'
                'X2/01 0 idle-unreviewed'
                'X2/01 4 morph-moth'
                'X2/02 2 wire-sponge'
                'X2/03 3 bubble-crab'
                'X2/12 0 bubble-crab'
                'X2/04 2 flame-stag'
                'X2/08 3 wheel-gator'
                'X2/05 3 magna-centipede'
                'X2/06 3 crystal-snail'
                'X2/07 2 ostrich-rocket'
                'X2/12 0 ostrich-rocket'
                'X3/01 2 blast-hornet'
                'X3/02 2 blizzard-buffalo'
                'X3/02 2 snow-rider'
                'X3/03 2 gravity-beetle'
                'X3/04 2 toxic-seahorse'
                'X3/05 2 volt-catfish'
                'X3/06 2 crush-crawfish'
                'X3/07 2 tunnel-rhino'
                'X3/08 2 neon-tiger'
                'X2/00 0 room-doors'
                'X2/01 0 disk-boy'
                'X2/01 0 hanged-reploid'
                'X2/01 0 hanged-head'
                'X3/01 0 room-doors'
                'X3/01 0 chimera'
                'X3/01 0 ride-armor-station'
                'X3/02 0 room-doors'
                'X3/02 0 de-voux'
                'X3/02 0 helit'
                'X3/04 0 earth-commander'
                'X3/02 0 terrain-blocks'
                'X3/02 0 wind-turbine'
                'X3/03 0 room-doors'
                'X3/03 0 blady'
                'X3/03 0 ride-armor-module'
                'X3/04 0 room-doors'
                'X3/04 0 ride-armor-module'
                'X3/04 0 ride-armor-station'
                'X3/04 0 current-field'
                'X3/04 0 mine-tortoise'
                'X3/05 0 room-doors'
                'X3/05 0 caterkiller'
                'X3/06 0 room-doors'
                'X3/06 0 ride-armor-module'
                'X3/07 0 room-doors'
                'X3/07 0 de-voux'
                'X3/07 0 mud-pourer'
                'X3/07 0 drimole-w'
                'X3/08 0 room-doors'
                'X3/08 0 wild-tank'
                'X3/07 0 rolling-rocks'
                'X3/07 0 drill-waying'
                'X3/08 0 drill-waying'
                'X3/08 0 atareeter'
                'X3/09 0 drill-waying'
                'X3/09 1 vile-countdown'
                'X3/09 1 vile-escape'
                'X3/01 0 bit-room'
                'X3/02 0 bit-room'
                'X3/01 0 byte-room'
                'X3/02 0 byte-room'
                'X3/02 0 vile-transport'
                'X3/05 0 vile-transport'
                'X3/06 0 vile-transport'
                'X3/09 0 vile-fortress'
                'X3/10 0 drill-waying'
                'X3/07 0 hell-crusher'
                'X3/07 0 rhino-rocks'
                'X3/00 2 ganseki-carrier'
                'X3/10 0 ganseki-mine'
                'X3/11 0 mine-tortoise'
                'X3/11 0 escanail'
                'X3/11 0 escanail-vile'
                'X3/11 2 volt-kurageil'
                'X3/11 2 vile-mkii'
                'X2/00 0 slidame-encounter'
                'X2/09 0 slidame-encounter'
                'X3/05 0 trapper-native-audio'
                'X3/12 0 trapper-native-audio'
            )) {
                $stage, $checkpoint, $option = $case.Split(' ')
                $env:XSHARP_BUSTER = $stage.Split('/')[0].ToLowerInvariant()
                $level = Join-Path $repo "XSharp.LevelSandbox/Assets/Levels/$stage.xlevel"
                $vileRoute = $option -eq 'escanail-vile'
                if ($vileRoute) { $option = 'escanail' }
                if ($option -eq 'vile-escape') {
                    $options = @($level, $checkpoint, "--$option") + $enemyAssets
                    $settings = @{ XSHARP_PLAYER = 'x3' }
                    Invoke-PlayerStartupTest 'vile-escape-powered' $options $settings
                    Invoke-PlayerStartupTest 'vile-escape-slots' ($options + '--original-object-slots') $settings
                    Invoke-PlayerStartupTest 'vile-escape-unpowered' ($options + '--unpowered') $settings
                    continue
                }
                if ($option -in 'bit-room', 'byte-room') {
                    $options = @($level, $checkpoint, "--$option") + $enemyAssets
                    Invoke-PlayerStartupTest "$option-$($stage.Split('/')[1])" $options @{ XSHARP_PLAYER = 'x3' }
                    continue
                }
                if ($option -in 'vile-transport', 'vile-countdown') {
                    $options = @($level, $checkpoint, "--$option") + $enemyAssets
                    Invoke-PlayerStartupTest "$option-$($stage.Split('/')[1])" $options @{ XSHARP_PLAYER = 'x3' }
                    if ($option -eq 'vile-transport') {
                        $caller = @{ 'X3/02' = 'buffalo'; 'X3/05' = 'catfish'; 'X3/06' = 'crawfish' }[$stage]
                        $visitProfile = @{
                            XSHARP_PLAYER = 'x3'
                            XSHARP_ARMOR_BODY = 'x3'
                            XSHARP_ARMOR_ARMS = 'none'
                            XSHARP_PLAYER_MAX_HEALTH = '32'
                            XSHARP_Z_SABER = '1'
                        }
                        Invoke-PlayerStartupTest "vile-$caller-round-trip" ($options + '--round-trip') $visitProfile
                        if ($caller -eq 'buffalo') {
                            Invoke-PlayerStartupTest 'vile-buffalo-destruction' ($options + '--round-trip' + '--destroy-vile') $visitProfile
                        }
                    }
                    if ($option -eq 'vile-countdown') {
                        Invoke-PlayerStartupTest 'vile-countdown-slots' ($options + '--original-object-slots') @{ XSHARP_PLAYER = 'x3' }
                    }
                    continue
                }
                if ($option -eq 'vile-fortress') {
                    $settings = @{ XSHARP_PLAYER = 'x3' }
                    $options = @($level, $checkpoint, "--$option") + $enemyAssets
                    Invoke-PlayerStartupTest 'vile-fortress-retreat' $options $settings
                    Invoke-PlayerStartupTest 'vile-fortress-destroyed' ($options + '--destroy-vile') $settings
                    Invoke-PlayerStartupTest 'vile-fortress-slots' ($options + '--original-object-slots') $settings
                    continue
                }
                if ($option -in 'player-water','mine-cart','drill-waying','hell-crusher','rolling-rocks','rhino-rocks','room-doors','disk-boy','hanged-reploid','hanged-head','current-field','terrain-blocks','de-voux','helit','earth-commander','blady','caterkiller','atareeter','escanail','volt-kurageil','vile-mkii','mine-tortoise','mud-pourer','drimole-w','ganseki-carrier','ganseki-mine','wild-tank','wind-turbine','ride-armor-module','chimera','ride-armor-station') {
                    $options = @($level, $checkpoint, "--$option") + $enemyAssets
                    $name = "enemy-$($stage.Replace('/','-'))-$option"
                    if ($vileRoute) { $options += '--vile-alive'; $name += '-vile' }
                    $actorSettings = @{ XSHARP_PLAYER = $env:XSHARP_BUSTER }
                    if ($option -eq 'rhino-rocks') { $actorSettings.XSHARP_WEAPONS = 'x3' }
                    Invoke-PlayerStartupTest $name $options $actorSettings
                    if ($option -in 'mine-cart','drill-waying','hell-crusher','rolling-rocks','rhino-rocks','terrain-blocks','de-voux','helit','earth-commander','blady','caterkiller','atareeter','escanail','volt-kurageil','vile-mkii','mine-tortoise','mud-pourer','drimole-w','ganseki-carrier','ganseki-mine','wild-tank','wind-turbine','current-field','ride-armor-module','chimera','ride-armor-station') {
                        Invoke-PlayerStartupTest "$name-slots" ($options + '--original-object-slots') $actorSettings
                    }
                    if ($stage -eq 'X2/00') {
                        Invoke-PlayerStartupTest "$name-native-camera" ($options + '--native-camera-bounds') @{ XSHARP_PLAYER = 'x2' }
                        # Exercise the same map change used by F8 without restarting the host.
                        $priorLevel = Join-Path $repo 'XSharp.LevelSandbox/Assets/Levels/X2/01.xlevel'
                        Invoke-PlayerStartupTest 'room-doors-after-moth' (@(
                            $priorLevel, '0', '--room-doors', "--switch-level=$level"
                        ) + $enemyAssets) @{ XSHARP_PLAYER = 'x2'; XSHARP_BUSTER = 'x2'; XSHARP_PHYSICS = 'x2' }
                    }
                    # The other Hornet cases use the same checkpoint and settings.
                    # Run these level-wide probes once, alongside the door case.
                    if ($stage -eq 'X3/01' -and $option -eq 'room-doors') {
                        Invoke-PlayerStartupTest 'x3-hornet-roof' (@($level, '0', '--hornet-roof') + $enemyAssets) @{
                            XSHARP_PHYSICS = 'x3'
                            XSHARP_PLAYER = 'x3'
                            XSHARP_BUSTER = 'x3'
                        }
                        Invoke-PlayerStartupTest 'x3-hornet-spawn' (@($level, '0', '--hornet-spawn') + $enemyAssets) @{
                            XSHARP_PLAYER = 'x3'
                            XSHARP_BUSTER = 'x3'
                            XSHARP_PHYSICS = 'x3'
                        }
                        $terrainSettings = @{
                            XSHARP_PLAYER = 'x3'
                            XSHARP_BUSTER = 'x3'
                            XSHARP_PHYSICS = 'x3'
                            XSHARP_PLAYER_MAX_HEALTH = '32'
                            XSHARP_WEAPONS = 'tornado_fang'
                        }
                        Invoke-PlayerStartupTest 'x3-hornet-breakables' (@(
                            $level, '0', '--hornet-breakables'
                        ) + $enemyAssets) $terrainSettings
                        Invoke-PlayerStartupTest 'x3-hornet-breakables-slots' (@(
                            $level, '0', '--hornet-breakables', '--original-object-slots'
                        ) + $enemyAssets) $terrainSettings
                        $firstLevel = Join-Path $repo 'XSharp.LevelSandbox/Assets/Levels/X1/08.xlevel'
                        $intro = Join-Path $repo 'XSharp.LevelSandbox/Assets/Levels/X2/00.xlevel'
                        Invoke-PlayerStartupTest 'room-doors-round-trip' (@(
                            $firstLevel, '0', '--room-doors', "--switch-level=$intro", "--switch-level=$level",
                            "--switch-level=$firstLevel", "--switch-level=$intro", "--switch-level=$level"
                        ) + $enemyAssets) @{ XSHARP_PLAYER = 'x3'; XSHARP_BUSTER = 'x3'; XSHARP_PHYSICS = 'x3' }
                    }
                    if ($option -eq 'current-field') {
                        foreach ($point in '1','2') {
                            Invoke-PlayerStartupTest "$name-checkpoint-$point" (@($level, $point, "--$option") + $enemyAssets) @{ XSHARP_PLAYER = 'x3' }
                        }
                    }
                    if ($stage -eq 'X3/04') {
                        # The X2 profile runs player physics before the map controllers.
                        Invoke-PlayerStartupTest "$name-x2" $options @{ XSHARP_PLAYER = 'x2' }
                    }
                    continue
                }
                $arguments = @($env:XSHARP_TEST_LEVEL_SMOKE, $level, $checkpoint, "--$option") + $enemyAssets
                if ($option -in 'eagle','penguin-rematch','rangda','boss-handoff') { $arguments += '--original-object-slots' }
                if ($option -in 'octopus','chameleon' -and $stage -eq 'X1/11') { $arguments += '--original-object-slots' }
                Invoke-RegressionPhase "enemy-$($stage.Replace('/','-'))-$option" 'dotnet' $arguments
                if ($option -in 'pararoid-s38','snow-rider','cannon-driver-intro',
                    'blast-hornet','blizzard-buffalo','gravity-beetle','toxic-seahorse',
                    'volt-catfish','crush-crawfish','tunnel-rhino','neon-tiger') {
                    Invoke-RegressionPhase "enemy-$($stage.Replace('/','-'))-$option-slots" 'dotnet' ($arguments + '--original-object-slots')
                }
                if ($option -in 'flame-stag','wire-sponge') {
                    Invoke-RegressionPhase "enemy-$($stage.Replace('/','-'))-$option-native-camera" 'dotnet' ($arguments + '--native-camera-bounds')
                }
            }
        }
        finally {
            $env:XSHARP_BUSTER = $previousBuster
        }
        Invoke-RegressionPhase 'penguin-recovery-drops' 'dotnet' @(
            $env:XSHARP_TEST_LEVEL_SMOKE, '--penguin', '0', '--demo-strict-x1', '--penguin-drops',
            "--content-root=$graphicsHost", "--asset-package=$(Join-Path $graphicsHost 'XSharp.Assets.X1.dll')"
        )
    }
    else {
        $results.Add([pscustomobject]@{ name = 'native-graphics-fixture'; skipped = $true; reason = 'Built Sandbox data assemblies/native audio are unavailable; renderer unit tests still run.' })
        Write-Warning 'Native settings reset coverage unavailable: build Sandbox with its native audio/assets, or provide XSHARP_TEST_GRAPHICS_HOST.'
    }
    Invoke-RegressionPhase 'python-dependencies' 'python' @('-c', 'import lupa; print("Lua tool tests use lupa " + lupa.__version__)')
    Invoke-RegressionPhase 'coverage-inventory' 'python' @('-m', 'unittest', 'discover', '-s', 'tools/validation', '-p', 'test_*.py')
    $projects = Get-ChildItem -LiteralPath $repo -Filter '*.csproj' -Recurse |
        Where-Object { $_.FullName -notmatch '[\\/](bin|obj|\.git)[\\/]' } |
        Where-Object {
            [xml]$definition = Get-Content -LiteralPath $_.FullName -Raw
            @($definition.SelectNodes("//*[local-name()='IsTestProject']") | Where-Object { $_.InnerText -eq 'true' }).Count -gt 0
        } | Sort-Object FullName
    if (-not $projects) { throw 'No managed test projects were discovered.' }
    foreach ($project in $projects) { Invoke-ManagedTests $project }
    foreach ($suite in @(
        @{ name = 'tools'; directory = 'tools/tests' },
        @{ name = 'parity'; directory = 'tools/parity' },
        @{ name = 'levels'; directory = 'tools/levels' },
        @{ name = 'bizhawk-tools'; directory = 'tools/bizhawk/tests' }
    )) {
        Invoke-RegressionPhase $suite.name 'python' @('-m', 'unittest', 'discover', '-s', $suite.directory, '-p', 'test_*.py')
    }
    Invoke-RegressionPhase 'verified-movies' 'python' @(
        'tools/parity/verified_movies.py', '--movies', $movies, '--output', (Join-Path $output 'verified-movies'))
    if ($env:XSHARP_TEST_X1_INTRO_CAPTURES) {
        $introBuild = @('build', 'tools/XSharp.X1MovieParity', '-c', 'Release', '--verbosity', 'quiet')
        if ($NoRestore) { $introBuild += '--no-restore' }
        Invoke-RegressionPhase 'intro-build' 'dotnet' $introBuild
        Invoke-RegressionPhase 'intro-partial' 'python' @(
            'tools/parity/compare_x1_intro.py', $env:XSHARP_TEST_X1_INTRO_CAPTURES, (Join-Path $output 'intro'), '--check')
    }
    else {
        $results.Add([pscustomobject]@{ name = 'intro-partial'; skipped = $true; reason = 'XSHARP_TEST_X1_INTRO_CAPTURES not configured' })
    }
    # Render tests can already use the paired normal/stepped capture tree.
    # Use its normal video for the presentation audit and both runs for the
    # independent frame-advance check. Dedicated capture paths take priority.
    $video = $env:XSHARP_TEST_X1_INTRO_VIDEO
    $frameAdvance = $env:XSHARP_TEST_X1_FRAME_ADVANCE
    $beeFirst = $beeSecond = $null
    if ($env:XSHARP_TEST_X1_BEE_PRESENTATION) {
        $beeFirst = Join-Path $env:XSHARP_TEST_X1_BEE_PRESENTATION '0'
        $beeSecond = Join-Path $env:XSHARP_TEST_X1_BEE_PRESENTATION '1'
    }
    elseif ($video -and (Test-Path -LiteralPath (Join-Path $video '0/normal/metadata.json') -PathType Leaf) -and
            (Test-Path -LiteralPath (Join-Path $video '1/normal/metadata.json') -PathType Leaf)) {
        $beeFirst = Join-Path $video '0/normal'
        $beeSecond = Join-Path $video '1/normal'
    }
    if (!$frameAdvance -and $video -and (Test-Path -LiteralPath (Join-Path $video '1/normal/metadata.json') -PathType Leaf) -and
            (Test-Path -LiteralPath (Join-Path $video '1/stepped/metadata.json') -PathType Leaf)) {
        $frameAdvance = Join-Path $video '1'
    }
    if ($beeFirst -and $env:XSHARP_TEST_X1_INTRO_CAPTURES) {
        Invoke-RegressionPhase 'intro-bee-presentation' 'python' @(
            'tools/parity/audit_x1_bee_presentation.py',
            $beeFirst, $beeSecond,
            (Join-Path $output 'intro'), '--check', 'docs/parity/x1-intro/bee-presentation.json')
    }
    else {
        $results.Add([pscustomobject]@{ name = 'intro-bee-presentation'; skipped = $true; reason = 'Requires Intro traces and both normal-speed Bee Blader captures' })
    }
    if ($frameAdvance) {
        Invoke-RegressionPhase 'intro-frame-advance' 'python' @(
            'tools/parity/compare_frame_advance.py',
            (Join-Path $frameAdvance 'normal'),
            (Join-Path $frameAdvance 'stepped'),
            '--check', 'docs/parity/x1-intro/frame-advance.json')
    }
    else {
        $results.Add([pscustomobject]@{ name = 'intro-frame-advance'; skipped = $true; reason = 'Requires the normal and stepped captures for Intro clip 1' })
    }
    if ($env:XSHARP_TEST_X1_WALL_MOVIE) {
        Invoke-RegressionPhase 'x1-wall-production' 'python' @(
            'tools/parity/run_x1_wall_replay.py', '--movie', $env:XSHARP_TEST_X1_WALL_MOVIE, '--output', (Join-Path $output 'x1-wall'))
    } else {
        Add-MovieSkip 'x1-wall-production' 'The Kuwanger wall recording is unavailable. Terrain fixtures still run.'
    }
    $iceless = Join-Path $movies 'Iceless.bk2'
    if (Test-Path -LiteralPath $iceless -PathType Leaf) {
        Invoke-RegressionPhase 'iceless-production' 'python' @('tools/parity/run_x1_validated_replay.py', '--movie', $iceless, '--output', (Join-Path $output 'iceless'))
    }
    else {
        $results.Add([pscustomobject]@{ name = 'iceless-production'; skipped = $true; reason = "External movie not found: $iceless" })
        Write-Warning 'Production Iceless replay skipped: the external movie is unavailable. Native headless clips still run; this does not establish device replay coverage.'
    }
    if ($env:XSHARP_TEST_PENGUIN_BEGIN) { $penguinBegin = $env:XSHARP_TEST_PENGUIN_BEGIN }
    if (Test-Path -LiteralPath $penguinBegin -PathType Leaf) {
        Invoke-RegressionPhase 'penguin-begin-production' 'python' @('tools/parity/run_x1_penguin_begin_replay.py', '--movie', $penguinBegin, '--output', (Join-Path $output 'penguin-begin'))
    }
    else {
        $results.Add([pscustomobject]@{ name = 'penguin-begin-production'; skipped = $true; reason = "External movie not found: $penguinBegin" })
        Write-Warning 'Production Penguin begin prefix skipped: the external movie is unavailable. Its retained fixture checks do not replace a new engine replay.'
    }
    $penguinChain = $env:XSHARP_TEST_PENGUIN_CHAIN
    if (-not $penguinChain) {
        $segments = @(
            @('Penguin Stage (capsule).bk2', 'penguin-stage-capsule'),
            @('Penguin Stage (post capsule).bk2', 'penguin-stage-post-capsule'),
            @('Penguin Stage (ride armor).bk2', 'penguin-stage-ride-armor'),
            @('Penguin Stage (ending).bk2', 'penguin-stage-ending'),
            @('Penguin Fight.bk2', 'penguin-fight')
        )
        $missing = @($segments | Where-Object { -not (Test-Path -LiteralPath (Join-Path $movies $_[0]) -PathType Leaf) })
        if ($missing.Count -eq 0) {
            $approach = Join-Path $output 'penguin-approach-reference'
            $chainArgs = @('tools/parity/chain_x1_movies.py')
            foreach ($segment in $segments[0..3]) {
                $chainArgs += @('--segment', (Join-Path $movies $segment[0]), "docs/parity/$($segment[1])/native")
            }
            Invoke-RegressionPhase 'penguin-approach-reference' 'python' ($chainArgs + @('--output', $approach))
            $penguinChain = Join-Path $output 'penguin-fight-reference'
            Invoke-RegressionPhase 'penguin-fight-reference' 'python' @(
                'tools/parity/chain_x1_movies.py', '--segment', (Join-Path $approach 'inputs.bk2'), $approach,
                '--segment', (Join-Path $movies 'Penguin Fight.bk2'), 'docs/parity/penguin-fight/native',
                '--output', $penguinChain)
        }
    }
    if ($penguinChain) {
        $chain = (Resolve-Path -LiteralPath $penguinChain).ProviderPath
        $run = Join-Path $output 'penguin-fight'
        $build = @('build', 'tools/XSharp.X1MovieParity', '-p:XSharpNativeMusicFormat=source', '--verbosity', 'quiet')
        if ($NoRestore) { $build += '--no-restore' }
        Invoke-RegressionPhase 'penguin-fight-build' 'dotnet' $build
        $player = Join-Path $repo 'tools/XSharp.X1MovieParity/bin/Debug/net9.0-windows7.0/XSharp.X1MovieParity.exe'
        $saved['XSHARP_MUTE_AUDIO'] = $env:XSHARP_MUTE_AUDIO
        $env:XSHARP_MUTE_AUDIO = '1'
        Invoke-RegressionPhase 'penguin-fight-production' $player @(
            (Join-Path $chain 'inputs.bk2'), $chain, 'XSharpDemo/Assets/Levels/Penguin.xlevel', $run,
            '--initial-camera-bounds', '--trace-actors', '--native-cadence', '--end-frame=6930',
            '--verify-recording', '--verify-snapshot-restore')
        Invoke-RegressionPhase 'penguin-fight-audit' 'python' @('tools/parity/audit_x1_penguin_fight.py', $chain, $run)
    }
    else {
        $results.Add([pscustomobject]@{ name = 'penguin-fight-production'; skipped = $true; reason = 'Recorded Penguin movies unavailable and XSHARP_TEST_PENGUIN_CHAIN not configured' })
        Write-Warning 'Penguin capsule-to-teleport replay skipped. See docs/parity/penguin-fight/README.md.'
    }
}
finally {
    foreach ($key in $saved.Keys) {
        if ($null -eq $saved[$key]) { Remove-Item -LiteralPath "Env:$key" -ErrorAction SilentlyContinue }
        else { [Environment]::SetEnvironmentVariable($key, $saved[$key], 'Process') }
    }
    ConvertTo-Json -InputObject $results.ToArray() -Depth 5 | Set-Content -LiteralPath (Join-Path $output 'phases.json') -Encoding utf8
    Pop-Location
    Write-Host "Regression evidence: $output"
}
