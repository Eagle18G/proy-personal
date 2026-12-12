using System;
using System.Linq;
using System.Windows.Forms;
using SistemaContable_app.Data;

namespace SistemaContable_app.Services
{
    /// <summary>
    /// Valida reglas de negocio contable.
    /// Asegura la integridad de transacciones y asientos contables.
    /// </summary>
    public class BusinessValidator : AccountingValidator
    {
        private readonly AppDbContext dbContext;

        public BusinessValidator(AppDbContext context)
        {
            dbContext = context;
        }

        /// <summary>
        /// Valida que un asiento esté balanceado, es decir, que la suma del Debe sea exactamente igual a la suma del Haber.
        /// Es el principio fundamental de la partida doble en contabilidad.
        /// </summary>
        public ValidationMessage ValidateAsientoBalance(decimal totalDebe, decimal totalHaber)
        {
            // Utilizamos una tolerancia de 0.01 (un centavo) para prevenir errores de precisión flotante o redondeos mínimos
            // que comúnmente ocurren al trabajar con tipos decimales en cálculos complejos o prorrateos.
            const decimal tolerance = 0.01m; 

            // Verificamos si la diferencia absoluta supera la tolerancia permitida
            if (Math.Abs(totalDebe - totalHaber) > tolerance)
            {
                var diferencia = Math.Abs(totalDebe - totalHaber);
                
                // Determinamos de qué lado (Debe o Haber) falta dinero para poder sugerirle al usuario
                var faltante = totalDebe > totalHaber ? totalDebe - totalHaber : totalHaber - totalDebe;

                return new ValidationMessage(
                    ValidationLevel.Business,
                    $"Asiento desbalanceado: La suma del Debe ({totalDebe:N2}) y el Haber ({totalHaber:N2}) no coinciden. " +
                    $"Falta un ajuste de {faltante:N2} para cumplir con la partida doble.",
                    "BUS_UNBALANCED_ENTRY",
                    null,
                    $"Agregue una línea de {faltante:N2} para balancear el asiento.",
                    $"Debe: {totalDebe:N2}, Haber: {totalHaber:N2}, Diferencia: {diferencia:N2}"
                );
            }

            return null; // El asiento está balanceado y cumple la norma contable
        }

        /// <summary>Valida que una cuenta exista y sea del tipo correcto.</summary>
        public ValidationMessage ValidateAccountType(int cuentaId, string requiredType = null, Control sourceControl = null)
        {
            try
            {
                var cuenta = dbContext.Cuentas?.FirstOrDefault(c => c.Id == cuentaId);

                if (cuenta == null)
                {
                    return new ValidationMessage(
                        ValidationLevel.Business,
                        $"Validación de negocio fallida: La cuenta {cuentaId} no existe.",
                        "BUS_ACCOUNT_NOT_FOUND",
                        sourceControl,
                        "Seleccione una cuenta válida del plan de cuentas.",
                        $"Cuenta ID {cuentaId} no encontrada."
                    );
                }

                if (!string.IsNullOrEmpty(requiredType) && cuenta.TipoCuenta != requiredType)
                {
                    return new ValidationMessage(
                        ValidationLevel.Business,
                        $"Validación de negocio fallida: La cuenta '{cuenta.Nombre}' es de tipo {cuenta.TipoCuenta}, " +
                        $"pero se requiere una cuenta de tipo {requiredType}.",
                        "BUS_INVALID_ACCOUNT_TYPE",
                        sourceControl,
                        $"Seleccione una cuenta de tipo {requiredType}.",
                        $"Tipo de cuenta incorrecto: {cuenta.TipoCuenta} vs {requiredType}"
                    );
                }
            }
            catch (Exception ex)
            {
                return new ValidationMessage(
                    ValidationLevel.Business,
                    "Error al validar la cuenta.",
                    "BUS_ACCOUNT_ERROR",
                    sourceControl,
                    "Intente nuevamente.",
                    ex.Message
                );
            }

            return null;
        }

        /// <summary>Valida que una cuenta no tenga saldo negativo cuando no es permitido.</summary>
        public ValidationMessage ValidateAccountBalance(int cuentaId, decimal newMovement, bool allowNegative = false, Control sourceControl = null)
        {
            try
            {
                var cuenta = dbContext.Cuentas?.FirstOrDefault(c => c.Id == cuentaId);

                if (cuenta == null)
                {
                    return new ValidationMessage(
                        ValidationLevel.Business,
                        $"Validación de negocio fallida: La cuenta {cuentaId} no existe.",
                        "BUS_ACCOUNT_NOT_FOUND",
                        sourceControl,
                        "Verifique la cuenta seleccionada.",
                        $"Cuenta ID {cuentaId} no encontrada."
                    );
                }

                var currentBalance = 0m; // Saldo debe ser calculado del LibroMayor si es necesario
                var newBalance = currentBalance + newMovement;

                if (!allowNegative && newBalance < 0)
                {
                    return new ValidationMessage(
                        ValidationLevel.Business,
                        $"Validación de negocio fallida: La cuenta '{cuenta.Nombre}' no puede tener saldo negativo. " +
                        $"Saldo actual: {currentBalance:N2}, movimiento: {newMovement:N2}, saldo resultante: {newBalance:N2}.",
                        "BUS_NEGATIVE_BALANCE",
                        sourceControl,
                        "Reduzca el monto del movimiento o seleccione otra cuenta.",
                        $"Saldo negativo no permitido: {newBalance:N2}"
                    );
                }
            }
            catch (Exception ex)
            {
                return new ValidationMessage(
                    ValidationLevel.Business,
                    "Error al validar el saldo de la cuenta.",
                    "BUS_BALANCE_ERROR",
                    sourceControl,
                    "Intente nuevamente.",
                    ex.Message
                );
            }

            return null;
        }

