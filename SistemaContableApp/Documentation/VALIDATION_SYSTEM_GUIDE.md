# Sistema de Validación Inteligente para Aplicación Contable

## 📋 Descripción General

Este sistema implementa un mecanismo de validación jerárquico en tres niveles para mantener la integridad de datos en una aplicación contable. Las validaciones se ejecutan en orden específico y se detienen en el primer error encontrado.

## 🏗️ Arquitectura del Sistema

### Tres Niveles de Validación

```
1. PREREQUISITOS (Pre-requisites)
   ↓ (si pasó)
2. DATOS (Data)
   ↓ (si pasó)
3. NEGOCIO (Business)
```

### Componentes Principales

| Archivo | Descripción |
|---------|-------------|
| `ValidationLevel.cs` | Enumeración que define los 3 niveles |
| `ValidationMessage.cs` | Clase que contiene el mensaje y contexto del error |
| `SmartValidationDialog.cs` | Ventana emergente personalizada |
| `AccountingValidator.cs` | Clase base para validadores |
| `PrerequisiteValidator.cs` | Valida pre-requisitos (sesión, período, plan de cuentas) |
| `DataValidator.cs` | Valida formato y tipos de datos |
| `BusinessValidator.cs` | Valida reglas contables |
| `ValidationExampleUsage.cs` | Ejemplos de implementación |

## 📊 Niveles de Validación Detallados

### 1️⃣ Validación de Pre-requisitos

**Propósito:** Verificar que los pasos anteriores se completaron antes de permitir una acción.

**Ejemplos:**
```csharp
- ¿Existe un usuario activo en sesión?
- ¿Está abierto un período contable?
- ¿Existe un plan de cuentas?
- ¿La gestión seleccionada existe?
```

**Mensaje Típico:**
```
Acción no permitida: Debe abrir el período contable actual 
antes de registrar transacciones.
```

### 2️⃣ Validación de Datos

**Propósito:** Verificar que los datos ingresados sean válidos en formato y contenido.

**Ejemplos:**
```csharp
- ¿Es el campo numérico válido?
- ¿Es positivo el número?
- ¿Es una fecha válida?
- ¿La longitud de texto es correcta?
- ¿El email es válido?
- ¿Los datos son únicos?
```

**Mensaje Típico:**
```
Dato inválido: El campo 'Monto' solo acepta valores numéricos positivos.
```

### 3️⃣ Validación de Negocio

**Propósito:** Verificar que la acción cumple con reglas contables.

**Ejemplos:**
```csharp
- ¿El asiento está balanceado (Debe = Haber)?
- ¿La cuenta existe y es del tipo correcto?
- ¿La cuenta no quedará con saldo negativo?
- ¿El período está abierto para la fecha?
- ¿No existe un asiento duplicado?
```

**Mensaje Típico:**
```
Asiento desbalanceado: La suma del Debe (1000.00) y el Haber (950.00) 
no coinciden. Falta un ajuste de 50.00 para cumplir la partida doble.
```

## 🔧 Cómo Usar el Sistema

### Paso 1: Inicializar Validadores

En tu formulario o servicio:

```csharp
using SistemaContable_app.Services;
using SistemaContable_app.Data;

public class frmAsientoContable : Form
{
    private PrerequisiteValidator prerequisiteValidator;
    private DataValidator dataValidator;
    private BusinessValidator businessValidator;

    public frmAsientoContable(AppDbContext dbContext)
    {
        prerequisiteValidator = new PrerequisiteValidator(dbContext);
        dataValidator = new DataValidator();
        businessValidator = new BusinessValidator(dbContext);
    }
}
```

### Paso 2: Validar en Eventos

Ejemplo al guardar un asiento:

```csharp
private void btnGuardar_Click(object sender, EventArgs e)
{
    // Validar pre-requisitos
    var prereqError = prerequisiteValidator.ValidatePrerequisites(null);
    if (prereqError != null)
    {
        prerequisiteValidator.ShowValidationDialog(prereqError);
        return;
    }

    // Validar datos
    var dateError = dataValidator.ValidateDate(
        txtFecha.Text, 
        "Fecha", 
        txtFecha  // Control que recibe el foco si hay error
    );
    if (dateError != null)
    {
        dataValidator.ShowValidationDialog(dateError);
        return;
    }

    // Validar negocio
    decimal.TryParse(txtMontoDebe.Text, out var montoDebe);
    decimal.TryParse(txtMontoHaber.Text, out var montoHaber);

    var balanceError = businessValidator.ValidateAsientoBalance(montoDebe, montoHaber);
    if (balanceError != null)
    {
        businessValidator.ShowValidationDialog(balanceError);
        return;
    }

    // Si todo pasó, guardar
    GuardarAsiento();
}
```

### Paso 3: Usar Métodos Individuales

Validar un campo específico:

```csharp
private void txtMonto_TextChanged(object sender, EventArgs e)
{
    var error = dataValidator.ValidatePositiveNumber(
        txtMonto.Text,
        "Monto",
        txtMonto
    );
    
    if (error != null)
    {
        txtMonto.BackColor = Color.FromArgb(255, 224, 224); // Rojo claro
    }
    else
    {
        txtMonto.BackColor = Color.White;
    }
}
```

## 📚 Métodos Disponibles

### PrerequisiteValidator

