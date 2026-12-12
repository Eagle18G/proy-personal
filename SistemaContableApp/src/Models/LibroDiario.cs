using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaContable_app.Models
{
    /// <summary>
    /// Modelo que representa una vista plana o proyección del Libro Diario, 
    /// conteniendo las transacciones ordenadas de forma cronológica.
    /// </summary>
    [Table("LibroDiario")]
    public class LibroDiario
    {
        /// <summary>
        /// Identificador único del registro en el libro diario.
        /// </summary>
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Fecha en que ocurrió la transacción.
        /// </summary>
        public DateTime Fecha { get; set; }

        /// <summary>
        /// Identificador del asiento contable que originó este registro.
        /// </summary>
        public int AsientoId { get; set; }

        /// <summary>
        /// Nombre y/o código de la cuenta contable afectada.
        /// </summary>
        public string? Cuenta { get; set; }

        /// <summary>
        /// Descripción o glosa específica de este movimiento.
        /// </summary>
        public string? Descripcion { get; set; }

        /// <summary>
        /// Monto cargado (Debe) en esta línea del libro diario.
        /// </summary>
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Debe { get; set; }

        /// <summary>
        /// Monto abonado (Haber) en esta línea del libro diario.
        /// </summary>
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Haber { get; set; }

        /// <summary>
        /// Identificador de la cuenta contable de forma auxiliar, sin ser mapeado en BD.
        /// </summary>
        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public int? CuentaId { get; set; }
    }
}
