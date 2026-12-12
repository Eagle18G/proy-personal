using System;
using SistemaContable_app.Data;
using System.Linq;
using System.Windows.Forms;
using System.Data;
using System.Data.Common;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SistemaContable_app.Models;
using SistemaContable_app.Services;

namespace SistemaContable_app.Forms
{
    /// <summary>
    /// Formulario para gestionar los Asientos Contables (cabecera).
    /// Permite crear el encabezado del asiento (Fecha, Moneda, Descripción, Tipo de Cambio)
    /// y proporciona un botón para abrir el detalle de líneas de cada asiento.
    /// </summary>
    public partial class frmAsientoContable : BaseCrudForm
    {
                        private Button? btnDetalles;
                        // Clase helper para filas del grid de detalles (fuertemente tipada)
                        private class DetailRow
                        {
                            public int CuentaId { get; set; }
                            public string CuentaDisplay { get; set; } = string.Empty;
                            public decimal Debe { get; set; }
                            public decimal Haber { get; set; }
                        }
        public frmAsientoContable() : base("Gestión de Asientos Contables", 900, 600)
        {
            InitializeBaseCrudControls();
            ThemeHelper.ApplyModernFormStyle(this);
            if (dgvDatos != null)
            {
                dgvDatos.AutoGenerateColumns = false; // Deshabilitar autogeneración de columnas
                ConfigurarDataGridView(); // Configurar columnas manualmente
                dgvDatos.CellFormatting += dgvDatos_CellFormatting;
            }

            if (panelBotones != null && btnAgregar != null)
            {
                btnDetalles = new Button { Text = "Ver Detalles", Width = 100 };
                btnDetalles.Click += OnVerDetalles;
                panelBotones.Controls.Add(btnDetalles);
            }
        }

        private void OnVerDetalles(object? sender, EventArgs e)
        {
            if (dgvDatos != null && dgvDatos.SelectedRows.Count == 0)
            {
                MostrarInfo("Seleccione un asiento para ver sus detalles.");
                return;
            }

            if (dgvDatos != null)
            {
                var asientoSeleccionado = dgvDatos.SelectedRows[0].DataBoundItem as AsientoContable;
                if (asientoSeleccionado != null)
                {
                    var frmDetalles = new frmDetalleAsiento(asientoSeleccionado.Id);
                    frmDetalles.ShowDialog();
                    CargarDatos(); // Recargar por si hubo cambios
                }
            }
        }


