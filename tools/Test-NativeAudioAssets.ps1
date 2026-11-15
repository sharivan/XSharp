param([string]$Root, [string]$Report, [ValidateSet('X1','X2','X3')][string]$OnlyGame, [string]$Ffmpeg)
$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot -Parent
if (!$Root) { $Root = Join-Path $repo 'XSharp\Assets\Sounds\Native' }
if (!$Ffmpeg) { $Ffmpeg = (Get-ChildItem -LiteralPath (Join-Path $env:LOCALAPPDATA 'XSharp\AudioExtractor\ffmpeg') -Recurse -Filter ffmpeg.exe | Select-Object -First 1).FullName }
$arguments = @((Join-Path $repo 'AudioExtractor\bin\Release\net9.0\XSharp.Tools.Audio.dll'), '--verify-assets', [IO.Path]::GetFullPath($Root), '--ffmpeg', $Ffmpeg)
if ($Report) { $arguments += @('--report', [IO.Path]::GetFullPath($Report)) }
if ($OnlyGame) { $arguments += @('--game', $OnlyGame) }
& dotnet @arguments
if ($LASTEXITCODE -ne 0) { throw 'Native audio validation failed.' }
