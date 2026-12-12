# 📊 Arquitectura del Sistema de Validación

## Flujo General

```
┌─────────────────────────────────────────────────────────────────┐
│              USUARIO INTENTA UNA ACCIÓN (Guardar)               │
└─────────────────────────────────┬───────────────────────────────┘
                                  │
                                  ▼
                    ┌──────────────────────────┐
                    │ VALIDACIÓN JERÁRQUICA    │
                    └──────────────────────────┘
                                  │
                    ┌─────────────┴─────────────┐
                    │                           │
                    ▼                           ▼
        ┌──────────────────────┐   ┌──────────────────────┐
        │  NIVEL 1             │   │ Si hay error:        │
        │  PREREQUISITOS       │───→ • Mostrar diálogo    │
        │  ┌────────────┐      │   │ • Devolver foco     │
        │  │ Período?   │      │   │ • DETENER           │
        │  │ Usuario?   │      │   │ • Return            │
        │  │ Cuentas?   │      │   └──────────────────────┘
        │  └────────────┘      │
        └──────────────────────┘
                    │
              (Sin errores)
                    │
                    ▼
        ┌──────────────────────┐   ┌──────────────────────┐
        │  NIVEL 2             │   │ Si hay error:        │
        │  DATOS               │───→ • Mostrar diálogo    │
        │  ┌────────────┐      │   │ • Devolver foco     │
        │  │ Formato?   │      │   │ • DETENER           │
        │  │ Rango?     │      │   │ • Return            │
        │  │ Tipo?      │      │   └──────────────────────┘
        │  │ Longitud?  │      │
        │  └────────────┘      │
        └──────────────────────┘
                    │
              (Sin errores)
                    │
                    ▼
        ┌──────────────────────┐   ┌──────────────────────┐
        │  NIVEL 3             │   │ Si hay error:        │
        │  NEGOCIO             │───→ • Mostrar diálogo    │
        │  ┌────────────┐      │   │ • Devolver foco     │
        │  │ Balanceado?│      │   │ • DETENER           │
        │  │ Duplicado? │      │   │ • Return            │
        │  │ Integridad?│      │   └──────────────────────┘
        │  │ Reglas?    │      │
        │  └────────────┘      │
        └──────────────────────┘
                    │
              (Sin errores)
                    │
                    ▼
        ┌──────────────────────────┐
        │   ✓ GUARDAR DATOS        │
        └──────────────────────────┘
```

## Componentes Principales

