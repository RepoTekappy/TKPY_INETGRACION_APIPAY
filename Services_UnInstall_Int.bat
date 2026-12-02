@echo off
echo desinstalando VyV Servicio Integracion OMS
echo ---------------------------------------------------
cd C:\Windows\Microsoft.NET\Framework\v4.0.30319
InstallUtil /u %~dp0\Tekappy_APPS.exe

pause

if ERRORLEVEL 1 goto error
exit
:error
echo There was a problem

:norerr
echo ---------------------------------------------------
echo Listo.
pause
