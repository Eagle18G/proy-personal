using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaContable_app.Models
{
    /// <summary>
    /// Representa un periodo contable específico (ej. un mes) dentro de una gestión contable anual.
    /// </summary>
    public class Periodo
    {
        /// <summary>
        /// Identificador único del periodo contable en la base de datos.
        /// </summary>
        [Key]
        [Column("id_periodo")]
        public int Id { get; set; }
        
        /// <summary>
        /// Fecha en la que inicia este periodo contable.
        /// </summary>
        [Column("fecha_inicio")]
        public DateTime FechaInicio { get; set; }
        
        /// <summary>
        /// Fecha en la que finaliza este periodo contable.
        /// </summary>
        [Column("fecha_cierre")]
        public DateTime FechaFin { get; set; }
        
        /// <summary>
        /// Indica si el periodo ya ha sido cerrado, evitando la creación de nuevos asientos.
        /// </summary>
        [Column("cerrado")]
        public bool? Cerrado { get; set; }

        /// <summary>
        /// Nombre descriptivo del periodo (ej. "Enero 2026").
        /// </summary>
        [Column("nombre")]
        public string? Nombre { get; set; }

        /// <summary>
        /// Identificador de la gestión fiscal a la que pertenece este periodo.
        /// </summary>
        [Column("id_gestion")]
        public int? GestionId { get; set; }
        
        /// <summary>
        /// Referencia a la entidad de la Gestión Padre (Navegación EF).
        /// </summary>
        [ForeignKey("GestionId")]
        public virtual Gestion? Gestion { get; set; }

        /// <summary>
        /// Colección de asientos contables registrados dentro de este periodo.
        /// </summary>
        public virtual ICollection<AsientoContable> Asientos { get; set; } = new HashSet<AsientoContable>();
    }
}
