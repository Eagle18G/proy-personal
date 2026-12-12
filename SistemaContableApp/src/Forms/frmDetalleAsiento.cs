using System;
using SistemaContable_app.Data;
using System.Linq;
using System.Windows.Forms;
using System.Data;
using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using SistemaContable_app.Models;
using SistemaContable_app.Services;

namespace SistemaContable_app.Forms
{
    /// <summary>
    /// Formulario para gestionar las líneas de un Asiento Contable (Detalles).
    /// Muestra un grid interactivo para agregar cargos (Debe) y abonos (Haber),
    /// y valida que el asiento esté balanceado mediante reglas de negocio.
    /// </summary>
    public partial class frmDetalleAsiento : Form
    {
        private readonly int _asientoId;
                private DataGridView? dgvDetalles;
        private Button? btnAgregar;
        private Button? btnEditar;
        private Button? btnEliminar;
        private Button? btnGuardar;
        private Button? btnEditarAsiento;

        public frmDetalleAsiento(int asientoId)
        {
            _asientoId = asientoId;
            dgvDetalles = new DataGridView(); // Initialize dgvDetalles here
            InitializeComponent();
            ThemeHelper.ApplyModernFormStyle(this);
            CargarDetalles();
        }

        private void InitializeComponent()
        {
            this.Text = "Detalles del Asiento";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new System.Drawing.Size(800, 500);

            dgvDetalles = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false
            };
            ThemeHelper.ApplyModernStyle(dgvDetalles);
            dgvDetalles.CellPainting += ThemeHelper.HandleStatusPainting;
            ConfigurarDataGridView();

            var panelBotones = new Panel { Dock = DockStyle.Top, Height = 40 };
            
            btnAgregar = new Button { Text = "Agregar", Left = 10 };
            btnEditar = new Button { Text = "Editar", Left = 100 };
            btnEliminar = new Button { Text = "Eliminar", Left = 190 };
            btnGuardar = new Button { Text = "Guardar Cambios", Left = 280 };
            btnEditarAsiento = new Button { Text = "Editar Asiento", Left = 400 };

            btnAgregar.Click += OnAgregar;
            btnEditar.Click += OnEditar;
            btnEliminar.Click += OnEliminar;
            btnGuardar.Click += OnGuardar;
            btnEditarAsiento.Click += OnEditarAsiento;

            panelBotones.Controls.AddRange(new Control[] { btnAgregar, btnEditar, btnEliminar, btnGuardar, btnEditarAsiento });

            var panelPrincipal = new Panel { Dock = DockStyle.Fill };
            panelPrincipal.Controls.Add(dgvDetalles);

            this.Controls.Add(panelPrincipal);
            this.Controls.Add(panelBotones);
        }