        private void ConfigurarDataGridView()
        {
            if (dgvDatos == null) return;

            dgvDatos.Columns.Clear();

            dgvDatos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "Id", ReadOnly = true });
            dgvDatos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Fecha", HeaderText = "Fecha" });
            dgvDatos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Descripcion", HeaderText = "Descripción" });
            dgvDatos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "EstadoA", HeaderText = "EstadoA" });
            dgvDatos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TipoAsiento", HeaderText = "TipoAsiento" });
            dgvDatos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Monto", HeaderText = "Monto" });

            // Columna para Periodo (se formateará en CellFormatting)
            dgvDatos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PeriodoId", HeaderText = "Periodo" });

            // Columna para Usuario (se formateará en CellFormatting) // Esta es la línea 81
            dgvDatos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UsuarioId", HeaderText = "Usuario" });
        }


        protected async override void CargarDatos()
        {
            if (dgvDatos == null) return;
            try
            {
                using var ctx = new AppDbContext();
                var asientos = await ctx.Asientos
                    .Include(a => a.Usuario)
                    .Include(a => a.Periodo)
                        .ThenInclude(p => p!.Gestion)
                    .AsNoTracking()
                    .ToListAsync();
               dgvDatos.DataSource = asientos;
            }
            catch (Exception ex)
            {
                MostrarError("Error al cargar asientos", ex);
            }
        }

        protected async override void OnAgregar()
        {
            try
            {
                // Dialog para crear Asiento + Detalles en memoria y ejecutar sp_Asiento_Alta
                var dialog = new Form
                {
                    Text = "Nuevo Asiento Contable",
                    Width = 850,
                    Height = 700,
                    StartPosition = FormStartPosition.CenterParent,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    MaximizeBox = false,
                    MinimizeBox = false
                };

                var mainPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };
                dialog.Controls.Add(mainPanel);

                // Sección superior: Encabezado
                var headerPanel = new Panel { Dock = DockStyle.Top, Height = 130 };
                mainPanel.Controls.Add(headerPanel);

                var lblFecha = new Label { Text = "Fecha:", Left = 0, Top = 5, Width = 80 };
                var dtpFecha = new DateTimePicker { Left = 85, Top = 2, Width = 150, Format = DateTimePickerFormat.Short };

                var lblPeriodo = new Label { Text = "Periodo:", Left = 260, Top = 5, Width = 80 };
                var cmbPeriodo = new ComboBox { Left = 345, Top = 2, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
                using var ctxPeriodos = new AppDbContext();
                var periodos = await ctxPeriodos.Periodos.Include(p => p.Gestion).AsNoTracking().ToListAsync();
                cmbPeriodo.DataSource = periodos.Select(p => new { p.Id, p.Nombre }).ToList();
                cmbPeriodo.DisplayMember = "Nombre"; cmbPeriodo.ValueMember = "Id";

                // Usuario ahora se obtiene automáticamente desde SessionManager, ya no se selecciona.
                var lblDescripcion = new Label { Text = "Descripción:", Left = 0, Top = 45, Width = 100 };
                var txtDescripcion = new TextBox { Left = 105, Top = 42, Width = 700 };

                var lblTipoAsiento = new Label { Text = "Tipo Asiento:", Left = 0, Top = 85, Width = 100 };
                var cmbTipoAsiento = new ComboBox { Left = 105, Top = 82, Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
                cmbTipoAsiento.Items.AddRange(new[] { "APERTURA", "CIERRE", "INGRESO", "EGRESO", "DIARIO" });
                cmbTipoAsiento.SelectedIndex = 4;

                var lblEstado = new Label { Text = "Estado:", Left = 280, Top = 85, Width = 80 };
                var cmbEstado = new ComboBox { Left = 365, Top = 82, Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
                cmbEstado.Items.AddRange(new[] { "ACTIVO", "INACTIVO" }); cmbEstado.SelectedIndex = 0;

                headerPanel.Controls.AddRange(new Control[] { lblFecha, dtpFecha, lblPeriodo, cmbPeriodo, lblDescripcion, txtDescripcion, lblTipoAsiento, cmbTipoAsiento, lblEstado, cmbEstado });

                // Sección Central: Grid
                var gridPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 10) };
                var dgvDetallesTmp = new DataGridView { Dock = DockStyle.Fill, AutoGenerateColumns = false };
                ThemeHelper.ApplyModernStyle(dgvDetallesTmp);
                dgvDetallesTmp.Columns.Add(new DataGridViewTextBoxColumn { Name = "CuentaId", DataPropertyName = "CuentaId", Visible = false });
                dgvDetallesTmp.Columns.Add(new DataGridViewTextBoxColumn { Name = "Cuenta", HeaderText = "Cuenta", DataPropertyName = "CuentaDisplay", ReadOnly = true, Width = 350 });
                dgvDetallesTmp.Columns.Add(new DataGridViewTextBoxColumn { Name = "Debe", HeaderText = "Debe", DataPropertyName = "Debe", Width = 100, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N2" } });
                dgvDetallesTmp.Columns.Add(new DataGridViewTextBoxColumn { Name = "Haber", HeaderText = "Haber", DataPropertyName = "Haber", Width = 100, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N2" } });
                gridPanel.Controls.Add(dgvDetallesTmp);

                // Sección Inferior: Botones
                var footerPanel = new Panel { Dock = DockStyle.Bottom, Height = 60 };
                var btnAddDetalle = new Button { Text = "+ Agregar Detalle", Left = 0, Top = 10, Width = 150 };
                var btnRemoveDetalle = new Button { Text = "🗑 Eliminar Seleccionado", Left = 160, Top = 10, Width = 180 };
                var btnGuardar = new Button { Text = "💾 Guardar Asiento", Left = 635, Top = 5, Width = 170, Height = 45 };
                footerPanel.Controls.AddRange(new Control[] { btnAddDetalle, btnRemoveDetalle, btnGuardar });

                // Ensamblado en mainPanel con orden de docking correcto (los anclados arriba/abajo primero, y el Fill al final)
                mainPanel.Controls.Add(headerPanel);
                mainPanel.Controls.Add(footerPanel);
                mainPanel.Controls.Add(gridPanel);

                // Aplicar estilo general
                ThemeHelper.ApplyModernFormStyle(dialog);
                ThemeHelper.StyleButton(btnGuardar, true);

                // Logic
                using var ctxCuentas = new AppDbContext();
                var cuentas = await ctxCuentas.Cuentas.AsNoTracking().ToListAsync();
                System.ComponentModel.BindingList<DetailRow> bindingList = new System.ComponentModel.BindingList<DetailRow>();
                dgvDetallesTmp.DataSource = bindingList;

                btnAddDetalle.Click += (s, e) =>
                {
                    using var f = new Form { Text = "Nuevo Detalle", Width = 450, Height = 280, StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog };
                    var p = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };
                    f.Controls.Add(p);

                    var lblC = new Label { Text = "Cuenta:", Dock = DockStyle.Top, Height = 25 };
                    var cmbC = new ComboBox { Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList };
                    cmbC.DataSource = cuentas.Select(c => new { c.Id, Display = c.Codigo + " - " + c.Nombre }).ToList();
                    cmbC.DisplayMember = "Display"; cmbC.ValueMember = "Id";

                    var lblD = new Label { Text = "Debe:", Dock = DockStyle.Top, Height = 25, Margin = new Padding(0, 10, 0, 0) };
                    var numD = new NumericUpDown { Dock = DockStyle.Top, DecimalPlaces = 2, Maximum = 100000000 };

                    var lblH = new Label { Text = "Haber:", Dock = DockStyle.Top, Height = 25, Margin = new Padding(0, 10, 0, 0) };
                    var numH = new NumericUpDown { Dock = DockStyle.Top, DecimalPlaces = 2, Maximum = 100000000 };

                    var btnOk = new Button { Text = "Agregar al Asiento", Dock = DockStyle.Bottom, Height = 40 };
                    btnOk.Click += (_, __) =>
                    {
                        if (numD.Value > 0 && numH.Value > 0)
                        {
                            MessageBox.Show("Un detalle de asiento no puede tener montos en el Debe y en el Haber al mismo tiempo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        if (numD.Value <= 0 && numH.Value <= 0)
                        {
                            MessageBox.Show("Debe especificar un monto mayor a cero en el Debe o en el Haber.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        f.DialogResult = DialogResult.OK;
                    };

                    p.Controls.Add(btnOk); p.Controls.Add(numH); p.Controls.Add(lblH); p.Controls.Add(numD); p.Controls.Add(lblD); p.Controls.Add(cmbC); p.Controls.Add(lblC);
                    
                    ThemeHelper.ApplyModernFormStyle(f);
                    ThemeHelper.StyleButton(btnOk, true);

                    if (f.ShowDialog(dialog) == DialogResult.OK)
                    {
                        var idc = Convert.ToInt32(cmbC.SelectedValue);
                        bindingList.Add(new DetailRow { CuentaId = idc, CuentaDisplay = cmbC.Text, Debe = numD.Value, Haber = numH.Value });
                    }
                };

                btnRemoveDetalle.Click += (s, e) =>
                {
                    if (dgvDetallesTmp.CurrentRow != null)
                        bindingList.RemoveAt(dgvDetallesTmp.CurrentRow.Index);
                };

                btnGuardar.Click += (s, e) =>
                {
                    try
                    {
                        // Validar que haya al menos un detalle y que el asiento esté cuadriculado
                        if (bindingList.Count == 0)
                        {
                            MostrarInfo("Agregue al menos un detalle antes de guardar el asiento.");
                            return;
                        }
                        decimal totalDebe = bindingList.Sum(x => x.Debe);
                        decimal totalHaber = bindingList.Sum(x => x.Haber);
                        // Validar que cada detalle tenga una cuenta válida
                        var cuentasIds = cuentas.Select(c => c.Id).ToHashSet();
                        for (int i = 0; i < bindingList.Count; i++)
                        {
                            var row = bindingList[i];
                            if (row.CuentaId <= 0 || !cuentasIds.Contains(row.CuentaId))
                            {
                                MostrarInfo($"Detalle #{i + 1} tiene una cuenta inválida. Seleccione una cuenta existente.");
                                return;
                            }
                        }
                        if (totalDebe != totalHaber)
                        {
                            MostrarInfo($"El asiento no está cuadriculado. Total Debe = {totalDebe}, Total Haber = {totalHaber}. Corrija los detalles antes de guardar.");
                            return;
                        }

                        // Validaciones básicas
                        if (cmbTipoAsiento.SelectedItem == null)
                        {
                            MostrarInfo("Seleccione el tipo de asiento.");
                            return;
                        }
                        if (!(cmbPeriodo.SelectedValue is int periodoId) || periodoId <= 0)
                        {
                            MostrarInfo("Seleccione un periodo válido.");
                            return;
                        }
                        if (!SistemaContable_app.Services.SessionManager.IsAuthenticated)
                        {
                            MostrarInfo("No hay una sesión de usuario activa. Vuelva a iniciar sesión.");
                            return;
                        }

                        // Insertar usando Entity Framework Core en lugar de Stored Procedure perdido
                        var nuevoAsiento = new AsientoContable
                        {
                            Fecha = dtpFecha.Value.Date,
                            Descripcion = txtDescripcion.Text,
                            EstadoA = cmbEstado.SelectedItem?.ToString(),
                            TipoAsiento = cmbTipoAsiento.SelectedItem?.ToString(),
                            Monto = totalDebe,
                            PeriodoId = periodoId,
                            UsuarioId = SistemaContable_app.Services.SessionManager.CurrentUser.Id,
                            Detalles = new System.Collections.Generic.List<DetalleAsiento>()
                        };

                        foreach (var row in bindingList)
                        {
                            nuevoAsiento.Detalles.Add(new DetalleAsiento
                            {
                                CuentaId = row.CuentaId,
                                Debe = row.Debe,
                                Haber = row.Haber
                            });
                        }

                        using var ctxAdd = new AppDbContext();
                        ctxAdd.Asientos.Add(nuevoAsiento);
                        ctxAdd.SaveChanges();
                        var nuevoId = nuevoAsiento.Id;
                        if (nuevoId > 0)
                        {
                            MostrarExito("Asiento creado con éxito.");
                            dialog.Close();
                            var frmDetalles = new frmDetalleAsiento(nuevoId);
                            frmDetalles.ShowDialog();
                            CargarDatos();
                        }
                    }
                    catch (Exception ex)
                    {
                        MostrarError("Error al crear asiento", ex);
                    }
                };

                // Mostrar el diálogo
                Cursor = Cursors.Default;
                dialog.ShowDialog(this);
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                MostrarError("Error al abrir el formulario de nuevo asiento", ex);
            }
        }

        protected override void OnEditar()
        {
            if (dgvDatos!.SelectedRows.Count == 0)
            {
                MostrarInfo("Seleccione un asiento para editar.");
                return;
            }

            var asientoSeleccionado = dgvDatos.SelectedRows[0].DataBoundItem as AsientoContable;
            if (asientoSeleccionado != null)
            {
                // Abrimos la ventana de detalles que ya contiene el editor completo del asiento
                var frmDetalles = new frmDetalleAsiento(asientoSeleccionado.Id);
                frmDetalles.ShowDialog(this);
                CargarDatos(); // Recargar por si hubo cambios en encabezado o detalles
            }
        }

        protected override void OnEliminar()
        {
            if (dgvDatos!.SelectedRows.Count == 0)
            {
                MostrarInfo("Seleccione un asiento para eliminar.");
                return;
            }

            if (!ConfirmarAccion("¿Desea eliminar este asiento contable?"))
                return;

            try
            {
                var asientoSeleccionado = dgvDatos.SelectedRows[0].DataBoundItem as AsientoContable;
                if (asientoSeleccionado != null)
                {
                    // Buscar la entidad en el contexto actual para que sea rastreada
                    using var ctxDel = new AppDbContext();
                    var asientoParaEliminar = ctxDel.Asientos.Find(asientoSeleccionado.Id);
                    if (asientoParaEliminar == null)
                    {
                        MostrarInfo("El asiento ya no existe en la base de datos.");
                        return;
                    }
                    ctxDel.Asientos.Remove(asientoParaEliminar);
                    ctxDel.SaveChanges();
                    MostrarExito("Asiento eliminado.");
                    CargarDatos();
                }
            }
            catch (Exception ex)
            {
                MostrarError("Error al eliminar", ex);
            }
        }

        protected override void OnGuardar()
        {
            // Los asientos se guardan automáticamente al crearlos.
            // Para editar un asiento existente: seléccionelo y haga clic en "Editar".
            CargarDatos();
            MostrarInfo("Los asientos se guardan automáticamente al crearlos.\nPara modificar un asiento existente, seléccionelo y haga clic en 'Editar'.");
        }

        private void dgvDatos_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvDatos != null && e.RowIndex >= 0)
            {
                var grid = (DataGridView)sender!;
                var row = grid.Rows[e.RowIndex];
                var asiento = row.DataBoundItem as AsientoContable;

                if (asiento != null)
                {
                    if (grid.Columns[e.ColumnIndex].DataPropertyName == "PeriodoId" && asiento.Periodo != null)
                    {
                        e.Value = asiento.Periodo.Nombre;
                    }
                    else if (grid.Columns[e.ColumnIndex].DataPropertyName == "UsuarioId" && asiento.Usuario != null)
                    {
                        e.Value = asiento.Usuario.Nombre;
                    }
                }
            }
        }

        private int EjecutarSpAsientoAlta(int idPeriodo, int idUsuario, DateTime fecha, string descripcion, string tipoAsiento, decimal monto, System.Data.DataTable detalles)
        {
            if (detalles == null) throw new ArgumentNullException(nameof(detalles));

            // Obtener cadena de conexión desde el DbContext
            using var db = new AppDbContext();
            var connString = db.Database.GetDbConnection().ConnectionString;

            using var conn = new SqlConnection(connString);
            using var cmd = new SqlCommand("sp_Asiento_Alta", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@id_periodo", idPeriodo);
            cmd.Parameters.AddWithValue("@id_usuario", idUsuario);
            cmd.Parameters.AddWithValue("@fecha", fecha);
            cmd.Parameters.AddWithValue("@descripcion", (object)descripcion ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@TipoAsiento", (object)tipoAsiento ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Monto", monto);

            var tvp = new SqlParameter("@Detalles", SqlDbType.Structured)
            {
                TypeName = "dbo.DetalleAsientoTVP",
                Value = detalles
            };
            cmd.Parameters.Add(tvp);

            var outParam = new SqlParameter("@NuevoID", SqlDbType.Int) { Direction = ParameterDirection.Output };
            cmd.Parameters.Add(outParam);

            conn.Open();
            cmd.ExecuteNonQuery();
            var val = outParam.Value;
            if (val != null && int.TryParse(val.ToString(), out var id)) return id;
            return 0;
        }

        private int InsertAsientoRaw(DbContext dbContext, AsientoContable asiento)
        {
            if (dbContext == null) throw new ArgumentNullException(nameof(dbContext));

            var conn = dbContext.Database.GetDbConnection();
            bool shouldClose = false;
            try
            {
                if (conn.State != ConnectionState.Open)
                {
                    conn.Open();
                    shouldClose = true;
                }

                using var cmd = conn.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = @"INSERT INTO AsientoContable (fecha, descripcion, estado_a, TipoAsiento, Monto, id_periodo, id_usuario)
VALUES (@fecha, @descripcion, @estado_a, @tipoAsiento, @monto, @id_periodo, @id_usuario);
SELECT CAST(SCOPE_IDENTITY() AS int);";

                var pFecha = cmd.CreateParameter(); pFecha.ParameterName = "@fecha"; pFecha.Value = (object?)asiento.Fecha ?? DBNull.Value; cmd.Parameters.Add(pFecha);
                var pDesc = cmd.CreateParameter(); pDesc.ParameterName = "@descripcion"; pDesc.Value = (object?)asiento.Descripcion ?? DBNull.Value; cmd.Parameters.Add(pDesc);
                var pEstado = cmd.CreateParameter(); pEstado.ParameterName = "@estado_a"; pEstado.Value = (object?)asiento.EstadoA ?? DBNull.Value; cmd.Parameters.Add(pEstado);
                var pTipo = cmd.CreateParameter(); pTipo.ParameterName = "@tipoAsiento"; pTipo.Value = (object?)asiento.TipoAsiento ?? DBNull.Value; cmd.Parameters.Add(pTipo);
                var pMonto = cmd.CreateParameter(); pMonto.ParameterName = "@monto"; pMonto.Value = (object?)asiento.Monto ?? DBNull.Value; cmd.Parameters.Add(pMonto);
                var pPeriodo = cmd.CreateParameter(); pPeriodo.ParameterName = "@id_periodo"; pPeriodo.Value = (object?)asiento.PeriodoId ?? DBNull.Value; cmd.Parameters.Add(pPeriodo);
                var pUsuario = cmd.CreateParameter(); pUsuario.ParameterName = "@id_usuario"; pUsuario.Value = (object?)asiento.UsuarioId ?? DBNull.Value; cmd.Parameters.Add(pUsuario);

                var result = cmd.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out var newId))
                {
                    return newId;
                }
                return 0;
            }
            finally
            {
                if (shouldClose && conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }
    }
}
