# Guía Rápida: Implementar Sistema de Validación

## 🚀 Inicio Rápido (5 minutos)

### 1. Copiar los Archivos

Los siguientes archivos ya están en `src/Services/`:
- `ValidationLevel.cs`
- `ValidationMessage.cs`
- `SmartValidationDialog.cs`
- `AccountingValidator.cs`
- `PrerequisiteValidator.cs`
- `DataValidator.cs`
- `BusinessValidator.cs`

### 2. Actualizar tu Formulario

Abre tu formulario (ej: `frmAsientoContable.cs`) y agrega:

```csharp
using SistemaContable_app.Services;
using SistemaContable_app.Data;

public partial class frmAsientoContable : Form
{
    private AppDbContext dbContext;
    
    // Instancias de validadores
    private PrerequisiteValidator prerequisiteValidator;
    private DataValidator dataValidator;
    private BusinessValidator businessValidator;

    public frmAsientoContable(AppDbContext context)
    {
        InitializeComponent();
        dbContext = context;
        
        // Inicializar validadores
        prerequisiteValidator = new PrerequisiteValidator(dbContext);
        dataValidator = new DataValidator();
        businessValidator = new BusinessValidator(dbContext);
    }
}
```

### 3. Validar al Guardar

```csharp
private void btnGuardar_Click(object sender, EventArgs e)
{
    // 1. Validar pre-requisitos
    var prereqError = prerequisiteValidator.ValidatePrerequisites(null);
    if (prereqError != null)
    {
        prerequisiteValidator.ShowValidationDialog(prereqError);
        return;
    }

    // 2. Validar datos
    var dateError = dataValidator.ValidateDate(txtFecha.Text, "Fecha", txtFecha);
    if (dateError != null)
    {
        dataValidator.ShowValidationDialog(dateError);
        return;
    }

    // 3. Validar negocio
    decimal.TryParse(txtMontoDebe.Text, out var debe);
    decimal.TryParse(txtMontoHaber.Text, out var haber);
    
    var balanceError = businessValidator.ValidateAsientoBalance(debe, haber);
    if (balanceError != null)
    {
        businessValidator.ShowValidationDialog(balanceError);
        return;
    }

    // Guardar si todo pasó
    GuardarAsiento();
}
```

## 📋 Checklist de Implementación

Para cada formulario importante:

- [ ] Agregar `using SistemaContable_app.Services;`
- [ ] Declarar validadores como campos
- [ ] Inicializar validadores en constructor
- [ ] Validar en evento btnGuardar_Click
- [ ] Validar en eventos TextChanged (opcional, para validación en tiempo real)
- [ ] Proporcionar `SourceControl` a cada validación
- [ ] Probar que el foco vuelva al control problemático

## 🔍 Ejemplos Rápidos por Formulario

### frmCuenta.cs - Agregar Cuenta

```csharp
private void btnGuardar_Click(object sender, EventArgs e)
{
    // Validar nombre de cuenta
    var nameError = dataValidator.ValidateTextLength(
        txtNombre.Text, 
        "Nombre", 
        3, 
        50, 
        txtNombre
    );
    if (nameError != null) { dataValidator.ShowValidationDialog(nameError); return; }

    // Validar código único
    var codeError = dataValidator.ValidateUnique(
        txtCodigo.Text, 
        "Código", 
        (code) => dbContext.Cuentas.Any(c => c.Codigo == code),
        txtCodigo
    );
    if (codeError != null) { dataValidator.ShowValidationDialog(codeError); return; }

    GuardarCuenta();
}
```

### frmPeriodo.cs - Abrir Período

```csharp
private void btnAbrir_Click(object sender, EventArgs e)
{
    // Validar período no existe
    var prereq = prerequisiteValidator.ValidatePrerequisites(null);
    if (prereq != null) { prerequisiteValidator.ShowValidationDialog(prereq); return; }

    // Validar fechas
    DateTime.TryParse(txtFechaInicio.Text, out var inicio);
    DateTime.TryParse(txtFechaFin.Text, out var fin);

    var dateError = dataValidator.ValidateDateRange(inicio, inicio, fin, "Fecha Inicio", txtFechaInicio);
    if (dateError != null) { dataValidator.ShowValidationDialog(dateError); return; }

    AbrirPeriodo();
}
```

### frmUsuario.cs - Registrar Usuario

