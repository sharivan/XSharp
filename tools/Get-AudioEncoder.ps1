param([string]$Destination = "$env:LOCALAPPDATA\XSharp\AudioExtractor\ffmpeg")
$ErrorActionPreference = 'Stop'
if (Get-ChildItem -LiteralPath $Destination -Filter ffmpeg.exe -Recurse -ErrorAction SilentlyContinue) { Write-Host 'FFmpeg is already installed.'; return }
$url='https://www.gyan.dev/ffmpeg/builds/ffmpeg-release-essentials.zip'
$archive=Join-Path ([IO.Path]::GetTempPath()) ('xsharp-ffmpeg-'+[guid]::NewGuid().ToString('N')+'.zip')
try {
    Invoke-WebRequest $url -OutFile $archive
    [IO.Directory]::CreateDirectory([IO.Path]::GetFullPath($Destination)) | Out-Null
    Expand-Archive -LiteralPath $archive -DestinationPath $Destination
    $source=[pscustomobject]@{url=$url;archiveSha256=(Get-FileHash -LiteralPath $archive -Algorithm SHA256).Hash}
    [IO.File]::WriteAllText((Join-Path $Destination 'source.json'),($source|ConvertTo-Json),(New-Object Text.UTF8Encoding($false)))
} finally { if (Test-Path -LiteralPath $archive) { Remove-Item -LiteralPath $archive } }
# External encoder only. FFmpeg's own build/license files remain in Destination.
