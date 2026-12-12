using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaContable_app.Models
{
    /// <summary>
    /// Representa un usuario que tiene acceso al sistema contable.
    /// </summary>
    public class Usuario
    {
        /// <summary>
        /// Identificador único del usuario en la base de datos.
        /// </summary>
        [Key]
        [Column("id_usuario")]
        public int Id { get; set; }

        /// <summary>
        /// Nombre completo o descriptivo del usuario.
        /// </summary>
        [Column("nombre")]
        public string? Nombre { get; set; }

        /// <summary>
        /// Nombre de usuario utilizado para iniciar sesión.
        /// </summary>
        [Column("username")]
        public string? Username { get; set; }

        /// <summary>
        /// Correo electrónico asociado a la cuenta de usuario.
        /// </summary>
        [Column("email")]
        public string? Email { get; set; }

        /// <summary>
        /// Contraseña cifrada del usuario.
        /// </summary>
        [Column("clave")]
        public string? Clave { get; set; }

        /// <summary>
        /// Indica si la cuenta del usuario está activa (true) o deshabilitada (false).
        /// </summary>
        [Column("activo")]
        public bool Activo { get; set; } = true;

        /// <summary>
        /// Colección de asientos contables que han sido registrados por este usuario.
        /// </summary>
        public virtual ICollection<AsientoContable> Asientos { get; set; } = new HashSet<AsientoContable>();
    }
}
