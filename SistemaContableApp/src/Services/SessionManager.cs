using SistemaContable_app.Models;

namespace SistemaContable_app.Services
{
    /// <summary>
    /// Gestiona la sesión global del usuario actual en todo el sistema.
    /// Evita tener que pasar IDs de usuario manualmente entre diferentes formularios.
    /// Actúa como un Singleton de estado global en memoria.
    /// </summary>
    public static class SessionManager
    {
        private static Usuario? _currentUser;

        /// <summary>
        /// Devuelve el usuario que ha iniciado sesión actualmente.
        /// Lanza excepción si se intenta acceder y no hay usuario (patrón fail-fast).
        /// </summary>
        public static Usuario CurrentUser
        {
            get
            {
                if (_currentUser == null)
                    throw new System.InvalidOperationException("Intento de acceso a un usuario no autenticado.");
                return _currentUser;
            }
        }

        /// <summary>
        /// Retorna verdadero si hay un usuario actualmente autenticado en el sistema.
        /// </summary>
        public static bool IsAuthenticated => _currentUser != null;

        /// <summary>
        /// Establece la sesión activa con el usuario especificado.
        /// </summary>
        /// <param name="user">El usuario verificado y autenticado.</param>
        public static void Login(Usuario user)
        {
            _currentUser = user ?? throw new System.ArgumentNullException(nameof(user));
        }

        /// <summary>
        /// Cierra la sesión activa actualizando el estado a no autenticado.
        /// </summary>
        public static void Logout()
        {
            _currentUser = null;
        }
    }
}

