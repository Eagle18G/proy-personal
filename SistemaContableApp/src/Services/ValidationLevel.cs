namespace SistemaContable_app.Services
{
    /// <summary>
    /// Define los tres niveles de validación en orden jerárquico.
    /// Cada nivel es más crítico que el anterior.
    /// </summary>
    public enum ValidationLevel
    {
        /// <summary>Validación de pre-requisitos: verifica si el paso anterior existe.</summary>
        Prerequisite = 1,

        /// <summary>Validación de datos: verifica formato y lógica de los datos.</summary>
        Data = 2,

        /// <summary>Validación de negocio: verifica integridad de reglas contables.</summary>
        Business = 3
    }
}
