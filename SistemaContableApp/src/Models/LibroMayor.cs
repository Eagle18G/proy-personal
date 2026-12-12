using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaContable_app.Models
{
    /// <summary>
    /// Modelo que representa los registros del Libro Mayor,
    /// agrupando saldos y acumulando totales (debe, haber) por cada cuenta.
    /// </summary>
    [Table("LibroMayor")]
    public class LibroMayor
    {
        /// <summary>
        /// Identificador único del registro en el libro mayor.
        /// </summary>
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Identificador de la cuenta contable mayorizada.
        /// </summary>
        public int CuentaId { get; set; }

        /// <summary>
        /// Nombre descriptivo de la cuenta mayorizada.
        /// </summary>
        public string? CuentaNombre { get; set; }

        /// <summary>
        /// Saldo que traía la cuenta de periodos o ejercicios anteriores.
        /// </summary>
        [Column(TypeName = "decimal(18, 2)")]
        public decimal SaldoAnterior { get; set; }

        /// <summary>
        /// Sumatoria total de movimientos en el Debe.
        /// </summary>
        [Column(TypeName = "decimal(18, 2)")]
        public decimal TotalDebe { get; set; }

        /// <summary>
        /// Sumatoria total de movimientos en el Haber.
        /// </summary>
        [Column(TypeName = "decimal(18, 2)")]
        public decimal TotalHaber { get; set; }

        /// <summary>
        /// Saldo actualizado tras calcular (SaldoAnterior + TotalDebe - TotalHaber) según la naturaleza de la cuenta.
        /// </summary>
        [Column(TypeName = "decimal(18, 2)")]
        public decimal SaldoActual { get; set; }
    }
}