```csharp
private void btnRegistrar_Click(object sender, EventArgs e)
{
    // Validar email
    var emailError = dataValidator.ValidateEmail(txtEmail.Text, txtEmail);
    if (emailError != null) { dataValidator.ShowValidationDialog(emailError); return; }

    // Validar usuario único
    var userError = dataValidator.ValidateUnique(
        txtUsuario.Text,
        "Usuario",
        (user) => dbContext.Usuarios.Any(u => u.NombreUsuario == user),
        txtUsuario
    );
    if (userError != null) { dataValidator.ShowValidationDialog(userError); return; }

    RegistrarUsuario();
}
```

## 🎯 Validaciones Más Comunes

### Número Positivo
```csharp
var error = dataValidator.ValidatePositiveNumber(txtMonto.Text, "Monto", txtMonto);
```

### Fecha Válida
```csharp
var error = dataValidator.ValidateDate(txtFecha.Text, "Fecha", txtFecha);
```

### Rango de Fechas
```csharp
DateTime.TryParse(txtFecha.Text, out var fecha);
var error = dataValidator.ValidateDateRange(
    fecha, 
    new DateTime(2026, 01, 01), 
    new DateTime(2026, 12, 31), 
    "Fecha", 
    txtFecha
);
```

### Texto con Longitud
```csharp
var error = dataValidator.ValidateTextLength(
    txtDescripcion.Text, 
    "Descripción", 
    5, 
    200, 
    txtDescripcion
);
```

### Asiento Balanceado
```csharp
decimal.TryParse(txtDebe.Text, out var debe);
decimal.TryParse(txtHaber.Text, out var haber);
var error = businessValidator.ValidateAsientoBalance(debe, haber);
```

### Valor Único
```csharp
var error = dataValidator.ValidateUnique(
    txtCodigo.Text,
    "Código",
    (cod) => dbContext.Cuentas.Any(c => c.Codigo == cod),
    txtCodigo
);
```

## 🔔 Validación en Tiempo Real

Para validar mientras el usuario digita:

```csharp
public frmCuenta(AppDbContext context)
{
    InitializeComponent();
    dbContext = context;
    dataValidator = new DataValidator();
    
    // Validar monto en tiempo real
    txtMonto.TextChanged += (s, e) =>
    {
        var error = dataValidator.ValidatePositiveNumber(
            txtMonto.Text, 
            "Monto", 
            txtMonto
        );
        
        if (error != null)
        {
            txtMonto.BackColor = Color.FromArgb(255, 224, 224); // Rojo claro
            btnGuardar.Enabled = false;
        }
        else
        {
            txtMonto.BackColor = Color.White;
            btnGuardar.Enabled = true;
        }
    };
}
```

## ⚠️ Errores Comunes

### ❌ Olvidar pasar SourceControl
```csharp
// MAL - el foco no vuelve
var error = dataValidator.ValidateDate(txtFecha.Text, "Fecha");

// BIEN - foco vuelve a txtFecha
var error = dataValidator.ValidateDate(txtFecha.Text, "Fecha", txtFecha);
```

### ❌ Continuar sin validar todos los niveles
```csharp
// MAL - valida pero no detiene
if (dataError != null) dataValidator.ShowValidationDialog(dataError);
// ... continúa validando...

// BIEN - detiene si hay error
if (dataError != null)
{
    dataValidator.ShowValidationDialog(dataError);
    return;  // ← Detiene aquí
}
```

### ❌ No pasar DbContext a BusinessValidator
```csharp
// MAL - BusinessValidator necesita DbContext
businessValidator = new BusinessValidator(null);

// BIEN
businessValidator = new BusinessValidator(dbContext);
```

## 📊 Orden de Validación Correcto

```
1. Pre-requisitos    → Si falla, detener
   ↓
2. Datos             → Si falla, detener
   ↓
3. Negocio           → Si falla, detener
   ↓
4. Guardar datos
```

## 🧪 Probar el Sistema

1. Abre el formulario
2. Intenta guardar sin llenar campos
3. Aparece ventana emergente con error
4. Haces clic "Entendido"
5. El foco vuelve al campo problemático ✓

## 📞 Soporte

- Revisa `VALIDATION_SYSTEM_GUIDE.md` para documentación completa
- Revisa `ValidationExampleUsage.cs` para más ejemplos
- Revisa `ValidationSystemTests.cs` para casos de prueba

---

**Tip:** Copia este archivo y úsalo como referencia mientras implementas.