```csharp
ValidateOpenPeriod()              // ¿Período abierto?
ValidateChartOfAccounts()         // ¿Plan de cuentas?
ValidateActiveSession()           // ¿Usuario activo?
ValidateActiveGestion(id)         // ¿Gestión válida?
ValidatePrerequisites(context)    // Todas las validaciones
```

### DataValidator

```csharp
ValidateNumericField(value, name, control)
ValidatePositiveNumber(value, name, control)
ValidateDate(value, name, control)
ValidateDateRange(date, min, max, name, control)
ValidateTextLength(value, name, minLen, maxLen, control)
ValidateEmail(email, control)
ValidateUnique(value, name, isDuplicateFn, control)
ValidateNumberRange(value, min, max, name, control)
ValidateAlphanumeric(value, name, control)
```

### BusinessValidator

```csharp
ValidateAsientoBalance(debe, haber)
ValidateAccountType(cuentaId, requiredType, control)
ValidateAccountBalance(cuentaId, newMovement, allowNegative, control)
ValidatePeriodForDate(date, control)
ValidateDuplicateEntry(fecha, descripcion, idGestion, control)
ValidateMinimumLines(lineCount, control)
ValidateAccountMovementRestriction(cuentaId, amount, type, control)
```

## 🎨 Comportamiento Visual

### Niveles de Alerta

| Nivel | Color | Icono | Botón |
|-------|-------|-------|-------|
| Prerequisite | Naranja claro | ⚠️ | Naranja |
| Data | Naranja | ❌ | Naranja |
| Business | Rojo claro | ❌ | Rojo |

### Flujo al Mostrar Error

1. Aparece ventana emergente personalizada
2. Muestra mensaje claro y descriptivo
3. Opcionalmente muestra sugerencia de cómo resolver
4. Usuario hace clic en "Entendido"
5. **El foco vuelve automáticamente al campo que causó el error**
6. Si es TextBox, se selecciona todo el texto para fácil reemplazo

## 💡 Ejemplos de Integración

### Ejemplo 1: Validación de Registro de Usuario

```csharp
public bool RegistrarUsuario(string email, string username, string password)
{
    // Validar datos
    var emailError = dataValidator.ValidateEmail(email);
    if (emailError != null) { dataValidator.ShowValidationDialog(emailError); return false; }

    var usernameError = dataValidator.ValidateTextLength(username, "Usuario", 3, 20);
    if (usernameError != null) { dataValidator.ShowValidationDialog(usernameError); return false; }

    var passError = dataValidator.ValidateTextLength(password, "Contraseña", 6, 20);
    if (passError != null) { dataValidator.ShowValidationDialog(passError); return false; }

    // Guardar...
    return true;
}
```

### Ejemplo 2: Validación de Aplicar Movimiento

```csharp
public bool AplicarMovimiento(int cuentaId, decimal monto, string tipo)
{
    // Validar cuenta existe
    var accountError = businessValidator.ValidateAccountType(cuentaId);
    if (accountError != null) { businessValidator.ShowValidationDialog(accountError); return false; }

    // Validar saldo no sea negativo
    var balanceError = businessValidator.ValidateAccountBalance(cuentaId, -monto);
    if (balanceError != null) { businessValidator.ShowValidationDialog(balanceError); return false; }

    // Validar restricciones
    var restrictionError = businessValidator.ValidateAccountMovementRestriction(cuentaId, monto, tipo);
    if (restrictionError != null) { businessValidator.ShowValidationDialog(restrictionError); return false; }

    // Aplicar movimiento...
    return true;
}
```

### Ejemplo 3: Validación en Tiempo Real

```csharp
public void InitializeRealTimeValidation(TextBox txtMonto)
{
    txtMonto.TextChanged += (sender, e) =>
    {
        var error = dataValidator.ValidatePositiveNumber(
            txtMonto.Text,
            "Monto",
            txtMonto
        );

        if (error != null)
        {
            txtMonto.BackColor = Color.FromArgb(255, 224, 224);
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

## 🔍 Estructura de ValidationMessage

```csharp
new ValidationMessage(
    Level: ValidationLevel.Data,
    Message: "El campo es inválido",
    Code: "DATA_INVALID",                    // Para tracking
    SourceControl: txtCampo,                 // Devuelve foco aquí
    Suggestion: "Ingrese un número válido", // Ayuda
    TechnicalDetails: "Info para logs"       // Debug
)
```

## 🎯 Buenas Prácticas

1. **Siempre proporcionar `SourceControl`** para que el foco vuelva al campo problemático
2. **Incluir sugerencias** claras de cómo resolver el problema
3. **Usar códigos únicos** (ej: `DATA_INVALID_EMAIL`) para rastreo
4. **Validar en orden jerárquico** - no continuar si un nivel falla
5. **Mostrar un diálogo por error** - no acumular múltiples errores
6. **Guardar logs** de validaciones fallidas para auditoría

## 📝 Próximas Mejoras Posibles

- [ ] Validaciones asincrónicas para base de datos
- [ ] Soporte multi-idioma en mensajes
- [ ] Caché de validaciones frecuentes
- [ ] Integración con Serilog para logging automático
- [ ] Decoradores de atributos para validación automática
- [ ] Validación en batch para múltiples campos

---

**Última actualización:** 23 de abril de 2026
**Versión:** 1.0
