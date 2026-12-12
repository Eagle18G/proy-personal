using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaContable_app.Models
{
    /// <summary>
    /// Representa una gestión contable, la cual agrupa un conjunto de periodos contables 
    /// (normalmente correspondiente a un año fiscal).
    /// </summary>
    public class Gestion
    {
        /// <summary>
        /// Identificador único de la gestión en la base de datos.
        /// </summary>
        [Key]
        [Column("id_gestion")]
        public int Id { get; set; }
        
        /// <summary>
        /// Año correspondiente a esta gestión fiscal.
        /// </summary>
        [Column("anio")]
        public int? Anio { get; set; }
        
        /// <summary>
        /// Fecha de inicio formal de la gestión contable.
        /// </summary>
        [Column("fecha_inicio")]
        public DateTime? FechaInicio { get; set; }
        
        /// <summary>
        /// Fecha de cierre (fin) de la gestión contable.
        /// </summary>
        [Column("fecha_cierre")]
        public DateTime? FechaFin { get; set; }
        
        /// <summary>
        /// Indica si la gestión ya fue cerrada y no admite modificaciones en sus periodos/asientos.
        /// </summary>
        [Column("cerrado")]
        public bool? Cerrado { get; set; }

        /// <summary>
        /// Colección de periodos contables (meses, trimestres, etc.) vinculados a esta gestión.
        /// </summary>
        public virtual ICollection<Periodo> Periodos { get; set; } = new HashSet<Periodo>();
    }
}
