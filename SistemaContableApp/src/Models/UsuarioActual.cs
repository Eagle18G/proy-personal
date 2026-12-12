namespace SistemaContable_app.Models
{
    /// <summary>
    /// Clase estática en memoria para almacenar la sesión activa del usuario.
    /// Permite acceder rápidamente a la identidad del usuario logueado desde cualquier parte del sistema.
    /// </summary>
    public static class UsuarioActual
    {
        /// <summary>
        /// Identificador de base de datos del usuario autenticado.
        /// </summary>
        public static int Id { get; set; }
        
        /// <summary>
        /// Nombre completo o nombre de usuario de la cuenta autenticada.
        /// </summary>
        public static string Nombre { get; set; } = string.Empty;
        
        /// <summary>
        /// Rol asignado al usuario (ej. Administrador, Contador, Auxiliar).
        /// </summary>
        public static string Rol { get; set; } = string.Empty;
    }
}