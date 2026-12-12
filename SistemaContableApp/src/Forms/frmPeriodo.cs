using System;
using SistemaContable_app.Data;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using SistemaContable_app.Models;
using SistemaContable_app.Services;

namespace SistemaContable_app.Forms
{
    /// <summary>
    /// Formulario para la gestión de Períodos Contables (CRUD).
    /// Permite abrir o cerrar periodos mensuales/anuales para habilitar el registro de transacciones.
    /// </summary>
    public partial class frmPeriodo : Form
    {

        private DataGridView dgvPeriodos = null!;
        private Button btnAgregar = null!;
        private Button btnEditar = null!;
        private Button btnEliminar = null!;
        private Button btnRefrescar = null!;
        private Button btnGuardar = null!;
        private Button btnTogglePeriodo = null!; // Abre o cierra el período seleccionado

        // Controles de entrada de datos
        private DateTimePicker dtpFechaIni = null!;
        private DateTimePicker dtpFechaFin = null!;
        private ComboBox cmbEstado = null!;
        private ComboBox cmbGestion = null!;

        private Periodo? _periodoActual;

        public frmPeriodo()
        {
            InitializeComponent();
            ThemeHelper.ApplyModernFormStyle(this);
        }

        private void InitializeComponent()
        {
            this.Text = "Gestión de Períodos";
            this.Size = new System.Drawing.Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;

            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            // Sección de entrada de datos
            var panelDatos = new Panel { Dock = DockStyle.Top, Height = 150, BorderStyle = BorderStyle.Fixed3D, Padding = new Padding(10) };

            var lblFechaIni = new Label { Text = "Fecha Inicio:", Left = 10, Top = 10, Width = 100 };
            dtpFechaIni = new DateTimePicker { Left = 120, Top = 10, Width = 150, Format = DateTimePickerFormat.Short };

            var lblFechaFin = new Label { Text = "Fecha Fin:", Left = 10, Top = 40, Width = 100 };
            dtpFechaFin = new DateTimePicker { Left = 120, Top = 40, Width = 150, Format = DateTimePickerFormat.Short };

            var lblEstado = new Label { Text = "Estado:", Left = 10, Top = 70, Width = 100 };
            cmbEstado = new ComboBox { Left = 120, Top = 70, Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbEstado.Items.AddRange(new[] { "Abierto", "Cerrado" });
            cmbEstado.SelectedIndex = 0;

            var lblGestion = new Label { Text = "Gestión:", Left = 10, Top = 100, Width = 100 };
            cmbGestion = new ComboBox { Left = 120, Top = 100, Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };

            panelDatos.Controls.AddRange(new Control[] { lblFechaIni, dtpFechaIni, lblFechaFin, dtpFechaFin, lblEstado, cmbEstado, lblGestion, cmbGestion });

            dgvPeriodos = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            ThemeHelper.ApplyModernStyle(dgvPeriodos);
            dgvPeriodos.CellPainting += ThemeHelper.HandleStatusPainting;
            ConfigurarDataGridView();

            btnAgregar = new Button { Text = "Agregar", Width = 100, Margin = new Padding(5) };
            btnAgregar.Click += BtnAgregar_Click;

            btnEditar = new Button { Text = "Editar", Width = 100, Margin = new Padding(5) };
            btnEditar.Click += BtnEditar_Click;

            btnEliminar = new Button { Text = "Eliminar", Width = 100, Margin = new Padding(5) };
            btnEliminar.Click += BtnEliminar_Click;

            btnRefrescar = new Button { Text = "Refrescar", Width = 100, Margin = new Padding(5) };
            btnRefrescar.Click += BtnRefrescar_Click;

            btnGuardar = new Button { Text = "Guardar", Width = 100, Margin = new Padding(5) };
            btnGuardar.Click += BtnGuardar_Click;

            btnTogglePeriodo = new Button { Text = "🔓 Abrir / 🔒 Cerrar", Width = 150, Margin = new Padding(5) };
            btnTogglePeriodo.Click += BtnTogglePeriodo_Click;
            ThemeHelper.StyleButton(btnTogglePeriodo, true);

            var panelBotones = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 40 };
            panelBotones.Controls.AddRange(new Control[] { btnAgregar, btnEditar, btnEliminar, btnRefrescar, btnGuardar, btnTogglePeriodo });

            panel.Controls.Add(dgvPeriodos);
            panel.Controls.Add(panelBotones);
            panel.Controls.Add(panelDatos);
            this.Controls.Add(panel);

            Load += (s, e) =>
            {
                CargarGestiones();
                CargarDatos();
            };
        }

