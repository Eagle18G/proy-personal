using System;
using System.Windows.Forms;

namespace SistemaContable_app.Services
{
    /// <summary>
    /// Representa un mensaje de validación con su contexto y metadatos.
    /// </summary>
    public class ValidationMessage
    {
        /// <summary>Nivel jerárquico de la validación.</summary>
        public ValidationLevel Level { get; set; }

        /// <summary>Mensaje descriptivo para el usuario.</summary>
        public string Message { get; set; }

        /// <summary>Código único de la validación (para rastreo/logging).</summary>
        public string Code { get; set; }

        /// <summary>Control que causó el error (para devolver el foco).</summary>
        public Control SourceControl { get; set; }

        /// <summary>Detalles técnicos adicionales (para logs).</summary>
        public string TechnicalDetails { get; set; }

        /// <summary>Sugerencia de cómo resolver el problema.</summary>
        public string Suggestion { get; set; }

        public ValidationMessage(
            ValidationLevel level,
            string message,
            string code = "",
            Control sourceControl = null,
            string suggestion = "",
            string technicalDetails = "")
        {
            Level = level;
            Message = message;
            Code = code ?? "";
            SourceControl = sourceControl;
            Suggestion = suggestion;
            TechnicalDetails = technicalDetails;
        }

        /// <summary>Obtiene el icono según el nivel de validación.</summary>
        public MessageBoxIcon GetIcon()
        {
            return Level switch
            {
                ValidationLevel.Prerequisite => MessageBoxIcon.Warning,
                ValidationLevel.Data => MessageBoxIcon.Exclamation,
                ValidationLevel.Business => MessageBoxIcon.Error,
                _ => MessageBoxIcon.Information
            };
        }

        /// <summary>Obtiene el título del diálogo según el nivel.</summary>
        public string GetTitle()
        {
            return Level switch
            {
                ValidationLevel.Prerequisite => "Acción no permitida",
                ValidationLevel.Data => "Dato inválido",
                ValidationLevel.Business => "Validación de negocio fallida",
                _ => "Notificación"
            };
        }

        /// <summary>Obtiene el color de fondo según el nivel.</summary>
        public System.Drawing.Color GetBackColor()
        {
            return Level switch
            {
                ValidationLevel.Prerequisite => System.Drawing.Color.FromArgb(255, 243, 224), // Naranja claro
                ValidationLevel.Data => System.Drawing.Color.FromArgb(255, 235, 205), // Naranja más claro
                ValidationLevel.Business => System.Drawing.Color.FromArgb(255, 224, 224), // Rojo claro
                _ => System.Drawing.Color.White
            };
        }

        /// <summary>Crea una representación completa del mensaje para mostrar.</summary>
        public string GetFormattedMessage()
        {
            var formatted = Message;
            if (!string.IsNullOrEmpty(Suggestion))
            {
                formatted += $"\n\n💡 Sugerencia: {Suggestion}";
            }
            return formatted;
        }
    }
}
