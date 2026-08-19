@echo off
cd /d "%~dp0PermisosTrabajo"
echo Compilando el proyecto...
dotnet build > "%~dp0build_log.txt" 2>&1
set BUILD_RESULT=%errorlevel%
type "%~dp0build_log.txt"
echo.
if %BUILD_RESULT%==0 (
    echo Compilo OK. Actualizando base de datos...
    dotnet ef database update > "%~dp0update_log.txt" 2>&1
    type "%~dp0update_log.txt"
) else (
    echo.
    echo ATENCION: La compilacion fallo. Revisa build_log.txt en la carpeta PermisosTrabajo.
)
echo.
echo Listo. Presiona una tecla para cerrar.
pause >nul