```
┌────────────────────────────────────────────────────────────┐
│           SISTEMA DE VALIDACIÓN INTELIGENTE                │
├────────────────────────────────────────────────────────────┤
│                                                            │
│  ┌──────────────────────────────────────────────────────┐ │
│  │ ValidationLevel.cs (ENUMERACIÓN)                     │ │
│  │ • Prerequisite = 1                                  │ │
│  │ • Data = 2                                          │ │
│  │ • Business = 3                                      │ │
│  └──────────────────────────────────────────────────────┘ │
│                                                            │
│  ┌──────────────────────────────────────────────────────┐ │
│  │ ValidationMessage.cs (CONTENEDOR)                   │ │
│  │ ┌────────────────────────────────────────────────┐  │ │
│  │ │ - Level: ValidationLevel                       │  │ │
│  │ │ - Message: string                              │  │ │
│  │ │ - Code: string (para tracking)                │  │ │
│  │ │ - SourceControl: Control (para foco)          │  │ │
│  │ │ - Suggestion: string (ayuda)                  │  │ │
│  │ │ - TechnicalDetails: string (para logs)        │  │ │
│  │ │                                                │  │ │
│  │ │ + GetIcon(): MessageBoxIcon                    │  │ │
│  │ │ + GetTitle(): string                           │  │ │
│  │ │ + GetBackColor(): Color                        │  │ │
│  │ │ + GetFormattedMessage(): string                │  │ │
│  │ └────────────────────────────────────────────────┘  │ │
│  └──────────────────────────────────────────────────────┘ │
│                                                            │
│  ┌──────────────────────────────────────────────────────┐ │
│  │ SmartValidationDialog.cs (PRESENTACIÓN)             │ │
│  │ ┌────────────────────────────────────────────────┐  │ │
│  │ │ • Panel de header con color según nivel      │  │ │
│  │ │ • Icono representativo                       │  │ │
│  │ │ • Mensaje descriptivo                        │  │ │
│  │ │ • Sugerencia de resolución (opcional)       │  │ │
│  │ │ • Botón "Entendido"                         │  │ │
│  │ │ • Devuelve foco al control problemático     │  │ │
│  │ └────────────────────────────────────────────────┘  │ │
│  └──────────────────────────────────────────────────────┘ │
│                                                            │
│  ┌──────────────────────────────────────────────────────┐ │
│  │ AccountingValidator.cs (CLASE BASE)                 │ │
│  │ ┌────────────────────────────────────────────────┐  │ │
│  │ │ + ValidatePrerequisites(context)              │  │ │
│  │ │ + ValidateData(context)                       │  │ │
│  │ │ + ValidateBusiness(context)                   │  │ │
│  │ │ + ValidateAll(context)                        │  │ │
│  │ │ + ShowValidationDialog(message)               │  │ │
│  │ │ + ValidateAndShow(context): bool              │  │ │
│  │ └────────────────────────────────────────────────┘  │ │
│  └──────────────────────────────────────────────────────┘ │
│                                                            │
└────────────────────────────────────────────────────────────┘
         ▲                    ▲                     ▲
         │                    │                     │
         │                    │                     │
    ┌────┴────┐          ┌────┴─────┐         ┌────┴──────┐
    │ HERENCIA │          │ HERENCIA  │         │ HERENCIA  │
    │    DE    │          │     DE    │         │     DE    │
    └────┬────┘          └────┬─────┘         └────┬──────┘
         │                    │                     │
         ▼                    ▼                     ▼
  ┌────────────────┐  ┌────────────────┐  ┌────────────────┐
  │ PrerequisiteV. │  │  DataValidator │  │BusinessValidator│
  │                │  │                │  │                │
  │ + ValidateOpen │  │+ ValidateNum.. │  │+ ValidateAsiento│
  │   Period()     │  │+ ValidatePos.. │  │  Balance()      │
  │ + ValidateChart│  │+ ValidateDate()│  │+ ValidateAccount│
  │   OfAccounts() │  │+ ValidateText..│  │  Type()         │
  │ + ValidateAct..│  │+ ValidateEmail │  │+ ValidateAccount│
  │   Session()    │  │+ ValidateUnique│  │  Balance()      │
  │ + ValidateAct..│  │+ ValidateNumber│  │+ ValidatePeriod │
  │   Gestion()    │  │  Range()       │  │  ForDate()      │
  │                │  │+ ValidateAlpha │  │+ ValidateDuplicat│
  │ + ValidatePre..│  │  numeric()     │  │  Entry()        │
  │   requisites() │  │                │  │+ ValidateMin    │
  │                │  │ + ValidateData │  │  Lines()        │
  │                │  │                │  │+ ValidateAccount│
  │                │  │ + ValidateAndSh│  │  Movement       │
  │                │  │   ow(): bool   │  │  Restriction()  │
  │                │  │                │  │                │
  │                │  │                │  │+ ValidateBusiness│
  │                │  │                │  │+ ValidateAndShow │
  └────────────────┘  └────────────────┘  └────────────────┘
```

## Patrones de Uso

### Patrón 1: Validación Secuencial

```csharp
// Flujo típico en evento btnGuardar_Click
var result1 = prerequisiteValidator.ValidatePrerequisites(null);
if (result1 != null) { prerequisiteValidator.ShowValidationDialog(result1); return; }

var result2 = dataValidator.ValidateDate(txtFecha.Text, "Fecha", txtFecha);
if (result2 != null) { dataValidator.ShowValidationDialog(result2); return; }

var result3 = businessValidator.ValidateAsientoBalance(debe, haber);
if (result3 != null) { businessValidator.ShowValidationDialog(result3); return; }

// Guardar...
```

