# 🧠 MEMORY.md — Proyecto SistemaContable_app
> Última actualización: 2026-04-14
> Propósito: Memoria del proyecto para retomar el contexto rápidamente en cualquier sesión.

---

## 📌 Descripción General

Sistema de contabilidad de escritorio para uso universitario desarrollado en **C# Windows Forms (.NET 8)** con base de datos **SQL Server**.  
Permite gestionar cuentas contables, gestiones, períodos, asientos contables, libro diario y reportes.

---

## 🛠️ Stack Tecnológico

| Capa | Tecnología |
|------|-----------|
| Lenguaje | C# (.NET 8) |
| UI | Windows Forms (WinForms) |
| ORM | Entity Framework Core 8 (`UseSqlOutputClause(false)` por triggers) |
| Base de datos | SQL Server (`DESKTOP-0U007HU\SQLSERVER`) |
| BD nombre | `SistemaContableDB` |
| Autenticación | Manual (texto plano — uso universitario) |
| Sesión | `SessionManager` (singleton estático) |
| Estilos | `ThemeHelper.cs` (Motor de estilos centralizado) |

---

## 🗂️ Estructura del Proyecto

```
SistemaContable_app/
├── Data/
│   └── AppDbContext.cs          ← EF Core DbContext principal
├── Forms/
│   ├── frmMain.cs               ← Dashboard principal (sidebar moderno)
│   ├── frmLogin.cs              ← Inicio de sesión
│   ├── frmCuenta.cs             ← CRUD Cuentas ✅ (Agregar, Editar, Eliminar)
│   ├── frmGestion.cs            ← CRUD Gestiones
│   ├── frmPeriodo.cs            ← CRUD Períodos
│   ├── frmAsientoContable.cs    ← CRUD Asientos ✅ (Crear, Editar via frmDetalle, Eliminar)
│   ├── frmDetalleAsiento.cs     ← Ver/editar detalles + encabezado del asiento
│   ├── frmLibroDiario.cs        ← Ver/agregar entradas del diario
│   ├── frmLibroDiarioEntry.cs   ← Formulario de entrada rápida para diario
│   ├── frmReportes.cs           ← Generación de reportes
│   ├── frmUsuario.cs            ← CRUD Usuarios
│   └── BaseCrudForm.cs          ← Clase base con patrón CRUD reutilizable
├── Models/
│   ├── AsientoContable.cs       ← [Column("estado_a")], [Column("TipoAsiento")]
│   ├── DetalleAsiento.cs
│   ├── Cuenta.cs
│   ├── Periodo.cs               ← Propiedades [NotMapped]: Estado, AnioGestion
│   ├── Gestion.cs
│   ├── Usuario.cs
│   ├── LibroDiario.cs           ← Modelo proyección (no tabla)
│   └── LibroMayor.cs            ← Modelo proyección (no tabla)
├── Services/
│   ├── ThemeHelper.cs           ← Estilos: sidebar, cards, botones, gradientes
│   ├── SessionManager.cs        ← Sesión de usuario activa
│   ├── DatabaseConfig.cs        ← Cadena de conexión centralizada
│   └── [Servicios de reportes]
├── SQL/
│   ├── ApplySchemaChanges.sql   ← Alinea columnas BD con modelos C#
│   ├── FixDetalleAsientoSchema.sql
│   ├── FixConstraints.sql       ← Corrige CHK_Asiento_Estado ✅ (ya ejecutado)
│   ├── OpenPeriod.sql           ← Abre períodos cerrados (ejecutar si hay error de trigger)
│   └── 01_SeedData.sql          ← Datos iniciales
└── DOCUMENTACION_CAMBIOS.md     ← Historial de cambios técnicos
```

---

## ✅ Lo que ya está hecho

### Frontend / UI
- [x] Dashboard moderno con **sidebar oscuro** (`#0F172A`) y área de contenido
- [x] Tarjetas de resumen (Ingresos, Egresos, Balance) con gradientes
- [x] `ThemeHelper.cs` con métodos: `StyleSidebarButton`, `PaintCard`, `PaintGradientCard`
- [x] Login con autenticación contra BD y `SessionManager`

