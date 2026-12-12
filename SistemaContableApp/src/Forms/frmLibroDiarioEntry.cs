using System;
using SistemaContable_app.Data;
using System.Windows.Forms;
using SistemaContable_app.Models;
using SistemaContable_app.Services;

namespace SistemaContable_app.Forms
{
    /// <summary>
    /// Formulario especializado para la captura rápida de entradas en el Libro Diario.
    /// Utilizado para agregar asientos y detalles desde una única interfaz simplificada.
    /// </summary>
    public partial class frmLibroDiarioEntry : Form
    {
        public LibroDiario LibroDiario { get; private set; }
        private bool _isEditing;

        public frmLibroDiarioEntry()
        {
            InitializeComponent();
            ThemeHelper.ApplyModernFormStyle(this);
            LibroDiario = new LibroDiario { Fecha = DateTime.Today };
            _isEditing = false;
            InitializeControls();
        }

        public frmLibroDiarioEntry(LibroDiario libroDiario)
        {
            InitializeComponent();
            ThemeHelper.ApplyModernFormStyle(this);
            LibroDiario = libroDiario;
            _isEditing = true;
            InitializeControls();
            LoadLibroDiarioData();
        }

        private void InitializeControls()
        {
            this.Text = _isEditing ? "Editar Entrada de Libro Diario" : "Nueva Entrada de Libro Diario";

            // Event handlers
            btnGuardar.Click += BtnGuardar_Click;
            btnCancelar.Click += BtnCancelar_Click;

            // Set default values or formats
            dtpFecha.Value = LibroDiario.Fecha;
            txtAsientoId.Text = LibroDiario.AsientoId > 0 ? LibroDiario.AsientoId.ToString() : string.Empty;
            // Inicializar ComboBox de cuentas con texto "codigo - nombre"
            using var context = new AppDbContext();
            var cuentas = context.Cuentas.ToList() ?? new System.Collections.Generic.List<Cuenta>();
            var displayList = cuentas.Select(c => new { Id = c.Id, Display = (c.Codigo + " - " + c.Nombre).Trim() }).ToList();
            cmbCuenta.DataSource = displayList;
            cmbCuenta.DisplayMember = "Display";
            cmbCuenta.ValueMember = "Id";
            // Seleccionar por CuentaId si fue proporcionado
            if (LibroDiario.CuentaId.HasValue)
            {
                cmbCuenta.SelectedValue = LibroDiario.CuentaId.Value;
            }
            txtDescripcion.Text = LibroDiario.Descripcion;
            txtDebe.Text = LibroDiario.Debe.ToString("F2");
            txtHaber.Text = LibroDiario.Haber.ToString("F2");
        }

        private void LoadLibroDiarioData()
        {
            dtpFecha.Value = LibroDiario.Fecha;
            txtAsientoId.Text = LibroDiario.AsientoId > 0 ? LibroDiario.AsientoId.ToString() : string.Empty;
            if (LibroDiario.CuentaId.HasValue)
            {
                cmbCuenta.SelectedValue = LibroDiario.CuentaId.Value;
            }
            txtDescripcion.Text = LibroDiario.Descripcion;
            txtDebe.Text = LibroDiario.Debe.ToString("F2");
            txtHaber.Text = LibroDiario.Haber.ToString("F2");
        }

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            if (ValidateInput())
            {
                LibroDiario.Fecha = dtpFecha.Value;
                // AsientoId solo se toma si se estaba editando
                if (_isEditing && int.TryParse(txtAsientoId.Text, out int aId))
                    LibroDiario.AsientoId = aId;

                // Guardar la cuenta seleccionada
                if (cmbCuenta.SelectedValue != null)
                {
                    LibroDiario.CuentaId = Convert.ToInt32(cmbCuenta.SelectedValue);
                    LibroDiario.Cuenta = cmbCuenta.Text;
                }
                LibroDiario.Descripcion = txtDescripcion.Text;
                LibroDiario.Debe = decimal.TryParse(txtDebe.Text, out var d) ? d : 0m;
                LibroDiario.Haber = decimal.TryParse(txtHaber.Text, out var h) ? h : 0m;

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void BtnCancelar_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private bool ValidateInput()
        {
            // Si estamos editando, validar que el AsientoId sea válido; al crear uno nuevo se genera automáticamente
            if (_isEditing)
            {
                if (!int.TryParse(txtAsientoId.Text, out int asientoId) || asientoId <= 0)
                {
                    MessageBox.Show("Por favor, ingrese un ID de Asiento válido (número entero positivo).", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtAsientoId.Focus();
                    return false;
                }
            }

            if (cmbCuenta.SelectedIndex < 0 || cmbCuenta.SelectedValue == null)
            {
                MessageBox.Show("Por favor, seleccione la Cuenta.", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbCuenta.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                MessageBox.Show("Por favor, ingrese la Descripción.", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtDescripcion.Focus();
                return false;
            }

            if (!decimal.TryParse(txtDebe.Text, out decimal debe) || debe < 0)
            {
                MessageBox.Show("Por favor, ingrese un valor válido para 'Debe' (número decimal no negativo).", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtDebe.Focus();
                return false;
            }

            if (!decimal.TryParse(txtHaber.Text, out decimal haber) || haber < 0)
            {
                MessageBox.Show("Por favor, ingrese un valor válido para 'Haber' (número decimal no negativo).", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtHaber.Focus();
                return false;
            }
            
            return true;
        }
    }
}
