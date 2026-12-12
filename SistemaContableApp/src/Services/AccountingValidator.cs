using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SistemaContable_app.Services
{
    /// <summary>
    /// Clase base abstracta para todos los validadores.
    /// Define la estructura común para validación en tres niveles.
    /// </summary>
    public abstract class AccountingValidator
    {
        /// <summary>Realiza validación de pre-requisitos antes de cualquier acción.</summary>
        public virtual ValidationMessage ValidatePrerequisites(object context)
        {
            return null; // Sin errores
        }

        /// <summary>Valida el formato y la lógica de los datos.</summary>
        public virtual ValidationMessage ValidateData(object context)
        {
            return null;
        }

        /// <summary>Valida las reglas de negocio contable.</summary>
        public virtual ValidationMessage ValidateBusiness(object context)
        {
            return null;
        }

        /// <summary>
        /// Ejecuta todas las validaciones en orden jerárquico.
        /// El patrón de diseño utilizado es Template Method / Cadena de responsabilidad simple.
        /// Se detiene en el primer error encontrado (fail-fast) para evitar saturar al usuario con múltiples alertas simultáneas.
        /// </summary>
        public ValidationMessage ValidateAll(object context)
        {
            // Nivel 1: Pre-requisitos (Ej. ¿Hay sesión activa?, ¿Hay un periodo abierto?)
            // Si esto falla, no tiene sentido validar los datos.
            var prereqError = ValidatePrerequisites(context);
            if (prereqError != null)
                return prereqError;

            // Nivel 2: Datos (Ej. ¿El monto es un número válido?, ¿La fecha tiene el formato correcto?)
            // Si la data está corrupta o incompleta, no se puede evaluar la regla de negocio.
            var dataError = ValidateData(context);
            if (dataError != null)
                return dataError;

            // Nivel 3: Negocio (Ej. ¿El asiento está balanceado Debe=Haber?, ¿La cuenta permite saldo negativo?)
            // Evaluaciones complejas que requieren consultas a la base de datos o lógica financiera.
            var businessError = ValidateBusiness(context);
            if (businessError != null)
                return businessError;

            // Retorna null si todas las etapas fueron exitosas, indicando luz verde para continuar.
            return null;
        }

        /// <summary>Muestra un diálogo de validación al usuario.</summary>
        public void ShowValidationDialog(ValidationMessage message)
        {
            if (message == null) return;

            var dialog = new SmartValidationDialog(message);
            dialog.ShowDialog();
        }

        /// <summary>Realiza validación completa y muestra diálogo si hay errores.</summary>
        /// <returns>true si la validación pasó, false si falló.</returns>
        public bool ValidateAndShow(object context)
        {
            var error = ValidateAll(context);
            if (error != null)
            {
                ShowValidationDialog(error);
                return false;
            }
            return true;
        }
    }
}
