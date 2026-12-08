@echo off
setlocal
cd /d "%~dp0"
set "CSC=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" (
 echo ERROR: 64-bit .NET Framework compiler not found.
 pause
 exit /b 1
)
powershell -NoProfile -Command "$p=Join-Path (Get-Location) 'TSC64.exe'; if(Test-Path -LiteralPath $p){try{$f=[IO.File]::Open($p,[IO.FileMode]::Open,[IO.FileAccess]::ReadWrite,[IO.FileShare]::None);$f.Dispose()}catch{exit 1}}"
if errorlevel 1 (
 echo BUILD_BLOCKED: Close TSC64.exe and retry. / TSC64.exe schliessen und erneut starten.
 pause
 exit /b 1
)
"%CSC%" /nologo /warnaserror+ /codepage:65001 /target:winexe /platform:x64 /optimize+ /out:TSC64.exe /win32icon:TSC.ico /resource:TSC.png,TSC.Brand.png /reference:System.dll /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:Microsoft.VisualBasic.dll /reference:System.IO.Compression.dll /reference:System.IO.Compression.FileSystem.dll Commander64.cs RetroZip.cs RetroTools.cs RetroDialog.cs WindowsPathResolver.cs RetroExplore.cs RetroSession.cs RetroDrive.cs RetroTransfer.cs RetroNavigation.cs AssemblyInfo.cs RetroIdentity.cs Lang.cs
if errorlevel 1 (
 echo BUILD_FAILED
 pause
 exit /b 1
)
echo BUILD_X64_OK
pause
