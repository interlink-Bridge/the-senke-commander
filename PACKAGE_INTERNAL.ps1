$ErrorActionPreference = 'Stop'
Set-Location -LiteralPath $PSScriptRoot
try {
 $exe = Join-Path $PSScriptRoot 'TSC64.exe'
 $b = [IO.File]::ReadAllBytes($exe)
 if ($b.Length -lt 64 -or [BitConverter]::ToUInt16($b,0) -ne 23117) { throw 'Invalid DOS header' }
 $o = [BitConverter]::ToInt32($b,60)
 if ($o -lt 64 -or $o -gt ($b.Length-26)) { throw 'Invalid PE offset' }
 if ([BitConverter]::ToUInt32($b,$o) -ne 17744 -or [BitConverter]::ToUInt16($b,$o+4) -ne 34404 -or [BitConverter]::ToUInt16($b,$o+24) -ne 523) { throw 'Not AMD64 PE32+' }
 $v = [Diagnostics.FileVersionInfo]::GetVersionInfo($exe)
 if ($v.FileVersion -ne '1.0.0.5' -or $v.ProductVersion -ne '1.0.0') { throw 'Unexpected version; rebuild final source first' }
 $out = Join-Path $PSScriptRoot 'TSC_v1_0_WINDOWS_X64'
 $zip = "$out.zip"
 if ((Test-Path -LiteralPath $out) -or (Test-Path -LiteralPath $zip)) { throw 'Output exists; preserve or remove it manually first' }
 $names = @('TSC64.exe','README_DE.txt','README_EN.txt','NOTICE.txt','LICENSE.txt')
 foreach ($n in $names) { if (!(Test-Path -LiteralPath $n -PathType Leaf)) { throw "Missing $n" } }
 New-Item -ItemType Directory -Path $out | Out-Null
 foreach ($n in $names) { Copy-Item -LiteralPath $n -Destination $out }
 $lines = foreach ($n in $names) { $h=Get-FileHash -LiteralPath (Join-Path $out $n) -Algorithm SHA256; "$($h.Hash.ToLowerInvariant())  $n" }
 $lines | Set-Content -LiteralPath (Join-Path $out 'SHA256SUMS.txt') -Encoding ASCII
 Compress-Archive -LiteralPath $out -DestinationPath $zip
 $hash = (Get-FileHash -LiteralPath $zip -Algorithm SHA256).Hash.ToLowerInvariant()
 Write-Output "ZIP_SHA256=$hash"
 Write-Output "ZIP=$zip"
 exit 0
} catch { Write-Error -ErrorAction Continue $_; exit 1 }