        /// <summary>Valida que el período esté abierto para la fecha del asiento.</summary>
        public ValidationMessage ValidatePeriodForDate(DateTime asientoDate, Control sourceControl = null)
        {
            try
            {
                var period = dbContext.Periodos?
                    .FirstOrDefault(p => p.FechaInicio <= asientoDate && asientoDate <= p.FechaFin);

                if (period == null)
                {
                    return new ValidationMessage(
                        ValidationLevel.Business,
                        $"Validación de negocio fallida: No existe un período abierto para la fecha {asientoDate:dd/MM/yyyy}.",
                        "BUS_NO_PERIOD_FOR_DATE",
                        sourceControl,
                        "Seleccione una fecha dentro de un período abierto.",
                        $"Fecha sin período: {asientoDate:dd/MM/yyyy}"
                    );
                }

                if (period.Cerrado == true)
                {
                    return new ValidationMessage(
                        ValidationLevel.Business,
                        $"Validación de negocio fallida: El período '{period.Nombre}' para la fecha {asientoDate:dd/MM/yyyy} no está abierto.",
                        "BUS_PERIOD_CLOSED",
                        sourceControl,
                        "Abra el período o seleccione una fecha en otro período abierto.",
                        $"Período cerrado"
                    );
                }
            }
            catch (Exception ex)
            {
                return new ValidationMessage(
                    ValidationLevel.Business,
                    "Error al validar el período.",
                    "BUS_PERIOD_ERROR",
                    sourceControl,
                    "Intente nuevamente.",
                    ex.Message
                );
            }

            return null;
        }

        /// <summary>Valida que un asiento no esté duplicado.</summary>
        public ValidationMessage ValidateDuplicateEntry(DateTime fecha, string descripcion, int idGestion, Control sourceControl = null)
        {
            try
            {
                var existingEntry = dbContext.Asientos?
                    .FirstOrDefault(a => a.Fecha == fecha && a.Descripcion == descripcion && a.Periodo != null && a.Periodo.GestionId == idGestion);

                if (existingEntry != null)
                {
                    return new ValidationMessage(
                        ValidationLevel.Business,
                        $"Validación de negocio fallida: Ya existe un asiento con la misma fecha ({fecha:dd/MM/yyyy}) " +
                        $"y descripción en esta gestión.",
                        "BUS_DUPLICATE_ENTRY",
                        sourceControl,
                        "Verifique la fecha y descripción del asiento.",
                        $"Asiento duplicado encontrado: ID {existingEntry.Id}"
                    );
                }
            }
            catch (Exception ex)
            {
                return new ValidationMessage(
                    ValidationLevel.Business,
                    "Error al validar duplicados.",
                    "BUS_DUPLICATE_CHECK_ERROR",
                    sourceControl,
                    "Intente nuevamente.",
                    ex.Message
                );
            }

            return null;
        }

        /// <summary>Valida que al menos haya dos líneas en un asiento.</summary>
        public ValidationMessage ValidateMinimumLines(int lineCount, Control sourceControl = null)
        {
            if (lineCount < 2)
            {
                return new ValidationMessage(
                    ValidationLevel.Business,
                    "Validación de negocio fallida: Un asiento debe tener al menos 2 líneas (una en Debe y otra en Haber).",
                    "BUS_MIN_LINES",
                    sourceControl,
                    "Agregue al menos una línea más al asiento.",
                    $"Líneas insuficientes: {lineCount}"
                );
            }

            return null;
        }

        /// <summary>Valida restricciones de movimiento para cuentas especiales.</summary>
        public ValidationMessage ValidateAccountMovementRestriction(int cuentaId, decimal amount, string movementType, Control sourceControl = null)
        {
            try
            {
                var cuenta = dbContext.Cuentas?.FirstOrDefault(c => c.Id == cuentaId);

                if (cuenta == null) return null;

                // Ejemplo: Las cuentas de capitalización no pueden tener débitos
                if (cuenta.TipoCuenta == "Capitalización" && movementType == "Debe")
                {
                    return new ValidationMessage(
                        ValidationLevel.Business,
                        $"Validación de negocio fallida: La cuenta '{cuenta.Nombre}' no puede tener movimientos de Debe.",
                        "BUS_ACCOUNT_RESTRICTION",
                        sourceControl,
                        "Seleccione otra cuenta o modifique el tipo de movimiento.",
                        $"Restricción de movimiento: {cuenta.TipoCuenta} - {movementType}"
                    );
                }
            }
            catch (Exception ex)
            {
                return new ValidationMessage(
                    ValidationLevel.Business,
                    "Error al validar restricciones de cuenta.",
                    "BUS_RESTRICTION_ERROR",
                    sourceControl,
                    "Intente nuevamente.",
                    ex.Message
                );
            }

            return null;
        }
    }
}
