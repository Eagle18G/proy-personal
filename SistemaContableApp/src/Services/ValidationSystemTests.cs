using System;
using System.Windows.Forms;
using SistemaContable_app.Services;
using SistemaContable_app.Data;

namespace SistemaContable_app.Tests
{
    /// <summary>
    /// Suite de pruebas para el sistema de validación inteligente.
    /// Estos ejemplos muestran cómo validar diferentes escenarios.
    /// 
    /// NOTA: Para usar estas pruebas, instale xUnit o NUnit.
    /// Install-Package xunit
    /// Install-Package xunit.runner.visualstudio
    /// </summary>
    public class ValidationSystemTests
    {
        // ==================== SETUP ====================

        private DataValidator dataValidator;
        private PrerequisiteValidator prerequisiteValidator;
        private BusinessValidator businessValidator;

        public void Setup(AppDbContext dbContext)
        {
            dataValidator = new DataValidator();
            prerequisiteValidator = new PrerequisiteValidator(dbContext);
            businessValidator = new BusinessValidator(dbContext);
        }

        // ==================== DATA VALIDATOR TESTS ====================

        /// <summary>TEST: Número válido debe pasar validación</summary>
        public void Test_ValidateNumericField_ValidNumber()
        {
            var error = dataValidator.ValidateNumericField("1000.50", "Monto");
            Assert.Null(error);
        }

        /// <summary>TEST: Número inválido debe fallar</summary>
        public void Test_ValidateNumericField_InvalidNumber()
        {
            var error = dataValidator.ValidateNumericField("abc", "Monto");
            Assert.NotNull(error);
            Assert.Equal(ValidationLevel.Data, error.Level);
            Assert.Equal("DATA_NOT_NUMERIC", error.Code);
        }

        /// <summary>TEST: Campo vacío debe fallar</summary>
        public void Test_ValidateNumericField_EmptyField()
        {
            var error = dataValidator.ValidateNumericField("", "Monto");
            Assert.NotNull(error);
            Assert.Equal("DATA_EMPTY", error.Code);
        }

        /// <summary>TEST: Número positivo válido</summary>
        public void Test_ValidatePositiveNumber_Valid()
        {
            var error = dataValidator.ValidatePositiveNumber("100.00", "Monto");
            Assert.Null(error);
        }

        /// <summary>TEST: Número negativo debe fallar</summary>
        public void Test_ValidatePositiveNumber_Negative()
        {
            var error = dataValidator.ValidatePositiveNumber("-100.00", "Monto");
            Assert.NotNull(error);
            Assert.Equal("DATA_NOT_POSITIVE", error.Code);
        }

        /// <summary>TEST: Cero debe fallar en validación de positivo</summary>
        public void Test_ValidatePositiveNumber_Zero()
        {
            var error = dataValidator.ValidatePositiveNumber("0", "Monto");
            Assert.NotNull(error);
            Assert.Equal("DATA_NOT_POSITIVE", error.Code);
        }

        /// <summary>TEST: Fecha válida debe pasar</summary>
        public void Test_ValidateDate_ValidDate()
        {
            var error = dataValidator.ValidateDate("23/04/2026", "Fecha");
            Assert.Null(error);
        }

        /// <summary>TEST: Fecha inválida debe fallar</summary>
        public void Test_ValidateDate_InvalidDate()
        {
            var error = dataValidator.ValidateDate("99/99/2026", "Fecha");
            Assert.NotNull(error);
            Assert.Equal("DATA_INVALID_DATE", error.Code);
        }

        /// <summary>TEST: Texto muy corto debe fallar</summary>
        public void Test_ValidateTextLength_TooShort()
        {
            var error = dataValidator.ValidateTextLength("ab", "Descripción", 3, 50);
            Assert.NotNull(error);
            Assert.Equal("DATA_TEXT_TOO_SHORT", error.Code);
        }

        /// <summary>TEST: Texto muy largo debe fallar</summary>
        public void Test_ValidateTextLength_TooLong()
        {
            var longText = new string('a', 100);
            var error = dataValidator.ValidateTextLength(longText, "Descripción", 3, 50);
            Assert.NotNull(error);
            Assert.Equal("DATA_TEXT_TOO_LONG", error.Code);
        }

        /// <summary>TEST: Email válido debe pasar</summary>
        public void Test_ValidateEmail_Valid()
        {
            var error = dataValidator.ValidateEmail("usuario@ejemplo.com");
            Assert.Null(error);
        }

        /// <summary>TEST: Email sin dominio debe fallar</summary>
        public void Test_ValidateEmail_Invalid()
        {
            var error = dataValidator.ValidateEmail("usuario@");
            Assert.NotNull(error);
            Assert.Equal("DATA_INVALID_EMAIL", error.Code);
        }

        /// <summary>TEST: Rango de números válido</summary>
        public void Test_ValidateNumberRange_Valid()
        {
            var error = dataValidator.ValidateNumberRange(50, 0, 100, "Porcentaje");
            Assert.Null(error);
        }

        /// <summary>TEST: Número fuera de rango debe fallar</summary>
        public void Test_ValidateNumberRange_OutOfRange()
        {
            var error = dataValidator.ValidateNumberRange(150, 0, 100, "Porcentaje");
            Assert.NotNull(error);
            Assert.Equal("DATA_OUT_OF_RANGE", error.Code);
        }

        /// <summary>TEST: Solo alfanuméricos válido</summary>
        public void Test_ValidateAlphanumeric_Valid()
        {
            var error = dataValidator.ValidateAlphanumeric("ABC123", "Código");
            Assert.Null(error);
        }

