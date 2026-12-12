using System;
using System.Windows.Forms;
using System.Globalization;

namespace SistemaContable_app.Services
{
    /// <summary>
    /// Valida el formato y lógica de los datos ingresados.
    /// Verifica tipos de datos, rangos, y patrones.
    /// </summary>
    public class DataValidator : AccountingValidator
    {
        /// <summary>Valida que un campo numérico sea válido.</summary>
        public ValidationMessage ValidateNumericField(string fieldValue, string fieldName, Control sourceControl = null)
        {
            if (string.IsNullOrWhiteSpace(fieldValue))
            {
                return new ValidationMessage(
                    ValidationLevel.Data,
                    $"Dato inválido: El campo '{fieldName}' es obligatorio.",
                    "DATA_EMPTY",
                    sourceControl,
                    $"Ingrese un valor numérico en el campo '{fieldName}'.",
                    $"Campo vacío: {fieldName}"
                );
            }

            if (!decimal.TryParse(fieldValue, NumberStyles.Number, CultureInfo.InvariantCulture, out var result))
            {
                return new ValidationMessage(
                    ValidationLevel.Data,
                    $"Dato inválido: El campo '{fieldName}' solo acepta valores numéricos.",
                    "DATA_NOT_NUMERIC",
                    sourceControl,
                    $"Corrija el valor a un número válido (ej: 1000.50).",
                    $"Valor no numérico: {fieldValue}"
                );
            }

            return null; // Válido
        }

        /// <summary>Valida que un campo numérico sea positivo.</summary>
        public ValidationMessage ValidatePositiveNumber(string fieldValue, string fieldName, Control sourceControl = null)
        {
            // Primero validar que sea numérico
            var numericValidation = ValidateNumericField(fieldValue, fieldName, sourceControl);
            if (numericValidation != null) return numericValidation;

            if (decimal.TryParse(fieldValue, out var value) && value <= 0)
            {
                return new ValidationMessage(
                    ValidationLevel.Data,
                    $"Dato inválido: El campo '{fieldName}' solo acepta valores positivos.",
                    "DATA_NOT_POSITIVE",
                    sourceControl,
                    $"Ingrese un valor mayor a cero (ej: 100.00).",
                    $"Valor no positivo: {value}"
                );
            }

            return null;
        }

        /// <summary>Valida que una fecha sea válida.</summary>
        public ValidationMessage ValidateDate(string dateValue, string fieldName, Control sourceControl = null)
        {
            if (string.IsNullOrWhiteSpace(dateValue))
            {
                return new ValidationMessage(
                    ValidationLevel.Data,
                    $"Dato inválido: El campo '{fieldName}' es obligatorio.",
                    "DATA_EMPTY_DATE",
                    sourceControl,
                    $"Seleccione una fecha válida.",
                    "Fecha vacía"
                );
            }

            if (!DateTime.TryParse(dateValue, out var date))
            {
                return new ValidationMessage(
                    ValidationLevel.Data,
                    $"Dato inválido: La fecha '{dateValue}' no es válida.",
                    "DATA_INVALID_DATE",
                    sourceControl,
                    $"Use el formato DD/MM/YYYY (ej: 23/04/2026).",
                    $"Fecha inválida: {dateValue}"
                );
            }

            return null;
        }

        /// <summary>Valida que la fecha esté dentro de un rango.</summary>
        public ValidationMessage ValidateDateRange(DateTime date, DateTime minDate, DateTime maxDate, string fieldName, Control sourceControl = null)
        {
            if (date < minDate || date > maxDate)
            {
                return new ValidationMessage(
                    ValidationLevel.Data,
                    $"Dato inválido: La fecha debe estar entre {minDate:dd/MM/yyyy} y {maxDate:dd/MM/yyyy}.",
                    "DATA_DATE_OUT_OF_RANGE",
                    sourceControl,
                    $"Seleccione una fecha dentro del rango válido.",
                    $"Fecha fuera de rango: {date:dd/MM/yyyy}"
                );
            }

            return null;
        }

