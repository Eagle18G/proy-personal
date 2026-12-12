using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaContable_app.Models
{
    /// <summary>
    /// Representa un asiento contable, que es el registro de una transacción financiera.
    /// Un asiento está compuesto por una cabecera y múltiples detalles (debe/haber).
    /// </summary>
    public class AsientoContable
    {
        /// <summary>
        /// Identificador único del asiento contable en la base de datos.
        /// </summary>
        [Key]
        [Column("id_asiento")]
        public int Id { get; set; }
        
        /// <summary>
        /// Fecha en la que se realizó o registró el asiento contable.
        /// </summary>
        [Column("fecha")]
        public DateTime? Fecha { get; set; }
        
        /// <summary>
        /// Glosa o descripción detallada de la transacción que originó el asiento.
        /// </summary>
        [Column("descripcion")]
        public string? Descripcion { get; set; }
        
        /// <summary>
        /// Estado actual del asiento (ej. Activo, Anulado, Pendiente).
        /// </summary>
        [Column("estado_a")]
        public string? EstadoA { get; set; }
        
        /// <summary>
        /// Clasificación del asiento (ej. Ingreso, Egreso, Traspaso).
        /// </summary>
        [Column("TipoAsiento")]
        public string? TipoAsiento { get; set; }
        
        /// <summary>
        /// Monto total o representativo asociado a este asiento contable.
        /// </summary>
        [Column("Monto", TypeName = "decimal(18, 2)")]
        public decimal? Monto { get; set; }

        /// <summary>
        /// Identificador del periodo contable al que pertenece este asiento.
        /// </summary>
        [Column("id_periodo")]
        public int? PeriodoId { get; set; }
        
        /// <summary>
        /// Identificador del usuario que creó o modificó el asiento.
        /// </summary>
        [Column("id_usuario")]
        public int? UsuarioId { get; set; }

        /// <summary>
        /// Referencia a la entidad del periodo contable asociado.
        /// </summary>
        [ForeignKey("PeriodoId")]
        public virtual Periodo? Periodo { get; set; }
        
        /// <summary>
        /// Referencia a la entidad del usuario que registró el asiento.
        /// </summary>
        [ForeignKey("UsuarioId")]
        public virtual Usuario? Usuario { get; set; }

        /// <summary>
        /// Colección de detalles del asiento (líneas que representan los movimientos al debe o al haber).
        /// </summary>
        public virtual ICollection<DetalleAsiento> Detalles { get; set; } = new HashSet<DetalleAsiento>();
    }
}

