# 🎯 Cheat Sheet - Sistema de Validación

## ⚡ Referencia Rápida de Códigos

### Setup (En el constructor)
```csharp
using SistemaContable_app.Services;
using SistemaContable_app.Data;

private PrerequisiteValidator prerequisiteValidator;
private DataValidator dataValidator;
private BusinessValidator businessValidator;

public frmMiFormulario(AppDbContext dbContext)
{
    InitializeComponent();
    prerequisiteValidator = new PrerequisiteValidator(dbContext);
    dataValidator = new DataValidator();
    businessValidator = new BusinessValidator(dbContext);
}
```

---

## 📋 Validaciones Más Usadas

### 1. Número Positivo
```csharp
var error = dataValidator.ValidatePositiveNumber(txtMonto.Text, "Monto", txtMonto);
if (error != null) { dataValidator.ShowValidationDialog(error); return; }
```

### 2. Fecha Válida
```csharp
var error = dataValidator.ValidateDate(txtFecha.Text, "Fecha", txtFecha);
if (error != null) { dataValidator.ShowValidationDialog(error); return; }
```

### 3. Texto con Longitud
```csharp
var error = dataValidator.ValidateTextLength(txtNombre.Text, "Nombre", 3, 50, txtNombre);
if (error != null) { dataValidator.ShowValidationDialog(error); return; }
```

### 4. Asiento Balanceado
```csharp
decimal.TryParse(txtDebe.Text, out var debe);
decimal.TryParse(txtHaber.Text, out var haber);
var error = businessValidator.ValidateAsientoBalance(debe, haber);
if (error != null) { businessValidator.ShowValidationDialog(error); return; }
```

### 5. Valor Único
```csharp
var error = dataValidator.ValidateUnique(
    txtCodigo.Text, 
    "Código",
    (c) => dbContext.Cuentas.Any(x => x.Codigo == c),
    txtCodigo
);
if (error != null) { dataValidator.ShowValidationDialog(error); return; }
```

### 6. Email
```csharp
var error = dataValidator.ValidateEmail(txtEmail.Text, txtEmail);
if (error != null) { dataValidator.ShowValidationDialog(error); return; }
```

### 7. Período Abierto
```csharp
var error = prerequisiteValidator.ValidateOpenPeriod();
if (error != null) { prerequisiteValidator.ShowValidationDialog(error); return; }
```

### 8. Rango de Números
```csharp
var error = dataValidator.ValidateNumberRange(50, 0, 100, "Porcentaje", txtPorcentaje);
if (error != null) { dataValidator.ShowValidationDialog(error); return; }
```

---

## 🔗 Patrón Completo de Validación

```csharp
private void btnGuardar_Click(object sender, EventArgs e)
{
    // PASO 1: Pre-requisitos
    var prereq = prerequisiteValidator.ValidatePrerequisites(null);
    if (prereq != null) { prerequisiteValidator.ShowValidationDialog(prereq); return; }

    // PASO 2: Validar cada campo
    var dateError = dataValidator.ValidateDate(txtFecha.Text, "Fecha", txtFecha);
    if (dateError != null) { dataValidator.ShowValidationDialog(dateError); return; }

    var montoError = dataValidator.ValidatePositiveNumber(txtMonto.Text, "Monto", txtMonto);
    if (montoError != null) { dataValidator.ShowValidationDialog(montoError); return; }

    var descError = dataValidator.ValidateTextLength(txtDesc.Text, "Descripción", 5, 200, txtDesc);
    if (descError != null) { dataValidator.ShowValidationDialog(descError); return; }

    // PASO 3: Validar negocio
    decimal.TryParse(txtDebe.Text, out var debe);
    decimal.TryParse(txtHaber.Text, out var haber);
    var balanceError = businessValidator.ValidateAsientoBalance(debe, haber);
    if (balanceError != null) { businessValidator.ShowValidationDialog(balanceError); return; }

    // PASO 4: Si todo OK, guardar
    GuardarAsiento();
}
```

---

## 🎨 Validación en Tiempo Real