        /// <summary>Valida que un texto tenga longitud válida.</summary>
        public ValidationMessage ValidateTextLength(string fieldValue, string fieldName, int minLength, int maxLength, Control sourceControl = null)
        {
            if (string.IsNullOrWhiteSpace(fieldValue))
            {
                return new ValidationMessage(
                    ValidationLevel.Data,
                    $"Dato inválido: El campo '{fieldName}' es obligatorio.",
                    "DATA_EMPTY_TEXT",
                    sourceControl,
                    $"Ingrese un texto válido.",
                    "Texto vacío"
                );
            }

            if (fieldValue.Length < minLength)
            {
                return new ValidationMessage(
                    ValidationLevel.Data,
                    $"Dato inválido: El campo '{fieldName}' debe tener al menos {minLength} caracteres.",
                    "DATA_TEXT_TOO_SHORT",
                    sourceControl,
                    $"Ingrese al menos {minLength} caracteres.",
                    $"Texto demasiado corto: {fieldValue.Length} caracteres"
                );
            }

            if (fieldValue.Length > maxLength)
            {
                return new ValidationMessage(
                    ValidationLevel.Data,
                    $"Dato inválido: El campo '{fieldName}' no puede exceder {maxLength} caracteres.",
                    "DATA_TEXT_TOO_LONG",
                    sourceControl,
                    $"Reduzca el texto a {maxLength} caracteres máximo.",
                    $"Texto demasiado largo: {fieldValue.Length} caracteres"
                );
            }

            return null;
        }

        /// <summary>Valida que una cadena sea un correo electrónico válido.</summary>
        public ValidationMessage ValidateEmail(string email, Control sourceControl = null)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return new ValidationMessage(
                    ValidationLevel.Data,
                    "Dato inválido: El email es obligatorio.",
                    "DATA_EMPTY_EMAIL",
                    sourceControl,
                    "Ingrese un correo electrónico válido.",
                    "Email vacío"
                );
            }

            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                if (addr.Address != email)
                {
                    throw new ArgumentException("Email inválido");
                }
            }
            catch
            {
                return new ValidationMessage(
                    ValidationLevel.Data,
                    $"Dato inválido: El email '{email}' no es válido.",
                    "DATA_INVALID_EMAIL",
                    sourceControl,
                    "Use el formato: usuario@dominio.com",
                    $"Email inválido: {email}"
                );
            }

            return null;
        }

        /// <summary>Valida que un campo no esté duplicado en la base de datos.</summary>
        public ValidationMessage ValidateUnique(string fieldValue, string fieldName, Func<string, bool> isDuplicate, Control sourceControl = null)
        {
            if (isDuplicate(fieldValue))
            {
                return new ValidationMessage(
                    ValidationLevel.Data,
                    $"Dato inválido: El valor '{fieldValue}' en {fieldName} ya existe.",
                    "DATA_DUPLICATE",
                    sourceControl,
                    "Ingrese un valor único.",
                    $"Valor duplicado: {fieldValue}"
                );
            }

            return null;
        }

        /// <summary>Valida un rango de números.</summary>
        public ValidationMessage ValidateNumberRange(decimal value, decimal min, decimal max, string fieldName, Control sourceControl = null)
        {
            if (value < min || value > max)
            {
                return new ValidationMessage(
                    ValidationLevel.Data,
                    $"Dato inválido: El campo '{fieldName}' debe estar entre {min} y {max}.",
                    "DATA_OUT_OF_RANGE",
                    sourceControl,
                    $"Ingrese un valor entre {min} y {max}.",
                    $"Valor fuera de rango: {value}"
                );
            }

            return null;
        }

        /// <summary>Valida que solo contenga caracteres alfanuméricos.</summary>
        public ValidationMessage ValidateAlphanumeric(string fieldValue, string fieldName, Control sourceControl = null)
        {
            if (string.IsNullOrWhiteSpace(fieldValue))
            {
                return new ValidationMessage(
                    ValidationLevel.Data,
                    $"Dato inválido: El campo '{fieldName}' es obligatorio.",
                    "DATA_EMPTY",
                    sourceControl,
                    "Ingrese un valor válido.",
                    "Campo vacío"
                );
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(fieldValue, @"^[a-zA-Z0-9]*$"))
            {
                return new ValidationMessage(
                    ValidationLevel.Data,
                    $"Dato inválido: El campo '{fieldName}' solo acepta letras y números.",
                    "DATA_INVALID_CHARS",
                    sourceControl,
                    "Elimine caracteres especiales.",
                    $"Caracteres inválidos: {fieldValue}"
                );
            }

            return null;
        }
    }
}
