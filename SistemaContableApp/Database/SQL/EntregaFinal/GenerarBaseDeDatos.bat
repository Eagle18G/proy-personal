@echo off
echo ========================================================
echo   Generacion Automatizada de Base de Datos Contable
echo ========================================================
echo.
echo Ejecutando scripts T-SQL usando SQLCMD...
echo.

sqlcmd -E -S local -i "1-CreacionTablas.sql"
if %errorlevel% neq 0 goto error

sqlcmd -E -S local -i "2-Restricciones.sql"
if %errorlevel% neq 0 goto error

sqlcmd -E -S local -i "3-ProcedimientosYTriggers.sql"
if %errorlevel% neq 0 goto error

sqlcmd -E -S local -i "4-VistasIndicesYSeguridad.sql"
if %errorlevel% neq 0 goto error

echo.
echo ========================================================
echo EXITOSO: Base de datos construida correctamente.
echo ========================================================
pause
goto end

:error
echo.
echo [ERROR] Ocurrio un problema ejecutando los scripts. Revise su conexion SQL.
pause

:end