```csharp
public void InitializeRealTimeValidation()
{
    // Validar monto mientras digita
    txtMonto.TextChanged += (s, e) =>
    {
        var error = dataValidator.ValidatePositiveNumber(txtMonto.Text, "Monto", txtMonto);
        
        if (error != null)
        {
            txtMonto.BackColor = System.Drawing.Color.FromArgb(255, 224, 224);
            btnGuardar.Enabled = false;
        }
        else
        {
            txtMonto.BackColor = System.Drawing.Color.White;
            btnGuardar.Enabled = true;
        }
    };

    // Validar fecha mientras digita
    txtFecha.TextChanged += (s, e) =>
    {
        var error = dataValidator.ValidateDate(txtFecha.Text, "Fecha", txtFecha);
        txtFecha.BackColor = error != null 
            ? System.Drawing.Color.FromArgb(255, 224, 224)
            : System.Drawing.Color.White;
    };
}
```

---

## 📊 Códigos de Error (Para Tracking)

| Nivel | Código | Significado |
|-------|--------|-------------|
| **PRE** | PRE_NO_PERIOD | Sin período abierto |
| | PRE_NO_COAS | Sin plan de cuentas |
| | PRE_NO_USER | Sin usuario activo |
| | PRE_INVALID_GESTION | Gestión inválida |
| **DATA** | DATA_EMPTY | Campo vacío |
| | DATA_NOT_NUMERIC | No es número |
| | DATA_NOT_POSITIVE | Número negativo/cero |
| | DATA_INVALID_DATE | Fecha inválida |
| | DATA_DATE_OUT_OF_RANGE | Fecha fuera de rango |
| | DATA_TEXT_TOO_SHORT | Texto muy corto |
| | DATA_TEXT_TOO_LONG | Texto muy largo |
| | DATA_INVALID_EMAIL | Email inválido |
| | DATA_DUPLICATE | Valor duplicado |
| | DATA_OUT_OF_RANGE | Valor fuera de rango |
| | DATA_INVALID_CHARS | Caracteres especiales |
| **BUS** | BUS_UNBALANCED_ENTRY | Asiento desbalanceado |
| | BUS_ACCOUNT_NOT_FOUND | Cuenta no existe |
| | BUS_INVALID_ACCOUNT_TYPE | Tipo de cuenta incorrecto |
| | BUS_NEGATIVE_BALANCE | Saldo negativo |
| | BUS_NO_PERIOD_FOR_DATE | Sin período para fecha |
| | BUS_PERIOD_CLOSED | Período cerrado |
| | BUS_DUPLICATE_ENTRY | Asiento duplicado |
| | BUS_MIN_LINES | Menos de 2 líneas |
| | BUS_ACCOUNT_RESTRICTION | Restricción de movimiento |

---

## 🚨 Errores Comunes

### ❌ MALO - Olvidar SourceControl
```csharp
var error = dataValidator.ValidateDate(txtFecha.Text, "Fecha");
// El foco NO vuelve
```

### ✅ BIEN - Con SourceControl
```csharp
var error = dataValidator.ValidateDate(txtFecha.Text, "Fecha", txtFecha);
// El foco vuelve a txtFecha ✓
```

### ❌ MALO - No detener en error
```csharp
if (dataError != null) dataValidator.ShowValidationDialog(dataError);
// Continúa validando...
var montoError = dataValidator.ValidatePositiveNumber(txtMonto.Text, "Monto", txtMonto);
```

### ✅ BIEN - Detener en primer error
```csharp
if (dataError != null) { dataValidator.ShowValidationDialog(dataError); return; }
// Se detiene aquí ✓
```

---

## 🔍 Debugging

### Ver mensaje de error en consola
```csharp
var error = dataValidator.ValidateDate(txtFecha.Text, "Fecha", txtFecha);
if (error != null)
{
    Console.WriteLine($"Código: {error.Code}");
    Console.WriteLine($"Mensaje: {error.Message}");
    Console.WriteLine($"Detalles: {error.TechnicalDetails}");
}
```

### Verificar si control tiene foco
```csharp
if (txtMonto.Focused)
{
    Console.WriteLine("txtMonto tiene el foco");
}
```

---

## 📝 Plantilla de Formulario Básico