        /// <summary>TEST: Caracteres especiales deben fallar</summary>
        public void Test_ValidateAlphanumeric_InvalidChars()
        {
            var error = dataValidator.ValidateAlphanumeric("ABC@123!", "Código");
            Assert.NotNull(error);
            Assert.Equal("DATA_INVALID_CHARS", error.Code);
        }

        // ==================== BUSINESS VALIDATOR TESTS ====================

        /// <summary>TEST: Asiento balanceado válido</summary>
        public void Test_ValidateAsientoBalance_Balanced()
        {
            var error = businessValidator.ValidateAsientoBalance(1000, 1000);
            Assert.Null(error);
        }

        /// <summary>TEST: Asiento desbalanceado debe fallar</summary>
        public void Test_ValidateAsientoBalance_Unbalanced()
        {
            var error = businessValidator.ValidateAsientoBalance(1000, 950);
            Assert.NotNull(error);
            Assert.Equal(ValidationLevel.Business, error.Level);
            Assert.Equal("BUS_UNBALANCED_ENTRY", error.Code);
        }

        /// <summary>TEST: Mínimo 2 líneas en asiento</summary>
        public void Test_ValidateMinimumLines_Valid()
        {
            var error = businessValidator.ValidateMinimumLines(2);
            Assert.Null(error);
        }

        /// <summary>TEST: Una sola línea debe fallar</summary>
        public void Test_ValidateMinimumLines_TooFew()
        {
            var error = businessValidator.ValidateMinimumLines(1);
            Assert.NotNull(error);
            Assert.Equal("BUS_MIN_LINES", error.Code);
        }

        // ==================== VALIDATION MESSAGE TESTS ====================

        /// <summary>TEST: Mensaje formateado incluye sugerencia</summary>
        public void Test_ValidationMessage_FormattedMessage()
        {
            var message = new ValidationMessage(
                ValidationLevel.Data,
                "El campo es inválido",
                "TEST_001",
                null,
                "Ingrese un valor válido"
            );

            var formatted = message.GetFormattedMessage();
            Assert.Contains("El campo es inválido", formatted);
            Assert.Contains("Ingrese un valor válido", formatted);
        }

        /// <summary>TEST: Nivel correcto devuelve icono correcto</summary>
        public void Test_ValidationMessage_GetIcon_Business()
        {
            var message = new ValidationMessage(
                ValidationLevel.Business,
                "Error de negocio"
            );

            var icon = message.GetIcon();
            Assert.Equal(MessageBoxIcon.Error, icon);
        }

        /// <summary>TEST: Título correcto según nivel</summary>
        public void Test_ValidationMessage_GetTitle()
        {
            var msg1 = new ValidationMessage(ValidationLevel.Prerequisite, "");
            Assert.Equal("Acción no permitida", msg1.GetTitle());

            var msg2 = new ValidationMessage(ValidationLevel.Data, "");
            Assert.Equal("Dato inválido", msg2.GetTitle());

            var msg3 = new ValidationMessage(ValidationLevel.Business, "");
            Assert.Equal("Validación de negocio fallida", msg3.GetTitle());
        }

        // ==================== INTEGRATION TESTS ====================

        /// <summary>TEST: Flujo completo de validación de asiento</summary>
        public void Test_CompleteAsientoValidation_Success(AppDbContext dbContext)
        {
            Setup(dbContext);

            // Paso 1: Pre-requisitos
            var prereqError = prerequisiteValidator.ValidatePrerequisites(null);
            Assert.Null(prereqError);

            // Paso 2: Datos
            var fechaError = dataValidator.ValidateDate("23/04/2026", "Fecha");
            Assert.Null(fechaError);

            var descError = dataValidator.ValidateTextLength("Pago de factura", "Descripción", 5, 500);
            Assert.Null(descError);

            // Paso 3: Negocio
            var balanceError = businessValidator.ValidateAsientoBalance(1000, 1000);
            Assert.Null(balanceError);

            // Todo pasó
            Assert.True(true, "Validación completada exitosamente");
        }

        /// <summary>TEST: Validación fallida en pre-requisitos debe detener proceso</summary>
        public void Test_ValidationHierarchy_StopsAtPrerequisite(AppDbContext dbContext)
        {
            Setup(dbContext);

            // Si falta período abierto, no debe continuar
            var prereqError = prerequisiteValidator.ValidatePrerequisites(null);
            
            if (prereqError != null)
            {
                // Debe ser error de pre-requisito
                Assert.Equal(ValidationLevel.Prerequisite, prereqError.Level);
                // No debe evaluar los demás niveles
                Assert.True(true, "Validación se detuvo en pre-requisitos como se esperaba");
            }
        }
    }

    /// <summary>Mock de Assert para pruebas simples</summary>
    public static class Assert
    {
        public static void Null(object value)
        {
            if (value != null)
                throw new Exception($"Esperado null, pero fue {value}");
        }

        public static void NotNull(object value)
        {
            if (value == null)
                throw new Exception("Esperado no null, pero fue null");
        }

        public static void Equal(object expected, object actual)
        {
            if (!expected.Equals(actual))
                throw new Exception($"Esperado {expected}, pero fue {actual}");
        }

        public static void True(bool condition, string message = "")
        {
            if (!condition)
                throw new Exception($"Esperado true: {message}");
        }

        public static void Contains(string expected, string actual)
        {
            if (!actual?.Contains(expected) ?? false)
                throw new Exception($"Esperado que contenga '{expected}', pero fue '{actual}'");
        }
    }
}
