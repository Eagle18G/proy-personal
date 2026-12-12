using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaContable_app.Models
{
    /// <summary>
    /// Representa los saldos iniciales (balance de apertura) de las cuentas al inicio de un periodo contable.
    /// </summary>
    [Table("BalanceApertura")]
    public class BalanceApertura
    {
        /// <summary>
        /// Identificador único del registro de balance de apertura.
        /// </summary>
        [Key]
        [Column("id_balance")]
        public int Id { get; set; }

        /// <summary>
        /// Identificador del periodo contable al que pertenece este saldo inicial.
        /// </summary>
        [Column("id_periodo")]
        public int? PeriodoId { get; set; }

        /// <summary>
        /// Identificador de la cuenta contable afectada.
        /// </summary>
        [Column("id_cuenta")]
        public int? CuentaId { get; set; }

        /// <summary>
        /// Monto en el lado 'Debe' al inicio del periodo.
        /// </summary>
        [Column("debe")]
        public decimal? Debe { get; set; }

        /// <summary>
        /// Monto en el lado 'Haber' al inicio del periodo.
        /// </summary>
        [Column("haber")]
        public decimal? Haber { get; set; }

        /// <summary>
        /// Referencia al periodo contable asociado (Navegación EF).
        /// </summary>
        public Periodo? Periodo { get; set; }
        
        /// <summary>
        /// Referencia a la cuenta contable asociada (Navegación EF).
        /// </summary>
        public Cuenta? Cuenta { get; set; }
    }
}
