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
    /// Formulario para la visualización del Libro Diario y Libro Mayor.
    /// Presenta una grilla con los movimientos contables consolidados y permite filtrar por fecha o cuenta.
    /// </summary>
    public partial class frmLibroDiario : BaseCrudForm
    {
        public frmLibroDiario() : base("Gestión de Libro Diario", 1000, 700)
        {
            InitializeComponent(); // Required for designer-generated code, if any
            InitializeBaseCrudControls();
            CargarDatos(); // Load initial data
        }

        protected override void CargarDatos()
        {
            try
            {
                // Construir las entradas a partir de DetalleAsiento (evita depender de una vista o tabla llamada LibroDiario)
                using var context = new AppDbContext();
                var entradas = context.DetallesAsiento
                    .Include(d => d.Asiento)
                    .Include(d => d.Cuenta)
                    .Where(d => d.Asiento != null && d.Cuenta != null)
                    .AsNoTracking()
                    .Select(d => new LibroDiario
                    {
                        Id = d.Id,
                        Fecha = d.Asiento!.Fecha.GetValueOrDefault(),
                        AsientoId = d.AsientoId.GetValueOrDefault(),
                        Cuenta = d.Cuenta!.Nombre,
                        Descripcion = d.Asiento.Descripcion,
                        Debe = d.Debe.GetValueOrDefault(),
                        Haber = d.Haber.GetValueOrDefault()
                    })
                    .ToList();

                var grid = dgvDatos;
                if (grid == null)
                {
                    MostrarError("Control de datos no inicializado (dgvDatos es null).", null);
                    return;
                }

                grid.DataSource = entradas;

                // Formateo de columnas (comprobando existencia de columnas de forma segura)
                var colId = grid.Columns["Id"];
                if (colId != null) colId.Visible = false;

                var colAsiento = grid.Columns["AsientoId"];
                if (colAsiento != null) colAsiento.HeaderText = "ID Asiento";

                var colFecha = grid.Columns["Fecha"];
                if (colFecha != null) colFecha.DefaultCellStyle.Format = "dd/MM/yyyy";

                var colDebe = grid.Columns["Debe"];
                if (colDebe != null) colDebe.DefaultCellStyle.Format = "C2";

                var colHaber = grid.Columns["Haber"];
                if (colHaber != null) colHaber.DefaultCellStyle.Format = "C2";
            }
            catch (Exception ex)
            {
                MostrarError("Error al cargar las entradas del Libro Diario", ex);
            }
        }

        protected override void OnAgregar()
        {
            using (var frm = new frmLibroDiarioEntry())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using var context = new AppDbContext();
                        Cuenta? cuenta = null;
                        if (frm.LibroDiario.CuentaId.HasValue)
                        {
                            cuenta = context.Cuentas.Find(frm.LibroDiario.CuentaId.Value);
                        }

                        if (cuenta == null)
                        {
                            cuenta = context.Cuentas
                                .FirstOrDefault(c => c.Nombre == frm.LibroDiario.Cuenta || (c.Codigo + " - " + c.Nombre) == frm.LibroDiario.Cuenta);
                        }

                        if (cuenta == null)
                        {
                            MostrarError("Cuenta no encontrada. Por favor, use una cuenta existente.");
                            return;
                        }

                        // Detectar el período abierto más reciente para asignarlo automáticamente
                        var periodoActivo = context.Periodos
                            .Where(p => p.Cerrado != true)
                            .OrderByDescending(p => p.FechaInicio)
                            .FirstOrDefault();

                        // Crear AsientoContable con todos los campos necesarios
                        var nuevoAsiento = new AsientoContable
                        {
                            Fecha        = frm.LibroDiario.Fecha,
                            Descripcion  = frm.LibroDiario.Descripcion,
                            Monto        = frm.LibroDiario.Debe + frm.LibroDiario.Haber,
                            EstadoA      = "ACTIVO",
                            TipoAsiento  = "DIARIO",
                            PeriodoId    = periodoActivo?.Id,
                            UsuarioId    = SistemaContable_app.Services.SessionManager.IsAuthenticated
                                               ? SistemaContable_app.Services.SessionManager.CurrentUser.Id
                                               : (int?)null
                        };

                        context.Asientos.Add(nuevoAsiento);
                        context.SaveChanges(); // Obtener Id generado

                        // Crear DetalleAsiento asociado
                        var detalle = new DetalleAsiento
                        {
                            AsientoId = nuevoAsiento.Id,
                            CuentaId = cuenta.Id,
                            Debe = frm.LibroDiario.Debe,
                            Haber = frm.LibroDiario.Haber
                        };

                        context.DetallesAsiento.Add(detalle);
                        context.SaveChanges();

                        MostrarExito("Entrada de Libro Diario agregada exitosamente.");
                        CargarDatos();
                    }
                    catch (Exception ex)
                    {
                        MostrarError("Error al guardar la nueva entrada del Libro Diario.", ex);
                    }
                }
            }
        }

        protected override void OnEditar()
        {
            if (dgvDatos == null || dgvDatos.SelectedRows.Count == 0)
            {
                MostrarInfo("Seleccione una entrada para editar.");
                return;
            }

            // Get the selected LibroDiario object
                var selectedEntry = dgvDatos.SelectedRows[0].DataBoundItem as LibroDiario;
            if (selectedEntry == null)
            {
                MostrarError("No se pudo obtener la entrada seleccionada.");
                return;
            }

            // Create a copy to edit, so changes are not directly applied to the grid until saved
            var entryToEdit = new LibroDiario
            {
                Id = selectedEntry.Id,
                Fecha = selectedEntry.Fecha,
                AsientoId = selectedEntry.AsientoId,
                Cuenta = selectedEntry.Cuenta,
                Descripcion = selectedEntry.Descripcion,
                Debe = selectedEntry.Debe,
                Haber = selectedEntry.Haber
            };

            using (var frm = new frmLibroDiarioEntry(entryToEdit))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Actualizar Asiento y su/s Detalle/s
                        using var context = new AppDbContext();
                        var asientoId = frm.LibroDiario.AsientoId;
                        var existingAsiento = context.Asientos.Find(asientoId);
                        if (existingAsiento != null)
                        {
                            existingAsiento.Fecha = frm.LibroDiario.Fecha;
                            existingAsiento.Descripcion = frm.LibroDiario.Descripcion;
                            existingAsiento.Monto = frm.LibroDiario.Debe + frm.LibroDiario.Haber;

                            // Eliminar detalles existentes del asiento y crear el nuevo detalle enviado desde el formulario
                            var detalles = context.DetallesAsiento.Where(d => d.AsientoId == existingAsiento.Id).ToList();
                            foreach (var d in detalles)
                            {
                                context.DetallesAsiento.Remove(d);
                            }

                            // Buscar cuenta
                            Cuenta? cuenta = null;
                            if (frm.LibroDiario.CuentaId.HasValue)
                            {
                                cuenta = context.Cuentas.Find(frm.LibroDiario.CuentaId.Value);
                            }

                            if (cuenta == null)
                            {
                                cuenta = context.Cuentas
                                    .FirstOrDefault(c => c.Nombre == frm.LibroDiario.Cuenta || (c.Codigo + " - " + c.Nombre) == frm.LibroDiario.Cuenta);
                            }

                            if (cuenta == null)
                            {
                                MostrarError("Cuenta no encontrada. Edición cancelada.");
                                return;
                            }

                            var nuevoDetalle = new DetalleAsiento
                            {
                                AsientoId = existingAsiento.Id,
                                CuentaId = cuenta.Id,
                                Debe = frm.LibroDiario.Debe,
                                Haber = frm.LibroDiario.Haber
                            };

                            context.DetallesAsiento.Add(nuevoDetalle);

                            context.Entry(existingAsiento).State = EntityState.Modified;
                            context.SaveChanges();
                            MostrarExito("Entrada de Libro Diario actualizada exitosamente.");
                            CargarDatos();
                        }
                        else
                        {
                            MostrarError("No se encontró el asiento original para actualizar.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MostrarError("Error al actualizar la entrada del Libro Diario.", ex);
                    }
                }
            }
        }

        protected override void OnEliminar()
        {
            if (dgvDatos == null || dgvDatos.SelectedRows.Count == 0)
            {
                MostrarInfo("Seleccione una entrada para eliminar.");
                return;
            }

            if (!ConfirmarAccion("¿Está seguro que desea eliminar la entrada seleccionada del Libro Diario?"))
                return;

            try
            {
                var entryToDelete = dgvDatos.SelectedRows[0].DataBoundItem as LibroDiario;
                if (entryToDelete != null)
                {
                    using var context = new AppDbContext();
                    // Intentar eliminar por AsientoId (el asiento y sus detalles)
                    if (entryToDelete.AsientoId > 0)
                    {
                        var asiento = context.Asientos.Find(entryToDelete.AsientoId);
                        if (asiento != null)
                        {
                            context.Asientos.Remove(asiento);
                            context.SaveChanges();
                            MostrarExito("Entrada de Libro Diario eliminada exitosamente.");
                            CargarDatos();
                            return;
                        }
                    }

                    // Si no se encontró asiento, intentar eliminar por Detalle id (Id en la vista corresponde al id_detalle)
                    var detalle = context.DetallesAsiento.Find(entryToDelete.Id);
                    if (detalle != null)
                    {
                        context.DetallesAsiento.Remove(detalle);
                        context.SaveChanges();
                        MostrarExito("Entrada de Libro Diario eliminada exitosamente.");
                        CargarDatos();
                    }
                    else
                    {
                        MostrarError("No se encontró la entrada original para eliminar.");
                    }
                }
            }
            catch (Exception ex)
            {
                MostrarError("Error al eliminar la entrada del Libro Diario.", ex);
            }
        }

        protected override void OnGuardar()
        {
            // Las entradas se persisten inmediatamente con cada operación.
            // Este botón recarga la vista para asegurar que todo esté actualizado.
            CargarDatos();
            MostrarInfo("Las entradas del Libro Diario se guardan automáticamente con cada operación.\nVista actualizada.");
        }
    }
}