        private void ConfigurarDataGridView()
        {
            if (dgvDetalles == null) return;
            dgvDetalles.Columns.Clear();
            dgvDetalles.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "ID", ReadOnly = true });
            dgvDetalles.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CuentaId", HeaderText = "Cuenta" });
            dgvDetalles.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Debe", HeaderText = "Debe" });
            dgvDetalles.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Haber", HeaderText = "Haber" });

            // Mostrar nombre de la cuenta en la columna Cuenta mediante CellFormatting
            dgvDetalles.CellFormatting -= DgvDetalles_CellFormatting;
            dgvDetalles.CellFormatting += DgvDetalles_CellFormatting;
        }

        private void DgvDetalles_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvDetalles == null) return;
            try
            {
                var col = dgvDetalles.Columns[e.ColumnIndex];
                if (col != null && col.DataPropertyName == "CuentaId")
                {
                    var detalle = dgvDetalles.Rows[e.RowIndex].DataBoundItem as DetalleAsiento;
                    if (detalle != null)
                    {
                        e.Value = detalle.Cuenta != null ? (detalle.Cuenta.Codigo + " - " + detalle.Cuenta.Nombre).Trim() : detalle.CuentaId?.ToString() ?? string.Empty;
                        e.FormattingApplied = true;
                    }
                }
            }
            catch
            {
                // ignore formatting errors to avoid crashes en UI
            }
        }

        private void CargarDetalles()
        {
            if (dgvDetalles == null) return;
            try
            {
                using var context = new AppDbContext();
                var detalles = context.DetallesAsiento
                    .Where(d => d.AsientoId == _asientoId)
                    .Include(d => d.Cuenta)
                    .AsNoTracking()
                    .ToList();
                dgvDetalles.DataSource = detalles;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar detalles: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void OnAgregar(object? sender, EventArgs e)
        {
            using var context = new AppDbContext();

                    var dialog = new Form
            {
                Text = "Agregar Detalle",
                Width = 400,
                Height = 250,
                StartPosition = FormStartPosition.CenterParent
            };

            var lblCuenta = new Label { Text = "Cuenta:", Left = 20, Top = 20 };
            var cmbCuenta = new ComboBox { Left = 120, Top = 20, Width = 230, DropDownStyle = ComboBoxStyle.DropDownList };
            
            var cuentas = await context.Cuentas.AsNoTracking().ToListAsync() ?? new System.Collections.Generic.List<Cuenta>();
            cmbCuenta.DataSource = cuentas;
            cmbCuenta.DisplayMember = "Nombre";
            cmbCuenta.ValueMember = "Id";

            var lblDebe = new Label { Text = "Debe:", Left = 20, Top = 60 };
            var numDebe = new NumericUpDown { Left = 120, Top = 60, Width = 230, DecimalPlaces = 2, Maximum = 10000000 };

            var lblHaber = new Label { Text = "Haber:", Left = 20, Top = 100 };
            var numHaber = new NumericUpDown { Left = 120, Top = 100, Width = 230, DecimalPlaces = 2, Maximum = 10000000 };

            var btnGuardarDetalle = new Button { Text = "Guardar", Left = 150, Top = 160 };
            btnGuardarDetalle.Click += (s, ev) =>
            {
                if (cmbCuenta.SelectedValue == null)
                {
                    MessageBox.Show("Seleccione una cuenta.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                var nuevoDetalle = new DetalleAsiento
                {
                    AsientoId = _asientoId,
                    CuentaId = (int)cmbCuenta.SelectedValue,
                    Debe = numDebe.Value,
                    Haber = numHaber.Value
                };

                using var contextAdd = new AppDbContext();
                contextAdd.DetallesAsiento.Add(nuevoDetalle);
                try
                {
                    contextAdd.SaveChanges();
                }
                catch (Exception exSave)
                {
                    var baseMsg = exSave.GetBaseException().Message ?? exSave.Message;
                    if (baseMsg.IndexOf("database triggers", StringComparison.OrdinalIgnoreCase) >= 0 || baseMsg.IndexOf("OUTPUT", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        try
                        {
                            var newId = InsertDetalleRaw(contextAdd, nuevoDetalle);
                            if (newId > 0) nuevoDetalle.Id = newId;
                            else throw new InvalidOperationException("No se pudo recuperar el id del detalle insertado.");
                        }
                        catch (Exception exRaw)
                        {
                            MessageBox.Show($"Error al guardar detalle (inserción alternativa): {exRaw.GetBaseException().Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                    else
                    {
                        MessageBox.Show($"Error al guardar detalle: {exSave.GetBaseException().Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                CargarDetalles();
                dialog.Close();
            };

            dialog.Controls.AddRange(new Control[] { lblCuenta, cmbCuenta, lblDebe, numDebe, lblHaber, numHaber, btnGuardarDetalle });
            dialog.ShowDialog();
        }

        private async void OnEditar(object? sender, EventArgs e)
        {
            using var contextEdit = new AppDbContext();

            if (dgvDetalles == null || dgvDetalles.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un detalle para editar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var detalleSeleccionado = dgvDetalles.SelectedRows[0].DataBoundItem as DetalleAsiento;
            if (detalleSeleccionado == null)
            {
                MessageBox.Show("No se pudo obtener el detalle seleccionado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            var detalleParaEditar = contextEdit.DetallesAsiento.Find(detalleSeleccionado.Id);

            if (detalleParaEditar == null)
            {
                MessageBox.Show("El detalle ya no existe.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                CargarDetalles();
                return;
            }

            var dialog = new Form
            {
                Text = "Editar Detalle",
                Width = 400,
                Height = 250,
                StartPosition = FormStartPosition.CenterParent
            };

            var lblCuenta = new Label { Text = "Cuenta:", Left = 20, Top = 20 };
            var cmbCuenta = new ComboBox { Left = 120, Top = 20, Width = 230, DropDownStyle = ComboBoxStyle.DropDownList };
            
            var cuentas = await contextEdit.Cuentas.AsNoTracking().ToListAsync() ?? new System.Collections.Generic.List<Cuenta>();
            cmbCuenta.DataSource = cuentas;
            cmbCuenta.DisplayMember = "Nombre";
            cmbCuenta.ValueMember = "Id";
            if (detalleParaEditar.CuentaId.HasValue)
            {
                cmbCuenta.SelectedValue = detalleParaEditar.CuentaId.Value;
            }
            else
            {
                cmbCuenta.SelectedIndex = -1;
            }

            var lblDebe = new Label { Text = "Debe:", Left = 20, Top = 60 };
            var numDebe = new NumericUpDown { Left = 120, Top = 60, Width = 230, DecimalPlaces = 2, Maximum = 10000000, Value = detalleParaEditar.Debe.GetValueOrDefault() };

            var lblHaber = new Label { Text = "Haber:", Left = 20, Top = 100 };
            var numHaber = new NumericUpDown { Left = 120, Top = 100, Width = 230, DecimalPlaces = 2, Maximum = 10000000, Value = detalleParaEditar.Haber.GetValueOrDefault() };

            var btnGuardarDetalle = new Button { Text = "Guardar", Left = 150, Top = 160 };
            btnGuardarDetalle.Click += (s, ev) =>
            {
                if (cmbCuenta.SelectedValue == null)
                {
                    MessageBox.Show("Seleccione una cuenta.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                detalleParaEditar.CuentaId = (int)cmbCuenta.SelectedValue;
                detalleParaEditar.Debe = (decimal?)numDebe.Value;
                detalleParaEditar.Haber = (decimal?)numHaber.Value;
                try
                {
                    contextEdit.SaveChanges();
                }
                catch (Exception exSave)
                {
                    var baseMsg = exSave.GetBaseException().Message ?? exSave.Message;
                    if (baseMsg.IndexOf("database triggers", StringComparison.OrdinalIgnoreCase) >= 0 || baseMsg.IndexOf("OUTPUT", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        try
                        {
                            var rows = UpdateDetalleRaw(contextEdit, detalleParaEditar);
                            if (rows <= 0) throw new InvalidOperationException("No se actualizó el detalle (inserción alternativa).");
                        }
                        catch (Exception exRaw)
                        {
                            MessageBox.Show($"Error al actualizar detalle (vía alternativa): {exRaw.GetBaseException().Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                    else
                    {
                        MessageBox.Show($"Error al guardar detalle: {exSave.GetBaseException().Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                CargarDetalles();
                dialog.Close();
            };

            dialog.Controls.AddRange(new Control[] { lblCuenta, cmbCuenta, lblDebe, numDebe, lblHaber, numHaber, btnGuardarDetalle });
            dialog.ShowDialog();
        }

        private async void OnEditarAsiento(object? sender, EventArgs e)
        {
            try
            {
                // Abrir editor modal para el asiento completo
                using var context = new AppDbContext();
                var asiento = context.Asientos
                    .Include(a => a.Detalles)
                    .FirstOrDefault(a => a.Id == _asientoId);
                if (asiento == null)
                {
                    MessageBox.Show("El asiento no existe.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                using var f = new Form { Text = "Editar Asiento", Width = 700, Height = 600, StartPosition = FormStartPosition.CenterParent };
                var lblFecha = new Label { Text = "Fecha:", Left = 20, Top = 20 };
                var dtpFecha = new DateTimePicker { Left = 120, Top = 18, Width = 200, Value = asiento.Fecha ?? DateTime.Now };
                var lblDescripcion = new Label { Text = "Descripción:", Left = 20, Top = 50 };
                var txtDescripcion = new TextBox { Left = 120, Top = 48, Width = 520, Text = asiento.Descripcion ?? string.Empty };
                var lblTipo = new Label { Text = "Tipo Asiento:", Left = 20, Top = 80 };
                var cmbTipo = new ComboBox { Left = 120, Top = 78, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
                cmbTipo.Items.AddRange(new[] { "APERTURA", "CIERRE", "INGRESO", "EGRESO", "DIARIO" });
                cmbTipo.SelectedItem = asiento.TipoAsiento ?? cmbTipo.Items.Cast<string>().FirstOrDefault();

                var lblPeriodo = new Label { Text = "Periodo:", Left = 350, Top = 20 };
                var cmbPeriodo = new ComboBox { Left = 420, Top = 18, Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };
                var periodos = await context.Periodos.Include(p => p.Gestion).AsNoTracking().ToListAsync();
                cmbPeriodo.DataSource = periodos.Select(p => new { p.Id, p.Nombre }).ToList();
                cmbPeriodo.DisplayMember = "Nombre"; cmbPeriodo.ValueMember = "Id";
                cmbPeriodo.SelectedValue = asiento.PeriodoId ?? 0;

                // Usuario se inyecta desde SessionManager automáticamente.

                var dgvTmp = new DataGridView { Left = 20, Top = 120, Width = 640, Height = 360, AutoGenerateColumns = false };
                dgvTmp.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "CuentaId", DataPropertyName = "CuentaId", Visible = false });
                dgvTmp.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Cuenta", DataPropertyName = "CuentaDisplay", ReadOnly = true, Width = 300 });
                dgvTmp.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Debe", DataPropertyName = "Debe" });
                dgvTmp.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Haber", DataPropertyName = "Haber" });

                var cuentas = await context.Cuentas.AsNoTracking().ToListAsync();
                var bindingList = new System.ComponentModel.BindingList<dynamic>();
                foreach (var d in asiento.Detalles ?? new System.Collections.Generic.List<DetalleAsiento>())
                {
                    var c = cuentas.FirstOrDefault(x => x.Id == (d.CuentaId ?? 0));
                    var display = c != null ? c.Codigo + " - " + c.Nombre : (d.CuentaId?.ToString() ?? string.Empty);
                    bindingList.Add(new { CuentaId = d.CuentaId ?? 0, CuentaDisplay = display, Debe = d.Debe.GetValueOrDefault(), Haber = d.Haber.GetValueOrDefault() });
                }
                dgvTmp.DataSource = bindingList;

                var btnAdd = new Button { Text = "Agregar detalle", Left = 20, Top = 490 };
                var btnRemove = new Button { Text = "Eliminar detalle", Left = 150, Top = 490 };
                var btnSave = new Button { Text = "Guardar", Left = 520, Top = 520 };

                btnAdd.Click += (_, __) =>
                {
                    using var ff = new Form { Text = "Nuevo Detalle", Width = 420, Height = 200, StartPosition = FormStartPosition.CenterParent };
                    var cmbC = new ComboBox { Left = 20, Top = 20, Width = 360, DropDownStyle = ComboBoxStyle.DropDownList };
                    cmbC.DataSource = cuentas.Select(c => new { c.Id, Display = c.Codigo + " - " + c.Nombre }).ToList();
                    cmbC.DisplayMember = "Display"; cmbC.ValueMember = "Id";
                    var lblDebe = new Label { Text = "Debe:", Left = 20, Top = 60 };
                    var numDebe = new NumericUpDown { Left = 80, Top = 58, DecimalPlaces = 2, Maximum = 100000000, Width = 120 };
                    var lblHaber = new Label { Text = "Haber:", Left = 220, Top = 60 };
                    var numHaber = new NumericUpDown { Left = 280, Top = 58, DecimalPlaces = 2, Maximum = 100000000, Width = 120 };
                    var btnOk = new Button { Text = "OK", Left = 260, Top = 100, Width = 100 };
                    btnOk.Click += (_, __) => ff.DialogResult = DialogResult.OK;
                    ff.Controls.AddRange(new Control[] { cmbC, lblDebe, numDebe, lblHaber, numHaber, btnOk });
                    if (ff.ShowDialog(f) == DialogResult.OK)
                    {
                        var idc = Convert.ToInt32(cmbC.SelectedValue);
                        bindingList.Add(new { CuentaId = idc, CuentaDisplay = cmbC.Text, Debe = numDebe.Value, Haber = numHaber.Value });
                    }
                };
                btnRemove.Click += (_, __) => { if (dgvTmp.CurrentRow != null) bindingList.RemoveAt(dgvTmp.CurrentRow.Index); };

                btnSave.Click += (_, __) =>
                {
                    try
                    {
                        // Modificar mediante Entity Framework Core
                        var existingAsiento = context.Asientos
                            .Include(a => a.Detalles)
                            .FirstOrDefault(a => a.Id == asiento.Id);

                        bool ok = false;
                        if (existingAsiento != null)
                        {
                            existingAsiento.PeriodoId = Convert.ToInt32(cmbPeriodo.SelectedValue);
                            existingAsiento.UsuarioId = SistemaContable_app.Services.SessionManager.CurrentUser.Id;
                            existingAsiento.Fecha = dtpFecha.Value.Date;
                            existingAsiento.Descripcion = txtDescripcion.Text;
                            existingAsiento.TipoAsiento = cmbTipo.SelectedItem?.ToString() ?? string.Empty;

                            // Recrear detalles para asegurar consistencia
                            if (existingAsiento.Detalles != null)
                                context.DetallesAsiento.RemoveRange(existingAsiento.Detalles);
                            else
                                existingAsiento.Detalles = new System.Collections.Generic.List<DetalleAsiento>();
                            
                            foreach (var r in bindingList)
                            {
                                existingAsiento.Detalles.Add(new DetalleAsiento
                                {
                                    CuentaId = (int)r.CuentaId,
                                    Debe = Convert.ToDecimal(r.Debe),
                                    Haber = Convert.ToDecimal(r.Haber)
                                });
                            }
                            
                            context.SaveChanges();
                            ok = true;
                        }
                        if (ok)
                        {
                            MessageBox.Show("Asiento actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            f.Close();
                            CargarDetalles();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al actualizar asiento: {ex.GetBaseException().Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                f.Controls.AddRange(new Control[] { lblFecha, dtpFecha, lblDescripcion, txtDescripcion, lblTipo, cmbTipo, lblPeriodo, cmbPeriodo, dgvTmp, btnAdd, btnRemove, btnSave });
                f.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir editor del asiento: {ex.GetBaseException().Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OnEliminar(object? sender, EventArgs e)
        {
            if (dgvDetalles == null || dgvDetalles.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un detalle para eliminar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("¿Está seguro de que desea eliminar este detalle?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            var detalleSeleccionado = dgvDetalles.SelectedRows[0].DataBoundItem as DetalleAsiento;
            if (detalleSeleccionado == null)
            {
                MessageBox.Show("No se pudo obtener el detalle seleccionado para eliminar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using var context = new AppDbContext();
            var detalleParaEliminar = context.DetallesAsiento.Find(detalleSeleccionado.Id);
            
            if (detalleParaEliminar != null)
            {
                context.DetallesAsiento.Remove(detalleParaEliminar);
                context.SaveChanges();
                CargarDetalles();
            }
            else
            {
                MessageBox.Show("El detalle ya no existe.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                CargarDetalles();
            }
        }
        
        private void OnGuardar(object? sender, EventArgs e)
        {
            // Cada operación (Agregar/Editar/Eliminar) persiste inmediatamente.
            // Este botón recarga la grilla para reflejar el estado actual de la BD.
            CargarDetalles();
            MessageBox.Show("Vista actualizada. Los cambios se guardan automáticamente con cada operación.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private int InsertDetalleRaw(DbContext dbContext, DetalleAsiento detalle)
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
                cmd.CommandText = @"INSERT INTO DetalleAsiento (debe, haber, id_asiento, id_cuenta)
VALUES (@debe, @haber, @id_asiento, @id_cuenta);
SELECT CAST(SCOPE_IDENTITY() AS int);";

                var pDebe = cmd.CreateParameter(); pDebe.ParameterName = "@debe"; pDebe.Value = (object?)detalle.Debe ?? DBNull.Value; cmd.Parameters.Add(pDebe);
                var pHaber = cmd.CreateParameter(); pHaber.ParameterName = "@haber"; pHaber.Value = (object?)detalle.Haber ?? DBNull.Value; cmd.Parameters.Add(pHaber);
                var pAsiento = cmd.CreateParameter(); pAsiento.ParameterName = "@id_asiento"; pAsiento.Value = (object?)detalle.AsientoId ?? DBNull.Value; cmd.Parameters.Add(pAsiento);
                var pCuenta = cmd.CreateParameter(); pCuenta.ParameterName = "@id_cuenta"; pCuenta.Value = (object?)detalle.CuentaId ?? DBNull.Value; cmd.Parameters.Add(pCuenta);

                var result = cmd.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out var newId)) return newId;
                return 0;
            }
            finally
            {
                if (shouldClose && conn.State == ConnectionState.Open) conn.Close();
            }
        }

        private bool EjecutarSpAsientoUpdate(int idAsiento, int idPeriodo, int idUsuario, DateTime fecha, string descripcion, string tipoAsiento, decimal monto, System.Data.DataTable detalles)
        {
            // Ejecuta sp_Asiento_Update y devuelve true si éxito
            using var db = new AppDbContext();
            var connString = db.Database.GetDbConnection().ConnectionString;
            using var conn = new Microsoft.Data.SqlClient.SqlConnection(connString);
            using var cmd = new Microsoft.Data.SqlClient.SqlCommand("sp_Asiento_Update", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@id_asiento", idAsiento);
            cmd.Parameters.AddWithValue("@id_periodo", idPeriodo);
            cmd.Parameters.AddWithValue("@id_usuario", idUsuario);
            cmd.Parameters.AddWithValue("@fecha", fecha);
            cmd.Parameters.AddWithValue("@descripcion", (object)descripcion ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@TipoAsiento", (object)tipoAsiento ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Monto", monto);
            var tvp = new Microsoft.Data.SqlClient.SqlParameter("@Detalles", System.Data.SqlDbType.Structured) { TypeName = "dbo.DetalleAsientoTVP", Value = detalles };
            cmd.Parameters.Add(tvp);
            conn.Open();
            cmd.ExecuteNonQuery();
            return true;
        }

        private int UpdateDetalleRaw(DbContext dbContext, DetalleAsiento detalle)
        {
            if (dbContext == null) throw new ArgumentNullException(nameof(dbContext));
            if (detalle == null) throw new ArgumentNullException(nameof(detalle));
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
                cmd.CommandText = @"UPDATE DetalleAsiento SET debe = @debe, haber = @haber, id_cuenta = @id_cuenta WHERE id_detalle = @id_detalle; SELECT @@ROWCOUNT;";

                var pDebe = cmd.CreateParameter(); pDebe.ParameterName = "@debe"; pDebe.Value = (object?)detalle.Debe ?? DBNull.Value; cmd.Parameters.Add(pDebe);
                var pHaber = cmd.CreateParameter(); pHaber.ParameterName = "@haber"; pHaber.Value = (object?)detalle.Haber ?? DBNull.Value; cmd.Parameters.Add(pHaber);
                var pCuenta = cmd.CreateParameter(); pCuenta.ParameterName = "@id_cuenta"; pCuenta.Value = (object?)detalle.CuentaId ?? DBNull.Value; cmd.Parameters.Add(pCuenta);
                var pId = cmd.CreateParameter(); pId.ParameterName = "@id_detalle"; pId.Value = detalle.Id; cmd.Parameters.Add(pId);

                var result = cmd.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out var rows)) return rows;
                return 0;
            }
            finally
            {
                if (shouldClose && conn.State == ConnectionState.Open) conn.Close();
            }
        }
    }
}