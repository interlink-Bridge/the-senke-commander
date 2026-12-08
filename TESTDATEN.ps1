$ErrorActionPreference = 'Stop'
$root = Join-Path $env:TEMP ('Commander64-RC1-'+[guid]::NewGuid().ToString('N'))
$a=New-Item -ItemType Directory -Path (Join-Path $root 'Quelle')
$b=New-Item -ItemType Directory -Path (Join-Path $root 'Ziel')
[IO.File]::WriteAllText((Join-Path $a.FullName 'Probe.txt'),'Commander64 RC1 test')
[IO.File]::WriteAllText((Join-Path $b.FullName 'Konflikt.txt'),'Ziel unveraendert')
[IO.File]::WriteAllText((Join-Path $a.FullName 'Konflikt.txt'),'Quelle anders')
[IO.File]::WriteAllBytes((Join-Path $a.FullName 'Leer.bin'),[byte[]]@())
$sub=New-Item -ItemType Directory -Path (Join-Path $a.FullName 'Unterordner')
[IO.File]::WriteAllText((Join-Path $sub.FullName 'Datei.txt'),'Unterordner test')
Write-Host "QUELLE: $($a.FullName)"
Write-Host "ZIEL:   $($b.FullName)"
Get-FileHash -LiteralPath (Join-Path $a.FullName 'Probe.txt'),(Join-Path $b.FullName 'Konflikt.txt')
