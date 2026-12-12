using System;
using SistemaContable_app.Data;
using System.Drawing;
using System.Windows.Forms;
using SistemaContable_app.Models;
using SistemaContable_app.Services;

namespace SistemaContable_app.Forms
{
	/// <summary>
	/// Formulario para la administración de Usuarios (CRUD).
	/// Permite gestionar los accesos, contraseñas y roles de los usuarios del sistema.
	/// </summary>
	public partial class frmUsuario : Form
	{
		private Label lblNombreU = null!;
		private Label lblClave = null!;
		private Label lblNombre = null!;
		private Label lblEmail = null!;
		private Label lblEstado = null!;
		private TextBox txtNombreU = null!;
		private TextBox txtClave = null!;
		private TextBox txtNombre = null!;
		private TextBox txtEmail = null!;
		private ComboBox cmbEstado = null!;
		private Button btnGuardar = null!;
		private Button btnCancelar = null!;

		public frmUsuario()
		{
			InitializeComponent();
		}

		private void InitializeComponent()
		{
			this.Text = "Nuevo Usuario";
			this.Size = new Size(380, 310);
			this.StartPosition = FormStartPosition.CenterParent;

			lblNombreU = new Label() { Text = "Usuario:", Location = new Point(20, 20), Size = new Size(100, 22) };
			txtNombreU = new TextBox() { Location = new Point(120, 20), Size = new Size(220, 22) };

			lblClave = new Label() { Text = "Clave:", Location = new Point(20, 60), Size = new Size(100, 22) };
			txtClave = new TextBox() { Location = new Point(120, 60), Size = new Size(220, 22) };

			lblNombre = new Label() { Text = "Nombre:", Location = new Point(20, 100), Size = new Size(100, 22) };
			txtNombre = new TextBox() { Location = new Point(120, 100), Size = new Size(220, 22) };

			lblEmail = new Label() { Text = "Email:", Location = new Point(20, 140), Size = new Size(100, 22) };
			txtEmail = new TextBox() { Location = new Point(120, 140), Size = new Size(220, 22) };

			lblEstado = new Label() { Text = "Estado:", Location = new Point(20, 180), Size = new Size(100, 22) };
			cmbEstado = new ComboBox() { Location = new Point(120, 180), Size = new Size(220, 22), DropDownStyle = ComboBoxStyle.DropDownList };
			cmbEstado.Items.AddRange(new[] { "Activo", "Inactivo" });
			cmbEstado.SelectedIndex = 0;

			btnGuardar = new Button() { Text = "Guardar", Location = new Point(120, 220), Size = new Size(90, 30) };
			btnCancelar = new Button() { Text = "Cancelar", Location = new Point(250, 220), Size = new Size(90, 30) };

			btnGuardar.Click += BtnGuardar_Click;
			btnCancelar.Click += (s, e) => this.Close();

			this.Controls.Add(lblNombreU);
			this.Controls.Add(txtNombreU);
			this.Controls.Add(lblClave);
			this.Controls.Add(txtClave);
			this.Controls.Add(lblNombre);
			this.Controls.Add(txtNombre);
			this.Controls.Add(lblEmail);
			this.Controls.Add(txtEmail);
			this.Controls.Add(lblEstado);
			this.Controls.Add(cmbEstado);
			this.Controls.Add(btnGuardar);
			this.Controls.Add(btnCancelar);
		}

		private void BtnGuardar_Click(object? sender, EventArgs e)
		{
			var nombreU = txtNombreU.Text.Trim();
			var clave = txtClave.Text;
			var nombre = txtNombre.Text.Trim();
			var email = txtEmail.Text.Trim();
			var estado = cmbEstado.SelectedItem?.ToString() ?? "Activo";

			if (string.IsNullOrEmpty(nombreU) || string.IsNullOrEmpty(clave))
			{
				MessageBox.Show("Usuario y clave son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			try
			{
				var user = new Usuario
				{
					Username = nombreU,
					Nombre = nombre,
					Clave = clave,
					Email = string.IsNullOrWhiteSpace(email) ? null : email,
					Activo = estado == "Activo"
				};
				using var context = new AppDbContext();
				context.Usuarios.Add(user);
				context.SaveChanges();
				MessageBox.Show("Usuario guardado correctamente.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
				this.DialogResult = DialogResult.OK;
				this.Close();
			}
			catch (Exception ex)
			{
				// Mostrar detalles completos para diagnóstico (incluye inner exceptions)
				MessageBox.Show($"Error al guardar el usuario:\n{ex.ToString()}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
	}
}
