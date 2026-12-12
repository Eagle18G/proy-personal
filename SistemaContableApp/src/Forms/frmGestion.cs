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
    /// Formulario para la administración de Años Fiscales / Gestiones (CRUD).
    /// Define el año y los límites de fechas en los que operará la empresa.
    /// </summary>
    public partial class frmGestion : BaseCrudForm
    {
        private System.ComponentModel.BindingList<Gestion>? _bindingGestiones;

        public frmGestion() : base("Gestión de Años Fiscales", 900, 700)
        {
            InitializeBaseCrudControls();
        }

        protected override void CargarDatos()
        {
            try
            {
                using var context = new AppDbContext();
                var gestiones = context.Gestiones.AsNoTracking().ToList();
                _bindingGestiones = new System.ComponentModel.BindingList<Gestion>(gestiones);
                dgvDatos!.DataSource = new BindingSource { DataSource = _bindingGestiones };
            }
            catch (Exception ex)
            {
                MostrarError("Error al cargar gestiones", ex);
            }
        }

        protected override void OnAgregar()
        {
            try
            {
                var dialog = new Form
                {
                    Text = "Nuevo Año Fiscal",
                    Width = 400,
                    Height = 320, // Aumentar altura para nuevos campos
                    StartPosition = FormStartPosition.CenterParent
                };

                var lblAnio = new Label { Text = "Año:", Left = 20, Top = 20, Width = 100 };
                var numAnio = new NumericUpDown { Left = 130, Top = 20, Width = 200, Minimum = 2000, Maximum = 2100, Value = DateTime.Now.Year };

                var lblFechaInicio = new Label { Text = "Fecha de Inicio:", Left = 20, Top = 60, Width = 100 };
                var dtpFechaInicio = new DateTimePicker { Left = 130, Top = 60, Width = 200, Format = DateTimePickerFormat.Short };

                var lblFechaFin = new Label { Text = "Fecha de Fin:", Left = 20, Top = 100, Width = 100 };
                var dtpFechaFin = new DateTimePicker { Left = 130, Top = 100, Width = 200, Format = DateTimePickerFormat.Short };

                var lblEstado = new Label { Text = "Estado:", Left = 20, Top = 140, Width = 100 };
                var cmbEstado = new ComboBox { Left = 130, Top = 140, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
                cmbEstado.Items.AddRange(new[] { "Abierto", "Cerrado" });
                cmbEstado.SelectedItem = "Abierto";

                var btnGuardar = new Button { Text = "Guardar", Left = 150, Top = 220, Width = 80 };
                btnGuardar.Click += (s, e) =>
                    {
                        try
                        {
                            if (cmbEstado.SelectedItem == null)
                            {
                                MostrarInfo("Seleccione un estado válido.");
                                return;
                            }

                            var anio = (int)numAnio.Value;
                            
                            // Validar que no exista ya una gestión con ese año
                            using var context = new AppDbContext();
                            var existe = context.Gestiones.Any(g => g.Anio == anio);
                            if (existe)
                            {
                                MostrarInfo($"Ya existe una gestión para el año {anio}. Elija otro año.");
                                return;
                            }

                            var nueva = new Gestion
                            {
                                Anio = anio,
                                FechaInicio = dtpFechaInicio.Value,
                                FechaFin = dtpFechaFin.Value,
                                Cerrado = (cmbEstado.SelectedItem?.ToString() ?? "Abierto").ToLower() switch
                                {
                                    "cerrado" => true,
                                    "c" => true,
                                    "1" => true,
                                    "true" => true,
                                    _ => false
                                }
                            };

                            context.Gestiones.Add(nueva);
                            context.SaveChanges();
                            MostrarExito("Año fiscal agregado exitosamente");
                            _bindingGestiones?.Add(nueva);
                            dialog.Close();
                        }
                        catch (DbUpdateException dbEx)
                        {
                            var inner = dbEx.InnerException?.Message ?? dbEx.Message;
                            if (inner.IndexOf("Gestion", StringComparison.OrdinalIgnoreCase) >= 0
                                && inner.IndexOf("UNIQUE", StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                MostrarInfo($"Ya existe una gestión para el año especificado. Intente con otro año.");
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
                    };                dialog.Controls.AddRange(new Control[] { lblAnio, numAnio, lblFechaInicio, dtpFechaInicio, lblFechaFin, dtpFechaFin, lblEstado, cmbEstado, btnGuardar });
                dialog.ShowDialog();
            }
            catch (Exception ex)
            {
                MostrarError("Error al abrir el formulario", ex);
            }
        }

        protected override void OnEditar()
        {
            if (dgvDatos!.SelectedRows.Count == 0)
            {
                MostrarInfo("Seleccione una gestión para editar.");
                return;
            }

            var gestionActual = dgvDatos.SelectedRows[0].DataBoundItem as Gestion;
            if (gestionActual == null) return;

            try
            {
                var dialog = new Form
                {
                    Text = "Editar Año Fiscal",
                    Width = 400,
                    Height = 320,
                    StartPosition = FormStartPosition.CenterParent
                };

                var lblAnio = new Label { Text = "Año:", Left = 20, Top = 20, Width = 100 };
                var numAnio = new NumericUpDown { Left = 130, Top = 20, Width = 200, Minimum = 2000, Maximum = 2100, Value = gestionActual.Anio ?? DateTime.Now.Year };

                var lblFechaInicio = new Label { Text = "Fecha de Inicio:", Left = 20, Top = 60, Width = 100 };
                var dtpFechaInicio = new DateTimePicker { Left = 130, Top = 60, Width = 200, Format = DateTimePickerFormat.Short, Value = gestionActual.FechaInicio ?? DateTime.Now };

                var lblFechaFin = new Label { Text = "Fecha de Fin:", Left = 20, Top = 100, Width = 100 };
                var dtpFechaFin = new DateTimePicker { Left = 130, Top = 100, Width = 200, Format = DateTimePickerFormat.Short, Value = gestionActual.FechaFin ?? DateTime.Now };

                var lblEstado = new Label { Text = "Estado:", Left = 20, Top = 140, Width = 100 };
                var cmbEstado = new ComboBox { Left = 130, Top = 140, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
                cmbEstado.Items.AddRange(new[] { "Abierto", "Cerrado" });
                cmbEstado.SelectedItem = (gestionActual.Cerrado ?? false) ? "Cerrado" : "Abierto";

                var btnGuardar = new Button { Text = "Guardar Cambios", Left = 130, Top = 220, Width = 120 };
                btnGuardar.Click += (s, e) =>
                {
                    try
                    {
                        var anio = (int)numAnio.Value;

                        using var context = new AppDbContext();
                        var dbGestion = context.Gestiones.Find(gestionActual.Id);
                        if (dbGestion == null) { MostrarError("La gestión ya no existe."); return; }

                        // Validar duplicado (excluyendo la actual)
                        if (context.Gestiones.Any(g => g.Anio == anio && g.Id != gestionActual.Id))
                        {
                            MostrarInfo($"Ya existe otra gestión para el año {anio}.");
                            return;
                        }

                        dbGestion.Anio = anio;
                        dbGestion.FechaInicio = dtpFechaInicio.Value;
                        dbGestion.FechaFin = dtpFechaFin.Value;
                        dbGestion.Cerrado = cmbEstado.SelectedItem?.ToString() == "Cerrado";

                        context.SaveChanges();
                        MostrarExito("Gestión actualizada correctamente.");
                        CargarDatos();
                        dialog.Close();
                    }
                    catch (Exception ex)
                    {
                        MostrarError("Error al actualizar", ex);
                    }
                };

                dialog.Controls.AddRange(new Control[] { lblAnio, numAnio, lblFechaInicio, dtpFechaInicio, lblFechaFin, dtpFechaFin, lblEstado, cmbEstado, btnGuardar });
                dialog.ShowDialog();
            }
            catch (Exception ex)
            {
                MostrarError("Error al abrir edición", ex);
            }
        }

        protected override void OnEliminar()
        {
            if (dgvDatos!.SelectedRows.Count == 0)
            {
                MostrarInfo("Seleccione un año para eliminar");
                return;
            }

            if (!ConfirmarAccion("¿Desea eliminar este año fiscal?"))
                return;

            try
            {
                var gestion = dgvDatos.SelectedRows[0].DataBoundItem as Gestion;
                if (gestion != null)
                {
                    using var context = new AppDbContext();
                    bool tienePeriodos = context.Periodos.Any(p => p.GestionId == gestion.Id);
                    if (tienePeriodos)
                    {
                        MostrarError("No se puede eliminar este año fiscal porque tiene períodos asociados. Debe eliminar primero los períodos vinculados.");
                        return;
                    }
                    context.Gestiones.Remove(gestion);
                    context.SaveChanges();
                    MostrarExito("Año eliminado");
                    _bindingGestiones?.Remove(gestion);
                }
            }
            catch (Exception ex)
            {
                MostrarError("Error al eliminar", ex);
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
                MostrarError("Error al guardar", ex);
            }
        }
    }
}
