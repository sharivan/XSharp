param(
    [string]$Rom,
    [string]$NativeRoot,
    [string]$Core = "$env:LOCALAPPDATA\XSharp\AudioExtractor\core\snes9x_libretro.dll",
    [string]$Ffmpeg,
    [string]$ExtractorAssembly,
    [string]$NameMap
)
# Compatibility entry point; the reusable repair also handles X2.
& (Join-Path $PSScriptRoot 'Repair-CapsuleTheme.ps1') -Game X3 @PSBoundParameters
