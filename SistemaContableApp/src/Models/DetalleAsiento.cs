using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaContable_app.Models
{
    /// <summary>
    /// Representa una línea individual (detalle) dentro de un asiento contable.
    /// Contiene el monto cargado (Debe) o abonado (Haber) a una cuenta específica.
    /// </summary>
    public class DetalleAsiento
    {
        /// <summary>
        /// Identificador único del detalle del asiento en la base de datos.
        /// </summary>
        [Key]
        [Column("id_detalle")]
        public int Id { get; set; }
        
        /// <summary>
        /// Monto cargado a la cuenta (lado izquierdo).
        /// </summary>
        [Column("debe", TypeName = "decimal(18, 2)")]
        public decimal? Debe { get; set; }
        
        /// <summary>
        /// Monto abonado a la cuenta (lado derecho).
        /// </summary>
        [Column("haber", TypeName = "decimal(18, 2)")]
        public decimal? Haber { get; set; }

        /// <summary>
        /// Identificador del asiento contable al que pertenece esta línea.
        /// </summary>
        [Column("id_asiento")]
        public int? AsientoId { get; set; }
        
        /// <summary>
        /// Identificador de la cuenta contable afectada por este detalle.
        /// </summary>
        [Column("id_cuenta")]
        public int? CuentaId { get; set; }

        /// <summary>
        /// Referencia a la entidad del asiento contable padre (Cabecera).
        /// </summary>
        [ForeignKey("AsientoId")]
        public virtual AsientoContable? Asiento { get; set; }
        
        /// <summary>
        /// Referencia a la entidad de la cuenta afectada en esta línea.
        /// </summary>
        [ForeignKey("CuentaId")]
        public virtual Cuenta? Cuenta { get; set; }
    }
}
