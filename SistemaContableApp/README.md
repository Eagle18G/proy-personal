# Sistema Contable - Estructura del Proyecto

Aplicación de escritorio en Windows Forms con Entity Framework Core para gestión de un sistema contable.

## 📁 Estructura del Proyecto

```
SistemaContable_App/
├── src/                          # Código fuente principal
│   ├── Core/                     # Archivos principales de la aplicación
│   │   ├── Program.cs            # Punto de entrada
│   │   ├── Form1.cs              # Formulario principal
│   │   └── frmLogin.cs           # Formulario de login
│   │
│   ├── Forms/                    # Formularios Windows Forms
│   │   ├── frmAsientoContable.cs
│   │   ├── frmCuenta.cs
│   │   ├── frmLibroDiario.cs
│   │   ├── frmGestion.cs
│   │   ├── frmReportes.cs
│   │   ├── frmUsuario.cs
│   │   ├── frmPeriodo.cs
│   │   ├── BaseCrudForm.cs       # Clase base para formularios CRUD
│   │   ├── EntityEditorForm.cs   # Editor genérico de entidades
│   │   └── [Designer files]
│   │
│   ├── Models/                   # Modelos de datos (entidades)
│   │   ├── AsientoContable.cs
│   │   ├── BalanceApertura.cs
│   │   ├── Cuenta.cs
│   │   ├── DetalleAsiento.cs
│   │   ├── Gestion.cs
│   │   ├── LibroDiario.cs
│   │   ├── LibroMayor.cs
│   │   ├── Periodo.cs
│   │   ├── Usuario.cs
│   │   └── UsuarioActual.cs
│   │
│   ├── Data/                     # Contexto de base de datos
│   │   └── AppDbContext.cs       # DbContext principal
│   │
│   ├── Services/                 # Servicios y lógica de negocio
│   │   ├── AsientosReportService.cs
│   │   ├── BalanceAperturaReportService.cs
│   │   ├── CuentasReportService.cs
│   │   ├── DatabaseConfig.cs
│   │   ├── DbInitializer.cs
│   │   ├── LibroDiarioReportService.cs
│   │   ├── LibroMayorReportService.cs
│   │   ├── ReportService.cs
│   │   ├── SessionManager.cs
│   │   └── ThemeHelper.cs
│   │
│   └── Migrations/               # Migraciones de Entity Framework
│       ├── 20260319143825_InitialCreate.cs
│       ├── 20260319143825_InitialCreate.Designer.cs
│       └── AppDbContextModelSnapshot.cs
│
├── Database/                      # Scripts de base de datos
│   └── SQL/
│       ├── EntregaFinal/         # Entregas finales de SQL
│       │   ├── 1-CreacionTablas.sql
│       │   ├── 2-Restricciones.sql
│       │   ├── 3-ProcedimientosYTriggers.sql
│       │   ├── 4-VistasIndicesYSeguridad.sql
│       │   └── GenerarBaseDeDatos.bat
│       ├── 01_SeedData.sql
│       ├── ApplySchemaChanges.sql
│       ├── FixConstraints.sql
│       ├── FixDetalleAsientoSchema.sql
│       └── OpenPeriod.sql
│
├── Documentation/                # Documentación del proyecto
│   ├── DOCUMENTACION_CAMBIOS.md  # Registro de cambios
│   ├── MEMORY.md                 # Notas internas
│   └── sp_Asiento_Alta.txt       # Documentación de procedimientos
│
├── bin/                          # Archivos compilados (auto-generado)
├── obj/                          # Archivos intermedios (auto-generado)
│
├── SistemaContable_app.csproj    # Archivo de proyecto
├── SistemaContable_app.csproj.user
└── SistemaContable_app.sln       # Solución

```

## 🚀 Guía Rápida

### Requisitos
- .NET 9.0 o superior
- SQL Server o SQL Server Express
- Visual Studio 2022 o VS Code con extensiones C#

### Compilar
```bash
dotnet build
```

### Ejecutar
```bash
dotnet run
```

### Migraciones (Entity Framework)
```bash
# Crear nueva migración
dotnet ef migrations add NombreMigracion

# Aplicar migraciones
dotnet ef database update
```

## 🔒 Seguridad y Configuración

Para evitar subir información sensible al repositorio, la cadena de conexión se maneja de forma segura:

1. **Localmente**: El sistema utiliza **Windows Authentication** por defecto, lo que no requiere contraseñas en el código.
2. **Personalización**: Si necesitas usar SQL Server Authentication, **NO** edites `DatabaseConfig.cs`. En su lugar:
   - Crea un archivo `appsettings.json` basado en `appsettings.Example.json`.
   - O configura una variable de entorno `DB_CONNECTION` con tu cadena de conexión completa.

El archivo `appsettings.json` está incluido en `.gitignore` para prevenir que tus credenciales se suban a GitHub.

## 📝 Notas de Desarrollo

- Los modelos se encuentran en `src/Models/`
- Los formularios están en `src/Forms/`
- Los servicios de negocio en `src/Services/`
- Los scripts SQL en `Database/SQL/`

---

Última actualización: 23 de abril de 2026
