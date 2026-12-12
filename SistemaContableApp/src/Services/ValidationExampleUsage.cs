using System;
using System.Windows.Forms;
using SistemaContable_app.Data;
using SistemaContable_app.Services;

namespace SistemaContable_app.Examples
{
    /// <summary>
    /// Ejemplo de implementación del sistema de validación inteligente.
    /// Este archivo demuestra cómo usar los validadores en formularios.
    /// </summary>
    public class ValidationExampleUsage
    {
        private AppDbContext dbContext;
        private PrerequisiteValidator prerequisiteValidator;
        private DataValidator dataValidator;
        private BusinessValidator businessValidator;

        public void InitializeValidators(AppDbContext context)
        {
            dbContext = context;
            prerequisiteValidator = new PrerequisiteValidator(context);
            dataValidator = new DataValidator();
            businessValidator = new BusinessValidator(context);
        }

        // =========== EJEMPLOS DE USO ===========

        /// <summary>Ejemplo 1: Registrar un nuevo asiento contable</summary>
        public void Example_RegisterNewEntry(
            TextBox txtFecha,
            TextBox txtDescripcion,
            TextBox txtMontoDebe,
            TextBox txtMontoHaber,
            ComboBox cmbCuenta)
        {
            // PASO 1: Validación de Pre-requisitos
            var prereqError = prerequisiteValidator.ValidatePrerequisites(null);
            if (prereqError != null)
            {
                prerequisiteValidator.ShowValidationDialog(prereqError);
                return;
            }

            // PASO 2: Validación de Datos
            // Validar fecha
            var dateError = dataValidator.ValidateDate(txtFecha.Text, "Fecha", txtFecha);
            if (dateError != null)
            {
                dataValidator.ShowValidationDialog(dateError);
                return;
            }

            // Validar descripción
            var descError = dataValidator.ValidateTextLength(txtDescripcion.Text, "Descripción", 5, 500, txtDescripcion);
            if (descError != null)
            {
                dataValidator.ShowValidationDialog(descError);
                return;
            }

            // Validar montos
            var debeError = dataValidator.ValidatePositiveNumber(txtMontoDebe.Text, "Monto Debe", txtMontoDebe);
            if (debeError != null)
            {
                dataValidator.ShowValidationDialog(debeError);
                return;
            }

            var haberError = dataValidator.ValidatePositiveNumber(txtMontoHaber.Text, "Monto Haber", txtMontoHaber);
            if (haberError != null)
            {
                dataValidator.ShowValidationDialog(haberError);
                return;
            }

            // PASO 3: Validación de Negocio
            // Validar balance del asiento
            decimal.TryParse(txtMontoDebe.Text, out var montoDebe);
            decimal.TryParse(txtMontoHaber.Text, out var montoHaber);

            var balanceError = businessValidator.ValidateAsientoBalance(montoDebe, montoHaber);
            if (balanceError != null)
            {
                businessValidator.ShowValidationDialog(balanceError);
                return;
            }

            // Validar período
            DateTime.TryParse(txtFecha.Text, out var fecha);
            var periodError = businessValidator.ValidatePeriodForDate(fecha, txtFecha);
            if (periodError != null)
            {
                businessValidator.ShowValidationDialog(periodError);
                return;
            }

            // Si todas las validaciones pasaron
            MessageBox.Show("✓ Validaciones completadas. El asiento puede registrarse.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>Ejemplo 2: Validar un campo numérico en tiempo real</summary>
        public void Example_ValidateNumericField_OnChange(TextBox textBox, string fieldName)
        {
            textBox.TextChanged += (sender, e) =>
            {
                var error = dataValidator.ValidateNumericField(textBox.Text, fieldName, textBox);
                if (error != null)
                {
                    textBox.BackColor = System.Drawing.Color.FromArgb(255, 224, 224); // Rojo claro
                }
                else
                {
                    textBox.BackColor = System.Drawing.Color.White;
                }
            };
        }

        /// <summary>Ejemplo 3: Guardar asiento con validación completa</summary>
        public bool Example_SaveAsiento(
            DateTime fecha,
            string descripcion,
            decimal montoDebe,
            decimal montoHaber,
            int cuentaDeId,
            int cuentaHaberId)
        {
            // Ejecutar todas las validaciones y mostrar resultado
            var dataError = dataValidator.ValidatePositiveNumber(montoDebe.ToString(), "Monto Debe");
            if (dataError != null)
            {
                dataValidator.ShowValidationDialog(dataError);
                return false;
            }

            var businessError = businessValidator.ValidateAsientoBalance(montoDebe, montoHaber);
            if (businessError != null)
            {
                businessValidator.ShowValidationDialog(businessError);
                return false;
            }

            // Si todo está bien, guardar
            // ... lógica de guardado aquí ...

            MessageBox.Show("Asiento guardado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return true;
        }

        /// <summary>Ejemplo 4: Validación de datos en un formulario de usuario</summary>
        public bool Example_RegisterUser(
            string email,
            string username,
            string password,
            TextBox txtEmail,
            TextBox txtUsername,
            TextBox txtPassword)
        {
            // Validar email
            var emailError = dataValidator.ValidateEmail(email, txtEmail);
            if (emailError != null)
            {
                dataValidator.ShowValidationDialog(emailError);
                return false;
            }

            // Validar nombre de usuario
            var usernameError = dataValidator.ValidateTextLength(username, "Usuario", 3, 20, txtUsername);
            if (usernameError != null)
            {
                dataValidator.ShowValidationDialog(usernameError);
                return false;
            }

            // Validar contraseña
            var passError = dataValidator.ValidateTextLength(password, "Contraseña", 6, 20, txtPassword);
            if (passError != null)
            {
                dataValidator.ShowValidationDialog(passError);
                return false;
            }

            MessageBox.Show("Usuario registrado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return true;
        }

        /// <summary>Ejemplo 5: Validación de cuotas/saldos con restricciones</summary>
        public bool Example_ApplyMovement(
            int accountId,
            decimal amount,
            string movementType)
        {
            // Validar que la cuenta existe y es del tipo correcto
            var accountError = businessValidator.ValidateAccountType(accountId);
            if (accountError != null)
            {
                businessValidator.ShowValidationDialog(accountError);
                return false;
            }

            // Validar que la cuenta no quede en negativo
            var balanceError = businessValidator.ValidateAccountBalance(accountId, -amount);
            if (balanceError != null)
            {
                businessValidator.ShowValidationDialog(balanceError);
                return false;
            }

            // Validar restricciones de la cuenta
            var restrictionError = businessValidator.ValidateAccountMovementRestriction(accountId, amount, movementType);
            if (restrictionError != null)
            {
                businessValidator.ShowValidationDialog(restrictionError);
                return false;
            }

            MessageBox.Show("Movimiento aplicado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return true;
        }
    }
}