### Correcciones de bugs
- [x] **`UseSqlOutputClause(false)`** en `AsientoContable` y `DetalleAsiento` → corrige error de trigger OUTPUT
- [x] **`CHK_Asiento_Estado`** — recreado en BD para aceptar `'ACTIVO'`, `'INACTIVO'` *(script: FixConstraints.sql)*
- [x] **Lógica invertida** en `frmDetalleAsiento` — Agregar y Editar detalles ya funcionan
- [x] **`btnEditarAsiento`** — ya aparece en el panel de botones
- [x] **`OnGuardar` falso** — corregido en `frmAsientoContable`, `frmLibroDiario`, `frmDetalleAsiento`, `frmCuenta`
- [x] **`OnEditar` sin implementar** — implementado en `frmAsientoContable` y `frmCuenta`
- [x] **Columnas "Estado" y "Año Gestión"** vacías en grid de Períodos → propiedades `[NotMapped]` en `Periodo.cs`
- [x] **`frmLibroDiario` creaba asientos incompletos** → ahora asigna `EstadoA`, `TipoAsiento`, `PeriodoId`, `UsuarioId`
- [x] **TipoAsiento en mayúsculas** (`"DIARIO"`, `"EGRESO"`, etc.) para coincidir con `CHK_Asiento_Tipo`

### Base de datos
- [x] CHECK constraint `CHK_Asiento_Estado` corregido (ejecutar `FixConstraints.sql`)
- [x] `AppDbContext` con `UseSqlOutputClause(false)` para tablas con triggers

---

## 🔴 Pendiente / Por hacer

### Funcionalidad
- [x] **`btnTogglePeriodo`** en `frmPeriodo` — botón **Abrir / Cerrar** período desde la UI sin necesitar SQL
- [ ] **Código muerto a limpiar** en `frmAsientoContable`: métodos `EjecutarSpAsientoAlta`, `InsertAsientoRaw` (no se usan)
- [ ] **Código muerto a limpiar** en `frmDetalleAsiento`: `EjecutarSpAsientoUpdate` (no se usa)
- [ ] **Validación de fechas** en `frmPeriodo`: permite FechaFin == FechaInicio

### UX / Mejoras
- [ ] Aplicar estilos modernos (`ThemeHelper`) al resto de formularios (`frmCuenta`, `frmGestion`, `frmPeriodo`, etc.)
- [ ] Mostrar nombre de cuenta (no ID) en la columna "Cuenta" del grid de `frmDetalleAsiento` cuando se abra — ya usa CellFormatting pero necesita verificación visual
- [ ] `BindingList<dynamic>` en `OnEditarAsiento` → reemplazar con clase tipada para evitar errores silenciosos
- [ ] Botón en `frmPeriodo` para **abrir/cerrar período** desde la UI (sin necesitar SQL)

### Seguridad (opcional — universitario)
- [ ] Hash de contraseñas (BCrypt o SHA256) — marcado como "no prioritario" por ser proyecto universitario

---

## ⚠️ Advertencias Conocidas

| Situación | Solución |
|-----------|----------|
| Error `REGISTRO RECHAZADO: período CERRADO` | Ir a **Períodos** → seleccionar el período → clic en **🔓 Abrir / 🔒 Cerrar** |
| Error `CHK_Asiento_Estado` | Ejecutar `SQL/FixConstraints.sql` en SSMS (ya hecho) |
| Error `OUTPUT clause` con triggers | Ya corregido con `UseSqlOutputClause(false)` en AppDbContext.cs |
| Columnas vacías en grilla de Períodos | Ya corregido con propiedades `[NotMapped]` en `Periodo.cs` |

---

## 🔄 Flujo Correcto de Uso de la App

```
1. Gestiones  →  Crear gestión del año (ej: 2026, cerrado=false)
2. Períodos   →  Crear período ligado a la gestión (cerrado=false)
3. Cuentas    →  Crear catálogo de cuentas
4. Asientos   →  Crear asientos (Debe = Haber obligatorio)
5. Libro Diario → Ver movimientos / agregar rápido
6. Reportes   →  Generar al cierre
```

---

## 💾 Conexión a Base de Datos

```
Servidor : DESKTOP-0U007HU\SQLSERVER
BD       : SistemaContableDB
Auth     : Windows Integrated (o sa / musicaSQL)
Config   : Services/DatabaseConfig.cs
```
