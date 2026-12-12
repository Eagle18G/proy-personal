using System;
using SistemaContable_app.Data;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using SistemaContable_app.Models;
using SistemaContable_app.Services;

namespace SistemaContable_app.Forms
{
    /// <summary>
    /// Formulario para la gestión del Plan de Cuentas (CRUD).
    /// Permite crear, editar y eliminar cuentas contables (Activo, Pasivo, etc.).
    /// </summary>
    public partial class frmCuenta : BaseCrudForm
    {
        private Cuenta? _cuentaActual;
        private System.ComponentModel.BindingList<Cuenta>? _bindingCuentas;

        public frmCuenta() : base("Gestión de Cuentas", 900, 700)
        {
            InitializeBaseCrudControls();
        }

        protected override void CargarDatos()
        {
            try
            {
                using var ctx = new AppDbContext();
                var cuentas = ctx.Cuentas.AsNoTracking().ToList();
                _bindingCuentas = new System.ComponentModel.BindingList<Cuenta>(cuentas);
                dgvDatos!.DataSource = new BindingSource { DataSource = _bindingCuentas };
            }
            catch (Exception ex)
            {
                MostrarError("Error al cargar cuentas", ex);
            }
        }

        protected override void OnAgregar()
        {
            try
            {
                var dialog = new Form
                {
                    Text = "Nueva Cuenta",
                    Width = 400,
                    Height = 380,
                    StartPosition = FormStartPosition.CenterParent
                };

                var lblCodigo = new Label { Text = "Código:", Left = 20, Top = 20, Width = 100 };
                var txtCodigo = new TextBox { Left = 130, Top = 20, Width = 200 };
                
                var lblNombre = new Label { Text = "Nombre:", Left = 20, Top = 60, Width = 100 };
                var txtNombre = new TextBox { Left = 130, Top = 60, Width = 200 };
                
                var lblTipo = new Label { Text = "Tipo Cuenta:", Left = 20, Top = 100, Width = 100 };
                var cmbTipo = new ComboBox { Left = 130, Top = 100, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
                cmbTipo.Items.AddRange(new[] { "Activo", "Pasivo", "Capital", "Ingreso", "Gasto" });
                cmbTipo.SelectedIndex = 0;

                var lblNivel = new Label { Text = "Nivel:", Left = 20, Top = 140, Width = 100 };
                var txtNivel = new TextBox { Left = 130, Top = 140, Width = 200, Text = "1" };

                var lblTipoMov = new Label { Text = "Movimiento:", Left = 20, Top = 180, Width = 100 };
                var cmbTipoMov = new ComboBox { Left = 130, Top = 180, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
                cmbTipoMov.Items.AddRange(new[] { "Detalle", "Acumuladora" });
                cmbTipoMov.SelectedIndex = 0;

                var btnGuardar = new Button { Text = "Guardar", Left = 150, Top = 250, Width = 80 };
                btnGuardar.Click += (s, e) =>
                {
                    try
                    {
                        var codigo = txtCodigo.Text?.Trim() ?? string.Empty;
                        var nombre = txtNombre.Text?.Trim() ?? string.Empty;

                        if (string.IsNullOrEmpty(codigo))
                        {
                            MostrarInfo("El código es obligatorio.");
                            return;
                        }

                        if (string.IsNullOrEmpty(nombre))
                        {
                            MostrarInfo("El nombre es obligatorio.");
                            return;
                        }

                        // Validar duplicado de código
                        using var ctx = new AppDbContext();
                        var exists = ctx.Cuentas.Any(c => c.Codigo == codigo);
                        if (exists)
                        {
                            MostrarInfo($"Ya existe una cuenta con el código '{codigo}'. Elija otro código.");
                            return;
                        }

                        var nueva = new Cuenta
                        {
                            Codigo = codigo,
                            Nombre = nombre,
                            TipoCuenta = cmbTipo.SelectedItem?.ToString(),
                            Nivel = int.TryParse(txtNivel.Text, out int n) ? n : 1,
                            TipoMovimiento = cmbTipoMov.SelectedItem?.ToString()
                        };

                        ctx.Cuentas.Add(nueva);
                        ctx.SaveChanges();
                        MostrarExito("Cuenta agregada exitosamente");
                        _bindingCuentas?.Add(nueva);
                        dialog.Close();
                    }
                    catch (DbUpdateException dbEx)
                    {
                        // Detectar si es un error de constraint UNIQUE en BalanceApertura
                        var inner = dbEx.InnerException?.Message ?? dbEx.Message;
                        if (inner.IndexOf("BalanceApertura", StringComparison.OrdinalIgnoreCase) >= 0 
                            || inner.IndexOf("UNIQUE", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            MostrarInfo("No se puede crear la cuenta: ya existe un Balance de Apertura para esta combinación de Gestión y Cuenta. Elimine el Balance anterior o use una cuenta diferente.");
                        }
                        else
                        {
                            MostrarError($"Error al guardar. {inner}");
                        }
                    }
                    catch (Exception ex)
                    {
                        MostrarError("Error al guardar", ex);
                    }
                };

                dialog.Controls.AddRange(new Control[] { lblCodigo, txtCodigo, lblNombre, txtNombre, lblTipo, cmbTipo, lblNivel, txtNivel, lblTipoMov, cmbTipoMov, btnGuardar });
                dialog.ShowDialog();
            }
            catch (Exception ex)
            {
                MostrarError("Error", ex);
            }
        }

        protected override void OnEditar()
        {
            if (dgvDatos!.SelectedRows.Count == 0)
            {
                MostrarInfo("Seleccione una cuenta para editar.");
                return;
            }
            _cuentaActual = dgvDatos.SelectedRows[0].DataBoundItem as Cuenta;
            if (_cuentaActual == null) return;

            var dialog = new Form
            {
                Text = "Editar Cuenta",
                Width = 400,
                Height = 380,
                StartPosition = FormStartPosition.CenterParent
            };

            var lblCodigo = new Label { Text = "Código:", Left = 20, Top = 20, Width = 100 };
            var txtCodigo = new TextBox { Left = 130, Top = 20, Width = 200, Text = _cuentaActual.Codigo ?? "" };

            var lblNombre = new Label { Text = "Nombre:", Left = 20, Top = 60, Width = 100 };
            var txtNombre = new TextBox { Left = 130, Top = 60, Width = 200, Text = _cuentaActual.Nombre ?? "" };

            var lblTipo = new Label { Text = "Tipo Cuenta:", Left = 20, Top = 100, Width = 100 };
            var cmbTipo = new ComboBox { Left = 130, Top = 100, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbTipo.Items.AddRange(new[] { "Activo", "Pasivo", "Capital", "Ingreso", "Gasto" });
            cmbTipo.SelectedItem = _cuentaActual.TipoCuenta ?? "Activo";

            var lblNivel = new Label { Text = "Nivel:", Left = 20, Top = 140, Width = 100 };
            var txtNivel = new TextBox { Left = 130, Top = 140, Width = 200, Text = _cuentaActual.Nivel?.ToString() ?? "1" };

            var lblTipoMov = new Label { Text = "Movimiento:", Left = 20, Top = 180, Width = 100 };
            var cmbTipoMov = new ComboBox { Left = 130, Top = 180, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbTipoMov.Items.AddRange(new[] { "Detalle", "Acumuladora" });
            cmbTipoMov.SelectedItem = _cuentaActual.TipoMovimiento ?? "Detalle";

            var btnGuardar = new Button { Text = "Guardar Cambios", Left = 130, Top = 250, Width = 120 };
            btnGuardar.Click += (s, e) =>
            {
                try
                {
                    var codigo = txtCodigo.Text?.Trim() ?? string.Empty;
                    var nombre = txtNombre.Text?.Trim() ?? string.Empty;

                    if (string.IsNullOrEmpty(codigo)) { MostrarInfo("El código es obligatorio."); return; }
                    if (string.IsNullOrEmpty(nombre)) { MostrarInfo("El nombre es obligatorio."); return; }

                    using var ctx = new AppDbContext();
                    var cuentaDb = ctx.Cuentas.Find(_cuentaActual.Id);
                    if (cuentaDb == null) { MostrarError("La cuenta ya no existe en la base de datos."); return; }

                    // Verificar duplicado de código (excluyendo la cuenta actual)
                    if (ctx.Cuentas.Any(c => c.Codigo == codigo && c.Id != _cuentaActual.Id))
                    {
                        MostrarInfo($"Ya existe otra cuenta con el código '{codigo}'.");
                        return;
                    }

                    cuentaDb.Codigo = codigo;
                    cuentaDb.Nombre = nombre;
                    cuentaDb.TipoCuenta = cmbTipo.SelectedItem?.ToString();
                    cuentaDb.Nivel = int.TryParse(txtNivel.Text, out int n) ? n : 1;
                    cuentaDb.TipoMovimiento = cmbTipoMov.SelectedItem?.ToString();
                    ctx.SaveChanges();

                    MostrarExito("Cuenta actualizada correctamente.");
                    CargarDatos(); // Recargar la lista
                    dialog.Close();
                }
                catch (Exception ex)
                {
                    MostrarError("Error al actualizar la cuenta.", ex);
                }
            };

            dialog.Controls.AddRange(new Control[] { lblCodigo, txtCodigo, lblNombre, txtNombre, lblTipo, cmbTipo, lblNivel, txtNivel, lblTipoMov, cmbTipoMov, btnGuardar });
            dialog.ShowDialog();
        }

        protected override void OnEliminar()
        {
            if (dgvDatos!.SelectedRows.Count == 0)
            {
                MostrarInfo("Seleccione una cuenta para eliminar");
                return;
            }

            if (!ConfirmarAccion("¿Desea eliminar esta cuenta?"))
                return;

            try
            {
                var cuenta = dgvDatos.SelectedRows[0].DataBoundItem as Cuenta;
                if (cuenta != null)
                {
                    using var ctx = new AppDbContext();
                    
                    // Verificar si la cuenta está siendo utilizada en algún detalle de asiento
                    bool enUso = ctx.DetallesAsiento.Any(d => d.CuentaId == cuenta.Id);
                    if (enUso)
                    {
                        MostrarError("No se puede eliminar la cuenta porque ya está siendo utilizada en uno o más asientos contables.");
                        return;
                    }

                    ctx.Cuentas.Remove(cuenta);
                    ctx.SaveChanges();
                    MostrarExito("Cuenta eliminada");
                    _bindingCuentas?.Remove(cuenta);
                }
            }
            catch (Exception ex)
            {
                MostrarError("Error al eliminar", ex);
            }
        }

        protected override void OnGuardar()
        {
            // Las cuentas se guardan inmediatamente con cada operación.
            CargarDatos();
            MostrarInfo("Las cuentas se guardan automáticamente.\nUse 'Editar' para modificar una cuenta existente.");
        }
    }
}
