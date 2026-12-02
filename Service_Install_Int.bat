@echo off
echo Instalando VyV Servicio Integracion OMS
echo ---------------------------------------------------

cd C:\Windows\Microsoft.NET\Framework\v4.0.30319

InstallUtil /i %~dp0\Tekappy_APPS.exe

if ERRORLEVEL 1 goto error
echo ---------------------------------------------------
echo Listo.
pause
exit
:error
echo There was a problem
pause

