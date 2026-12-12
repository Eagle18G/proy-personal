using System;
using System.Windows.Forms;
using SistemaContable_app.Data;

namespace SistemaContable_app.Services
{
    /// <summary>
    /// Valida pre-requisitos antes de permitir operaciones contables.
    /// Verifica que existan los pasos previos necesarios.
    /// </summary>
    public class PrerequisiteValidator : AccountingValidator
    {
        private readonly AppDbContext dbContext;

        public PrerequisiteValidator(AppDbContext context)
        {
            dbContext = context;
        }

        /// <summary>Valida que exista un período abierto antes de registrar asientos.</summary>
        public ValidationMessage ValidateOpenPeriod()
        {
            try
            {
                var openPeriod = dbContext.Periodos?.FirstOrDefault(p => p.Cerrado == false);
                
                if (openPeriod == null)
                {
                    return new ValidationMessage(
                        ValidationLevel.Prerequisite,
                        "Acción no permitida: Debe abrir un período contable antes de registrar transacciones.",
                        "PRE_NO_PERIOD",
                        null,
                        "Vaya a Gestión → Períodos y abra un nuevo período contable.",
                        "No existe período abierto en la base de datos."
                    );
                }
            }
            catch (Exception ex)
            {
                return new ValidationMessage(
                    ValidationLevel.Prerequisite,
                    "Error al verificar el período: No se pudo acceder a la base de datos.",
                    "PRE_DB_ERROR",
                    null,
                    "Verifique su conexión a la base de datos.",
                    ex.Message
                );
            }

            return null; // Válido
        }

        /// <summary>Valida que exista un plan de cuentas antes de registrar asientos.</summary>
        public ValidationMessage ValidateChartOfAccounts()
        {
            try
            {
                var cuentas = dbContext.Cuentas?.Count() ?? 0;
                
                if (cuentas == 0)
                {
                    return new ValidationMessage(
                        ValidationLevel.Prerequisite,
                        "Acción no permitida: Debe crear un Plan de Cuentas antes de registrar asientos.",
                        "PRE_NO_COAS",
                        null,
                        "Vaya a Gestión → Plan de Cuentas y cree al menos una cuenta contable.",
                        "No existen cuentas en la base de datos."
                    );
                }
            }
            catch (Exception ex)
            {
                return new ValidationMessage(
                    ValidationLevel.Prerequisite,
                    "Error al verificar el plan de cuentas.",
                    "PRE_COAS_ERROR",
                    null,
                    "Intente nuevamente.",
                    ex.Message
                );
            }

            return null;
        }

        /// <summary>Valida que exista un usuario activo en sesión.</summary>
        public ValidationMessage ValidateActiveSession()
        {
            var currentUser = SessionManager.IsAuthenticated ? SessionManager.CurrentUser : null;
            
            if (currentUser == null)
            {
                return new ValidationMessage(
                    ValidationLevel.Prerequisite,
                    "Acción no permitida: No hay usuario activo en sesión.",
                    "PRE_NO_USER",
                    null,
                    "Inicie sesión con sus credenciales de usuario.",
                    "UsuarioActual es nulo."
                );
            }

            return null;
        }

        /// <summary>Valida que exista una gestión activa.</summary>
        public ValidationMessage ValidateActiveGestion(int gestionId)
        {
            try
            {
                var gestion = dbContext.Gestiones?.FirstOrDefault(g => g.Id == gestionId);
                
                if (gestion == null)
                {
                    return new ValidationMessage(
                        ValidationLevel.Prerequisite,
                        "Acción no permitida: La gestión seleccionada no existe.",
                        "PRE_INVALID_GESTION",
                        null,
                        "Seleccione una gestión válida de la lista.",
                        $"Gestión con ID {gestionId} no encontrada."
                    );
                }
            }
            catch (Exception ex)
            {
                return new ValidationMessage(
                    ValidationLevel.Prerequisite,
                    "Error al validar la gestión.",
                    "PRE_GESTION_ERROR",
                    null,
                    "Intente nuevamente.",
                    ex.Message
                );
            }

            return null;
        }

        /// <summary>
        /// Ejecuta todas las validaciones de pre-requisitos comunes.
        /// </summary>
        public override ValidationMessage ValidatePrerequisites(object context)
        {
            // Verificar sesión activa
            var userError = ValidateActiveSession();
            if (userError != null) return userError;

            // Verificar período abierto
            var periodError = ValidateOpenPeriod();
            if (periodError != null) return periodError;

            // Verificar plan de cuentas
            var coasError = ValidateChartOfAccounts();
            if (coasError != null) return coasError;

            return null; // Todos los pre-requisitos se cumplen
        }
    }
}