```csharp
using SistemaContable_app.Services;
using SistemaContable_app.Data;

public partial class frmNuevoFormulario : Form
{
    private AppDbContext dbContext;
    private PrerequisiteValidator prerequisiteValidator;
    private DataValidator dataValidator;
    private BusinessValidator businessValidator;

    public frmNuevoFormulario(AppDbContext context)
    {
        InitializeComponent();
        dbContext = context;
        
        // Inicializar validadores
        prerequisiteValidator = new PrerequisiteValidator(dbContext);
        dataValidator = new DataValidator();
        businessValidator = new BusinessValidator(dbContext);
    }

    private void btnGuardar_Click(object sender, EventArgs e)
    {
        // Validar pre-requisitos
        if (!prerequisiteValidator.ValidateAndShow(null)) return;

        // Validar datos
        var error1 = dataValidator.ValidateDate(txtFecha.Text, "Fecha", txtFecha);
        if (error1 != null) { dataValidator.ShowValidationDialog(error1); return; }

        var error2 = dataValidator.ValidatePositiveNumber(txtMonto.Text, "Monto", txtMonto);
        if (error2 != null) { dataValidator.ShowValidationDialog(error2); return; }

        // Validar negocio
        decimal.TryParse(txtMonto.Text, out var monto);
        var error3 = businessValidator.ValidateAccountBalance(cuentaId, -monto);
        if (error3 != null) { businessValidator.ShowValidationDialog(error3); return; }

        // Guardar
        GuardarDatos();
    }

    private void GuardarDatos()
    {
        // ... Tu código de guardado ...
        MessageBox.Show("✓ Datos guardados exitosamente.", "Éxito", 
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
```

---

## 🎯 Orden de Validación

**NUNCA hacer esto:**
```csharp
// ❌ INCORRECTO
var errorNegocio = businessValidator.ValidateAsientoBalance(...); // Primero!
var errorDatos = dataValidator.ValidateDate(...); // Segundo
var errorPrereq = prerequisiteValidator.ValidateOpenPeriod(); // Último
```

**SIEMPRE hacer esto:**
```csharp
// ✅ CORRECTO
var errorPrereq = prerequisiteValidator.ValidateOpenPeriod(); // Primero
if (errorPrereq != null) { prerequisiteValidator.ShowValidationDialog(errorPrereq); return; }

var errorDatos = dataValidator.ValidateDate(...); // Segundo
if (errorDatos != null) { dataValidator.ShowValidationDialog(errorDatos); return; }

var errorNegocio = businessValidator.ValidateAsientoBalance(...); // Tercero
if (errorNegocio != null) { businessValidator.ShowValidationDialog(errorNegocio); return; }
```

---

## 📌 Casos de Uso por Formulario

### frmAsientoContable
```csharp
prerequisiteValidator.ValidateOpenPeriod();      // ¿Período abierto?
prerequisiteValidator.ValidateChartOfAccounts(); // ¿Plan de cuentas?
dataValidator.ValidateDate(fecha);               // ¿Fecha válida?
dataValidator.ValidatePositiveNumber(monto);    // ¿Monto > 0?
businessValidator.ValidateAsientoBalance();      // ¿Cuadra?
businessValidator.ValidatePeriodForDate(fecha);  // ¿Período OK para fecha?
```

### frmCuenta
```csharp
dataValidator.ValidateTextLength(nombre);       // ¿Nombre OK?
dataValidator.ValidateUnique(codigo);           // ¿Código único?
dataValidator.ValidatePositiveNumber(saldo);   // ¿Saldo válido?
businessValidator.ValidateAccountType();        // ¿Tipo válido?
```

### frmUsuario
```csharp
dataValidator.ValidateEmail(email);             // ¿Email válido?
dataValidator.ValidateUnique(usuario);          // ¿Usuario único?
dataValidator.ValidateTextLength(password, 6, 20); // ¿Contraseña OK?
```

### frmPeriodo
```csharp
dataValidator.ValidateDate(fechaInicio);        // ¿Fecha inicio válida?
dataValidator.ValidateDate(fechaFin);           // ¿Fecha fin válida?
dataValidator.ValidateDateRange(fechaInicio, min, max); // ¿En rango?
prerequisiteValidator.ValidateOpenPeriod();     // ¿Otro abierto?
```

---

## 🎓 Para Recordar

✓ **Siempre** proporciona `SourceControl` para que vuelva el foco  
✓ **Siempre** usa `return` después de mostrar error  
✓ **Siempre** valida en orden: Prerequisites → Data → Business  
✓ **Siempre** proporciona un `Suggestion` útil  
✓ **Nunca** ignores errores de validación  
✓ **Nunca** muestres múltiples errores a la vez  

---

**Última actualización:** 23 de abril de 2026
**Versión:** 1.0