        private void ConfigurarDataGridView()
        {
            dgvPeriodos.Columns.Clear();
            dgvPeriodos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "Id", ReadOnly = true, Width = 50 });
            dgvPeriodos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "FechaInicio", HeaderText = "Fecha Inicio", DefaultCellStyle = new DataGridViewCellStyle { Format = "d" } });
            dgvPeriodos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "FechaFin", HeaderText = "Fecha Fin", DefaultCellStyle = new DataGridViewCellStyle { Format = "d" } });
            dgvPeriodos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Estado", HeaderText = "Estado" });
            dgvPeriodos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "AnioGestion", HeaderText = "Año Gestión" });
        }

        private void CargarGestiones()
        {
            try
            {
                using var context = new AppDbContext();
                var gestiones = context.Gestiones.AsNoTracking().ToList();
                cmbGestion.DataSource = gestiones.Select(g => new { g.Id, Display = g.Anio.ToString() }).ToList();
                cmbGestion.DisplayMember = "Display";
                cmbGestion.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar gestiones: {ex.Message}", "Error");
            }
        }

        private void CargarDatos()
        {
            try
            {
                using var context = new AppDbContext();
                var periodos = context.Periodos.Include(p => p.Gestion).AsNoTracking().ToList();
                dgvPeriodos.DataSource = periodos;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAgregar_Click(object? sender, EventArgs e)
        {
            try
            {
                if (cmbGestion.SelectedValue == null || cmbEstado.SelectedItem == null)
                {
                    MessageBox.Show("Seleccione una gestión y un estado.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var nombrePropuesto = $"{(cmbGestion.SelectedItem as dynamic)?.Display ?? (cmbGestion.SelectedItem?.ToString() ?? "")} ({dtpFechaIni.Value:yyyy-MM-dd} - {dtpFechaFin.Value:yyyy-MM-dd})";
                
                var nuevoPeriodo = new Periodo
                {
                    FechaInicio = dtpFechaIni.Value,
                    FechaFin = dtpFechaFin.Value,
                    Cerrado = (cmbEstado.SelectedItem?.ToString() ?? "Abierto").ToLower() switch
                    {
                        "cerrado" => true,
                        _ => false
                    },
                    GestionId = Convert.ToInt32(cmbGestion.SelectedValue),
                    Nombre = nombrePropuesto
                };

                var validationContext = new ValidationContext(nuevoPeriodo);
                var validationResults = new List<ValidationResult>();
                if (!Validator.TryValidateObject(nuevoPeriodo, validationContext, validationResults, true))
                {
                    var errorMessages = validationResults.Select(vr => vr.ErrorMessage);
                    MessageBox.Show(string.Join("\n", errorMessages), "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                
                using var context = new AppDbContext();
                if (context.Periodos.Any(p => p.Nombre == nombrePropuesto))
                {
                    MessageBox.Show("Ya existe un período con el mismo nombre. Verifique la gestión y las fechas.", "Error de duplicado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                context.Periodos.Add(nuevoPeriodo);
                context.SaveChanges();

                MessageBox.Show("Período agregado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarDatos();

                dtpFechaIni.Value = DateTime.Now;
                dtpFechaFin.Value = DateTime.Now;
                cmbEstado.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                var baseEx = ex.GetBaseException();
                MessageBox.Show($"Error al agregar: {ex.Message}\nDetalle: {baseEx.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEditar_Click(object? sender, EventArgs e)
        {
            if (dgvPeriodos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un período para editar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvPeriodos.SelectedRows[0].DataBoundItem is Periodo periodoSeleccionado)
            {
                _periodoActual = periodoSeleccionado;

                dtpFechaIni.Value = _periodoActual.FechaInicio;
                dtpFechaFin.Value = _periodoActual.FechaFin;
                var estadoStr = (_periodoActual.Cerrado ?? false) ? "Cerrado" : "Abierto";
                cmbEstado.SelectedItem = estadoStr;
                if (_periodoActual.GestionId.HasValue)
                {
                    cmbGestion.SelectedValue = _periodoActual.GestionId.Value;
                }
                else
                {
                    cmbGestion.SelectedIndex = -1;
                }

                MessageBox.Show("Modifique los datos y haga clic en Guardar.", "Info");
            }
        }

        private void BtnEliminar_Click(object? sender, EventArgs e)
        {
            if (dgvPeriodos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un período para eliminar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Está seguro que desea eliminar este período?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            if (dgvPeriodos.SelectedRows[0].DataBoundItem is Periodo periodoSeleccionado)
            {
                try
                {
                    using var context = new AppDbContext();
                    bool tieneAsientos = context.Asientos.Any(a => a.PeriodoId == periodoSeleccionado.Id);
                    if (tieneAsientos)
                    {
                        MessageBox.Show("No se puede eliminar el período porque tiene asientos contables asociados. Debe eliminar o reubicar primero los asientos contables.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    var periodo = context.Periodos.Find(periodoSeleccionado.Id);
                    if (periodo != null)
                    {
                        context.Periodos.Remove(periodo);
                        context.SaveChanges();
                        MessageBox.Show("Período eliminado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarDatos();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnRefrescar_Click(object? sender, EventArgs e)
        {
            CargarDatos();
        }

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            if (_periodoActual == null)
            {
                MessageBox.Show("Primero debe seleccionar un período y hacer clic en Editar.", "Info");
                return;
            }

            try
            {
                using var context = new AppDbContext();
                var periodo = context.Periodos.Find(_periodoActual.Id);
                if (periodo != null)
                {
                    var nombrePropuesto = $"{(cmbGestion.SelectedItem as dynamic)?.Display ?? (cmbGestion.SelectedItem?.ToString() ?? "")} ({dtpFechaIni.Value:yyyy-MM-dd} - {dtpFechaFin.Value:yyyy-MM-dd})";
                    
                    periodo.FechaInicio = dtpFechaIni.Value;
                    periodo.FechaFin = dtpFechaFin.Value;
                    periodo.Cerrado = (cmbEstado.SelectedItem?.ToString() ?? "Abierto").ToLower() switch
                    {
                        "cerrado" => true,
                        _ => false
                    };
                    
                    if (cmbGestion.SelectedValue == null)
                    {
                        MessageBox.Show("Seleccione una gestión válida antes de guardar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    periodo.GestionId = Convert.ToInt32(cmbGestion.SelectedValue);
                    periodo.Nombre = nombrePropuesto;

                    var validationContext = new ValidationContext(periodo);
                    var validationResults = new List<ValidationResult>();
                    if (!Validator.TryValidateObject(periodo, validationContext, validationResults, true))
                    {
                        var errorMessages = validationResults.Select(vr => vr.ErrorMessage);
                        MessageBox.Show(string.Join("\n", errorMessages), "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (context.Periodos.Any(p => p.Nombre == nombrePropuesto && p.Id != _periodoActual.Id))
                    {
                        MessageBox.Show("Ya existe otro período con el mismo nombre. Verifique la gestión y las fechas.", "Error de duplicado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    context.SaveChanges();
                    MessageBox.Show("Período actualizado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarDatos();
                    _periodoActual = null;
                }
            }
            catch (Exception ex)
            {
                var baseEx = ex.GetBaseException();
                MessageBox.Show($"Error al guardar: {ex.Message}\nDetalle: {baseEx.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void BtnTogglePeriodo_Click(object? sender, EventArgs e)
        {
            if (dgvPeriodos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un período para abrir o cerrar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvPeriodos.SelectedRows[0].DataBoundItem is not Periodo periodoSeleccionado)
                return;

            bool estaCerrado = periodoSeleccionado.Cerrado ?? false;
            string accion = estaCerrado ? "ABRIR" : "CERRAR";
            string icono  = estaCerrado ? "🔓" : "🔒";

            var confirmacion = MessageBox.Show(
                $"{icono} ¿Desea {accion} el período '{periodoSeleccionado.Nombre}'?\n\n" +
                (estaCerrado
                    ? "Al abrirlo podrá registrar asientos en este período."
                    : "Al cerrarlo NO podrá registrar nuevos asientos en este período."),
                $"Confirmar {accion}",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacion != DialogResult.Yes) return;

            try
            {
                using var context = new AppDbContext();
                var periodo = context.Periodos.Find(periodoSeleccionado.Id);
                if (periodo == null)
                {
                    MessageBox.Show("El período ya no existe.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    CargarDatos();
                    return;
                }

                periodo.Cerrado = !estaCerrado; // Alternar estado
                context.SaveChanges();

                string resultado = periodo.Cerrado == true ? "CERRADO 🔒" : "ABIERTO 🔓";
                MessageBox.Show($"Período actualizado correctamente.\nEstado actual: {resultado}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cambiar el estado del período:\n{ex.GetBaseException().Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
