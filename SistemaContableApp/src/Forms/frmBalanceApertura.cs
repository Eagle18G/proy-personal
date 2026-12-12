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
    /// Formulario para el registro del Balance de Apertura.
    /// Permite inicializar los saldos de las cuentas al inicio de una nueva gestión.
    /// </summary>
    public partial class frmBalanceApertura : BaseCrudForm
    {


        public frmBalanceApertura() : base("Balance de Apertura", 900, 600)
        {
            InitializeBaseCrudControls();
            InitializeCustomControls();
        }

        private void InitializeCustomControls()
        {
            // Crear un panel de datos pequeño para filtros/edición rápida
            panelDatos!.Height = 100;

            var lblPeriodo = new Label { Text = "Periodo:", Left = 10, Top = 10, Width = 80 };
            var cmbPeriodo = new ComboBox { Left = 100, Top = 10, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };

            var lblCuenta = new Label { Text = "Cuenta:", Left = 10, Top = 40, Width = 80 };
            var cmbCuenta = new ComboBox { Left = 100, Top = 40, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };

            panelDatos.Controls.AddRange(new Control[] { lblPeriodo, cmbPeriodo, lblCuenta, cmbCuenta });

            // Cargar datos para combos
            try
            {
                using var context = new AppDbContext();
                var periodos = context.Periodos.AsNoTracking().OrderByDescending(p => p.FechaInicio).ToList();
                cmbPeriodo.DataSource = periodos;
                cmbPeriodo.DisplayMember = "DisplayNombre";
                cmbPeriodo.ValueMember = "Id";

                var cuentas = context.Cuentas.AsNoTracking().ToList();
                cmbCuenta.DataSource = cuentas;
                cmbCuenta.DisplayMember = "Nombre";
                cmbCuenta.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MostrarError("Error cargando datos auxiliares", ex);
            }
        }

        protected override void CargarDatos()
        {
            try
            {
                using var context = new AppDbContext();
                var items = context.BalanceApertura.Include(b => b.Cuenta).Include(b => b.Periodo).AsNoTracking().ToList();
                dgvDatos!.AutoGenerateColumns = false;
                dgvDatos.Columns.Clear();

                dgvDatos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "Id", ReadOnly = true, Width = 60 });
                dgvDatos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PeriodoId", HeaderText = "Periodo" });
                dgvDatos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CuentaId", HeaderText = "Cuenta" });
                dgvDatos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Debe", HeaderText = "Debe", DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" } });
                dgvDatos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Haber", HeaderText = "Haber", DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" } });

                dgvDatos.DataSource = items;
            }
            catch (Exception ex)
            {
                MostrarError("Error al cargar balances", ex);
            }
        }

        protected override void OnAgregar()
        {
            var dialog = new Form { Text = "Nuevo Balance de Apertura", Width = 420, Height = 260, StartPosition = FormStartPosition.CenterParent };

            var lblPeriodo = new Label { Text = "Periodo:", Left = 10, Top = 20, Width = 80 };
            var cmbPeriodo = new ComboBox { Left = 100, Top = 20, Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };

            var lblCuenta = new Label { Text = "Cuenta:", Left = 10, Top = 60, Width = 80 };
            var cmbCuenta = new ComboBox { Left = 100, Top = 60, Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };

            var lblDebe = new Label { Text = "Debe:", Left = 10, Top = 100, Width = 80 };
            var txtDebe = new TextBox { Left = 100, Top = 100, Width = 150 };

            var lblHaber = new Label { Text = "Haber:", Left = 10, Top = 140, Width = 80 };
            var txtHaber = new TextBox { Left = 100, Top = 140, Width = 150 };

            var btnGuardar = new Button { Text = "Guardar", Left = 270, Top = 180, Width = 80 };

            // Cargar combos
            try
            {
                using var context = new AppDbContext();
                cmbPeriodo.DataSource = context.Periodos.AsNoTracking().OrderByDescending(p => p.FechaInicio).ToList();
                cmbPeriodo.DisplayMember = "DisplayNombre";
                cmbPeriodo.ValueMember = "Id";

                cmbCuenta.DataSource = context.Cuentas.AsNoTracking().ToList();
                cmbCuenta.DisplayMember = "Nombre";
                cmbCuenta.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MostrarError("Error cargando datos auxiliares", ex);
            }

            btnGuardar.Click += (s, e) =>
            {
                try
                {
                    var newItem = new BalanceApertura
                    {
                        PeriodoId = (int?)(cmbPeriodo.SelectedValue as int? ?? 0),
                        CuentaId = (int?)(cmbCuenta.SelectedValue as int? ?? 0),
                        Debe = decimal.TryParse(txtDebe.Text, out var d) ? d : 0m,
                        Haber = decimal.TryParse(txtHaber.Text, out var h) ? h : 0m
                    };

                    using var context = new AppDbContext();
                    context.BalanceApertura.Add(newItem);
                    context.SaveChanges();
                    MostrarExito("Balance agregado");
                    dialog.Close();
                    CargarDatos();
                }
                catch (Exception ex)
                {
                    MostrarError("Error guardando balance", ex);
                }
            };

            dialog.Controls.AddRange(new Control[] { lblPeriodo, cmbPeriodo, lblCuenta, cmbCuenta, lblDebe, txtDebe, lblHaber, txtHaber, btnGuardar });
            dialog.ShowDialog();
        }

        protected override void OnEditar()
        {
            if (dgvDatos!.SelectedRows.Count == 0)
            {
                MostrarInfo("Seleccione un registro para editar");
                return;
            }

            if (dgvDatos.SelectedRows[0].DataBoundItem is BalanceApertura item)
            {
                var dialog = new Form { Text = "Editar Balance", Width = 420, Height = 260, StartPosition = FormStartPosition.CenterParent };

                var lblDebe = new Label { Text = "Debe:", Left = 10, Top = 20, Width = 80 };
                var txtDebe = new TextBox { Left = 100, Top = 20, Width = 150, Text = (item.Debe ?? 0m).ToString("N2") };

                var lblHaber = new Label { Text = "Haber:", Left = 10, Top = 60, Width = 80 };
                var txtHaber = new TextBox { Left = 100, Top = 60, Width = 150, Text = (item.Haber ?? 0m).ToString("N2") };

                var btnGuardar = new Button { Text = "Guardar", Left = 270, Top = 140, Width = 80 };

                btnGuardar.Click += (s, e) =>
                {
                    try
                    {
                        using var context = new AppDbContext();
                        var dbItem = context.BalanceApertura.Find(item.Id);
                        if (dbItem != null)
                        {
                            dbItem.Debe = decimal.TryParse(txtDebe.Text, out var d) ? d : dbItem.Debe;
                            dbItem.Haber = decimal.TryParse(txtHaber.Text, out var h) ? h : dbItem.Haber;

                            context.SaveChanges();
                            MostrarExito("Balance actualizado");
                            dialog.Close();
                            CargarDatos();
                        }
                    }
                    catch (Exception ex)
                    {
                        MostrarError("Error actualizando balance", ex);
                    }
                };

                dialog.Controls.AddRange(new Control[] { lblDebe, txtDebe, lblHaber, txtHaber, btnGuardar });
                dialog.ShowDialog();
            }
        }

        protected override void OnEliminar()
        {
            if (dgvDatos!.SelectedRows.Count == 0)
            {
                MostrarInfo("Seleccione un registro para eliminar");
                return;
            }

            if (!ConfirmarAccion("¿Desea eliminar este balance?")) return;

            if (dgvDatos.SelectedRows[0].DataBoundItem is BalanceApertura item)
            {
                try
                {
                    using var context = new AppDbContext();
                    var dbItem = context.BalanceApertura.Find(item.Id);
                    if (dbItem != null)
                    {
                        context.BalanceApertura.Remove(dbItem);
                        context.SaveChanges();
                        MostrarExito("Balance eliminado");
                        CargarDatos();
                    }
                }
                catch (Exception ex)
                {
                    MostrarError("Error eliminando balance", ex);
                }
            }
        }

        protected override void OnGuardar()
        {
            try
            {
                using var context = new AppDbContext();
                context.SaveChanges();
                MostrarExito("Cambios guardados");
            }
            catch (Exception ex)
            {
                MostrarError("Error al guardar cambios", ex);
            }
        }
    }
}
