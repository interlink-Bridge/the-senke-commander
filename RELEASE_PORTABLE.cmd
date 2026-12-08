@echo off
setlocal
cd /d "%~dp0"
powershell.exe -NoProfile -File "%~dp0PACKAGE_INTERNAL.ps1"
set "RC=%ERRORLEVEL%"
if not "%RC%"=="0" (
 echo PACKAGE_FAILED
 echo If script execution is blocked, consult the local policy and administrator.
 echo For an authorized one-time execution of the verified script only:
 echo powershell.exe -NoProfile -ExecutionPolicy Bypass -File ".\PACKAGE_INTERNAL.ps1"
) else (
 echo PACKAGE_OK
)
pause
exit /b %RC%
