using System;

namespace SistemaContable_app.Services
{
    /// <summary>
    /// Proveedor de la configuración de base de datos.
    /// Define cómo la aplicación obtiene la cadena de conexión a SQL Server.
    /// </summary>
    public static class DatabaseConfig
    {
        /// <summary>
        /// Obtiene la cadena de conexión basada en el entorno de ejecución o valores predeterminados locales.
        /// </summary>
        /// <returns>Una cadena de conexión válida para Entity Framework Core.</returns>
        public static string GetConnectionString()
        {
            // 1. Prioridad: Variable de entorno (Recomendado para producción/GitHub Actions)
            // Esto permite que el servidor de despliegue inyecte la conexión real sin guardarla en código.
            var env = Environment.GetEnvironmentVariable("DB_CONNECTION");
            if (!string.IsNullOrWhiteSpace(env)) return env;

            // 2. Opción de autenticación: Windows Auth por defecto (Más seguro, no requiere contraseña en el código)
            var useWindows = Environment.GetEnvironmentVariable("DB_USE_WINDOWS_AUTH");
            if (string.IsNullOrWhiteSpace(useWindows) || useWindows != "0")
            {
                return "Server=localhost;Database=SistemaContableDB;Integrated Security=True;TrustServerCertificate=True;";
            }

            // 3. Fallback: Si se requiere SQL Auth explícito, se debe configurar vía variable de entorno 'DB_CONNECTION'
            // NO añadir contraseñas de producción aquí. Se usa local como respaldo temporal.
            return "Server=localhost;Database=SistemaContableDB;Integrated Security=True;TrustServerCertificate=True;";
        }
    }
}
