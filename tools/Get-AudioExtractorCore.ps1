param([string]$Destination = (Join-Path $env:LOCALAPPDATA 'XSharp\AudioExtractor\core'))
$ErrorActionPreference = 'Stop'
$destinationPath = [IO.Path]::GetFullPath($Destination)
$dll = Join-Path $destinationPath 'snes9x_libretro.dll'
if (Test-Path -LiteralPath $dll) { throw "Core already exists: $dll. Choose another destination to update it." }
New-Item -ItemType Directory -Path $destinationPath -Force | Out-Null
$archive = Join-Path $destinationPath 'snes9x_libretro.dll.zip'
$url = 'https://buildbot.libretro.com/nightly/windows/x86_64/latest/snes9x_libretro.dll.zip'
Invoke-WebRequest -Uri $url -OutFile $archive
Expand-Archive -LiteralPath $archive -DestinationPath $destinationPath
if (-not (Test-Path -LiteralPath $dll -PathType Leaf)) { throw 'Archive did not contain the expected core.' }
[pscustomobject]@{ source=$url; path=$dll; sha256=(Get-FileHash -LiteralPath $dll -Algorithm SHA256).Hash } |
    ConvertTo-Json | Set-Content -LiteralPath (Join-Path $destinationPath 'source.json') -Encoding utf8
Write-Output $dll
