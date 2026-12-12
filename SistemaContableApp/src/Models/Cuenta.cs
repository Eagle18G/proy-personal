using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaContable_app.Models
{
    /// <summary>
    /// Representa una cuenta contable en el plan de cuentas (ej. Activo, Pasivo, Caja, Bancos).
    /// </summary>
    public class Cuenta
    {
        /// <summary>
        /// Identificador único de la cuenta en la base de datos.
        /// </summary>
        [Key]
        [Column("id_cuenta")]
        public int Id { get; set; }
        
        /// <summary>
        /// Código jerárquico de la cuenta (ej. 1, 1.1, 1.1.1).
        /// </summary>
        [Column("codigo_cuenta")]
        public string? Codigo { get; set; }
        
        /// <summary>
        /// Nombre descriptivo de la cuenta (ej. "Caja General", "Bancos").
        /// </summary>
        [Column("nombre_cuenta")]
        public string? Nombre { get; set; }
        
        /// <summary>
        /// Clasificación de la cuenta (ej. Activo, Pasivo, Patrimonio, Ingreso, Egreso).
        /// </summary>
        [Column("tipo")]
        public string? TipoCuenta { get; set; }
        
        /// <summary>
        /// Indica si la cuenta recibe movimientos de "Deudor" o "Acreedor".
        /// </summary>
        [Column("tipoMovimiento")]
        public string? TipoMovimiento { get; set; }
        
        /// <summary>
        /// Nivel de profundidad en el plan de cuentas (1 = Raíz, 2 = Subcuenta, etc.).
        /// </summary>
        [Column("Nivel")]
        public int? Nivel { get; set; }

        /// <summary>
        /// Identificador de la cuenta padre (si es una subcuenta). Es nulo para cuentas de nivel 1.
        /// </summary>
        [Column("id_cuenta_padre")]
        public int? CuentaPadreId { get; set; }
        
        /// <summary>
        /// Referencia a la entidad de la cuenta padre, permitiendo navegar hacia arriba en la jerarquía.
        /// </summary>
        [ForeignKey("CuentaPadreId")]
        public virtual Cuenta? CuentaPadre { get; set; }
        
        /// <summary>
        /// Colección de subcuentas asociadas a esta cuenta (navegación hacia abajo en la jerarquía).
        /// </summary>
        public virtual ICollection<Cuenta> CuentasHijas { get; set; } = new HashSet<Cuenta>();

        /// <summary>
        /// Colección de detalles de asientos contables donde esta cuenta ha sido utilizada.
        /// </summary>
        public virtual ICollection<DetalleAsiento> Detalles { get; set; } = new HashSet<DetalleAsiento>();
    }
}
