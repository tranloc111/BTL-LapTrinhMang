param([string]$ThuMucDich = (Join-Path $PSScriptRoot 'ffmpeg'))
$ErrorActionPreference = 'Stop'
$taskTemp = Join-Path ([IO.Path]::GetTempPath()) ('nmp-ffmpeg-' + [Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $taskTemp | Out-Null
try {
    $taskUrl = 'https://www.gyan.dev/ffmpeg/builds/ffmpeg-release-essentials.zip'
    $taskZip = Join-Path $taskTemp 'ffmpeg.zip'
    Invoke-WebRequest $taskUrl -OutFile $taskZip -UseBasicParsing
    $taskChecksum = (Invoke-WebRequest ($taskUrl + '.sha256') -UseBasicParsing).Content.Trim().Split(' ')[0]
    if ((Get-FileHash $taskZip -Algorithm SHA256).Hash -ne $taskChecksum) {
        throw 'Sai SHA-256 cua goi FFmpeg.'
    }
    Expand-Archive $taskZip (Join-Path $taskTemp 'unpacked')
    $taskExe = Get-ChildItem (Join-Path $taskTemp 'unpacked') -Recurse -Filter ffmpeg.exe | Select-Object -First 1
    New-Item -ItemType Directory -Force -Path $ThuMucDich | Out-Null
    Copy-Item $taskExe.FullName (Join-Path $ThuMucDich 'ffmpeg.exe')
    $taskPackage = Split-Path (Split-Path $taskExe.FullName -Parent) -Parent
    Get-ChildItem $taskPackage -File | Copy-Item -Destination $ThuMucDich
    "Source=$taskUrl`nSHA256=$taskChecksum" | Set-Content (Join-Path $ThuMucDich 'nguon.txt')
    & (Join-Path $ThuMucDich 'ffmpeg.exe') -version | Select-Object -First 1
} finally {
    Remove-Item $taskTemp -Recurse -Force
}
