using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using SistemaContable_app.Services;

namespace SistemaContable_app.Forms
{
    /// <summary>
    /// Clase base reutilizable para formularios CRUD.
    /// Elimina duplicación de código entre formularios.
    /// </summary>
    public abstract class BaseCrudForm : Form
    {
        protected DataGridView? dgvDatos;
        protected Button? btnAgregar;
        protected Button? btnEditar;
        protected Button? btnEliminar;
        protected Button? btnRefrescar;
        protected Button? btnGuardar;

        protected Panel? panelDatos;
        protected Panel? panelBotones;

        protected BaseCrudForm(string titulo, int ancho = 800, int alto = 600)
        {
            this.Text = titulo;
            this.Size = new System.Drawing.Size(ancho, alto);
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        /// <summary>Inicializa controles comunes de la interfaz CRUD.</summary>
        protected void InitializeBaseCrudControls()
        {
            var mainPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            // Panel de datos (para que subclases agreguen campos específicos)
            panelDatos = new Panel { Dock = DockStyle.Top, Height = 0, BorderStyle = BorderStyle.Fixed3D };

            // DataGridView
            dgvDatos = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = true,
                AllowUserToAddRows = false
            };

            // Aplicar Estilo Moderno
            ThemeHelper.ApplyModernStyle(dgvDatos);
            dgvDatos.CellPainting += ThemeHelper.HandleStatusPainting;

            dgvDatos.DataBindingComplete += (s, e) =>
            {
                if (!dgvDatos.Columns.Contains("btnEliminarCol"))
                {
                    var btnCol = new DataGridViewButtonColumn
                    {
                        Name = "btnEliminarCol",
                        HeaderText = "Acción",
                        Text = "🗑 Eliminar",
                        UseColumnTextForButtonValue = true,
                        Width = 85,
                        FlatStyle = FlatStyle.Flat
                    };
                    btnCol.DefaultCellStyle.ForeColor = System.Drawing.Color.White;
                    btnCol.DefaultCellStyle.BackColor = System.Drawing.Color.Crimson;
                    dgvDatos.Columns.Add(btnCol);
                }
            };

            dgvDatos.CellContentClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && dgvDatos.Columns[e.ColumnIndex].Name == "btnEliminarCol")
                {
                    dgvDatos.ClearSelection();
                    dgvDatos.Rows[e.RowIndex].Selected = true;
                    OnEliminar();
                }
            };

            // Botones
            btnAgregar = CreateButton("Agregar", BtnAgregar_Click);
            btnEditar = CreateButton("Editar", BtnEditar_Click);
            btnEliminar = CreateButton("Eliminar", BtnEliminar_Click);
            btnRefrescar = CreateButton("Refrescar", BtnRefrescar_Click);
            btnGuardar = CreateButton("Guardar", BtnGuardar_Click);

            // Panel de botones
            panelBotones = new Panel { Dock = DockStyle.Bottom, Height = 50 };
            panelBotones.Controls.AddRange(new Control[] { btnAgregar, btnEditar, btnEliminar, btnRefrescar, btnGuardar });

            // Agregar al panel principal
            mainPanel.Controls.Add(dgvDatos);
            mainPanel.Controls.Add(panelBotones);
            if (panelDatos.Height > 0)
                mainPanel.Controls.Add(panelDatos);

            this.Controls.Add(mainPanel);
            ThemeHelper.ApplyModernFormStyle(this);
            this.Load += (s, e) => CargarDatos();
        }

        private Button CreateButton(string text, EventHandler click)
        {
            var btn = new Button { Text = text, Width = 100, Margin = new Padding(5) };
            btn.Click += click;
            return btn;
        }

        private void BtnAgregar_Click(object? sender, EventArgs e) => OnAgregar();
        private void BtnEditar_Click(object? sender, EventArgs e) => OnEditar();
        private void BtnEliminar_Click(object? sender, EventArgs e) => OnEliminar();
        private void BtnRefrescar_Click(object? sender, EventArgs e) => CargarDatos();
        private void BtnGuardar_Click(object? sender, EventArgs e) => OnGuardar();

        // Métodos abstractos que las subclases deben implementar
        protected abstract void CargarDatos();
        protected abstract void OnAgregar();
        protected abstract void OnEditar();
        protected abstract void OnEliminar();
        protected abstract void OnGuardar();

        /// <summary>Muestra un mensaje de error estándar.</summary>
        protected void MostrarError(string mensaje, Exception? ex = null)
        {
            string logPath = string.Empty;
            if (ex != null)
            {
                try
                {
                    logPath = Path.Combine(Path.GetTempPath(), "SistemaContable_errors.log");
                    var entry = $"[{DateTime.Now:O}] {mensaje}\n{ex.GetBaseException()}\n\n";
                    File.AppendAllText(logPath, entry);
                }
                catch
                {
                    // No interrumpir la aplicación si el logging falla
                }
            }

            var display = ex != null ? $"{mensaje}\n\nDetalle: {ex.GetBaseException().Message}" : mensaje;
            if (!string.IsNullOrEmpty(logPath)) display += $"\n\nSe registró el error en: {logPath}";
            MessageBox.Show(display, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// <summary>Muestra un mensaje de éxito estándar.</summary>
        protected void MostrarExito(string mensaje)
        {
            MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>Muestra un mensaje informativo estándar.</summary>
        protected void MostrarInfo(string mensaje)
        {
            MessageBox.Show(mensaje, "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>Pide confirmación al usuario.</summary>
        protected bool ConfirmarAccion(string mensaje)
        {
            return MessageBox.Show(mensaje, "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }
    }
}
