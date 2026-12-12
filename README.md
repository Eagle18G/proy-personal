# SistemaContableApp

Aplicación de escritorio en Windows Forms (.NET 9 + Entity Framework Core) para la gestión de un sistema contable: asientos contables, libro diario y mayor, catálogo de cuentas, períodos/gestiones, reportes y usuarios, sobre SQL Server.

> Este repositorio publica únicamente este proyecto, en la carpeta [`SistemaContableApp/`](SistemaContableApp/). El resto de mis proyectos personales se mantiene solo en local.

## Requisitos

- .NET 9.0 o superior
- SQL Server o SQL Server Express
- Visual Studio 2022 o VS Code con extensiones de C#

## Ejecución

```powershell
cd SistemaContableApp
dotnet build
dotnet run
```

La cadena de conexión usa **Windows Authentication** por defecto (sin contraseñas en el código). Para personalizarla, creá `appsettings.json` a partir de `appsettings.Example.json` o definí la variable de entorno `DB_CONNECTION`. `appsettings.json` está ignorado por git.

Los scripts SQL de creación y datos de la base están en `SistemaContableApp/Database/SQL/`. La estructura completa del proyecto y la documentación de desarrollo están en el [README de la carpeta](SistemaContableApp/README.md).

## Convenciones del repositorio

- Nada de `bin/`/`obj/`, `appsettings.json` ni archivos de usuario de Visual Studio versionados: están ignorados (`.gitignore` raíz y de la carpeta).
- Mensajes de commit con formato Conventional Commits (`feat:`, `docs:`, `chore:`, `fix:`). Ver [CONTRIBUTING.md](CONTRIBUTING.md).
- Licencia MIT (ver [LICENSE](LICENSE)).