### Patrón 2: Validación de Campo Individual

```csharp
// Validar en TextChanged para feedback en tiempo real
txtMonto.TextChanged += (s, e) =>
{
    var error = dataValidator.ValidatePositiveNumber(txtMonto.Text, "Monto", txtMonto);
    if (error != null)
    {
        txtMonto.BackColor = Color.FromArgb(255, 224, 224);
    }
    else
    {
        txtMonto.BackColor = Color.White;
    }
};
```

### Patrón 3: Validación Completa con Método Auxiliar

```csharp
public bool ValidateAndSaveAsiento()
{
    if (!prerequisiteValidator.ValidateAndShow(null)) return false;
    if (!dataValidator.ValidateAndShow(null)) return false;
    if (!businessValidator.ValidateAndShow(null)) return false;
    
    GuardarAsiento();
    return true;
}
```

## Niveles de Criticidad

```
┌─────────────────────────────────────────────────────┐
│              NIVEL DE CRITICIDAD                    │
├─────────────────────────────────────────────────────┤
│                                                     │
│  PREREQUISITE (⚠️ ADVERTENCIA)                      │
│  ├─ Severidad: Alta                               │
│  ├─ Acción: BLOQUEAR inmediatamente               │
│  ├─ Color: Naranja                                │
│  ├─ Ejemplo: "Debe abrir un período primero"      │
│  └─ Usuario debe resolver antes de continuar      │
│                                                     │
│  DATA (❌ ERROR)                                    │
│  ├─ Severidad: Alta                               │
│  ├─ Acción: BLOQUEAR inmediatamente               │
│  ├─ Color: Naranja                                │
│  ├─ Ejemplo: "El monto debe ser numérico"         │
│  └─ Usuario debe corregir el dato                 │
│                                                     │
│  BUSINESS (❌ ERROR CRÍTICO)                        │
│  ├─ Severidad: Crítica                            │
│  ├─ Acción: BLOQUEAR completamente                │
│  ├─ Color: Rojo                                   │
│  ├─ Ejemplo: "El asiento no cuadra (Debe ≠ Haber)"│
│  └─ Usuario debe resolver la lógica               │
│                                                     │
└─────────────────────────────────────────────────────┘
```

## Integración en el Formulario

```
┌──────────────────────────────────────────────────────────┐
│                    FORMULARIO                            │
│  (frmAsientoContable, frmCuenta, etc.)                  │
├──────────────────────────────────────────────────────────┤
│                                                          │
│  public frmAsientoContable(AppDbContext dbContext)      │
│  {                                                       │
│      prerequisiteValidator = new(...dbContext...)      │
│      dataValidator = new DataValidator()               │
│      businessValidator = new(...dbContext...)          │
│  }                                                       │
│                                                          │
│  private void btnGuardar_Click(...)                     │
│  {                                                       │
│      // 1. Pre-requisitos                              │
│      // 2. Datos                                        │
│      // 3. Negocio                                      │
│      // 4. Guardar                                      │
│  }                                                       │
│                                                          │
└──────────────────────────────────────────────────────────┘
```

## Ciclo de Vida de una Validación

```
1. Usuario intenta una acción
   │
   ├─→ Genera ValidationMessage
   │
   ├─→ Verifica Level (Prerequisite/Data/Business)
   │
   ├─→ Crea SmartValidationDialog
   │
   ├─→ Muestra ventana emergente
   │   ├─ Icono según nivel
   │   ├─ Color según nivel
   │   ├─ Mensaje descriptivo
   │   ├─ Sugerencia (si existe)
   │   └─ Botón "Entendido"
   │
   ├─→ Usuario hace clic en "Entendido"
   │
   └─→ Foco vuelve a SourceControl
       ├─ Si es TextBox, selecciona todo
       └─ Usuario puede corregir
```

---

**Visualización creada:** 23 de abril de 2026
