// Archivo: frmLogin.cs
// Login moderno y con gestión de sesión

using System;
using SistemaContable_app.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SistemaContable_app.Forms;
using SistemaContable_app.Services;

namespace SistemaContable_app
{
    public partial class frmLogin : Form
    {
        private TextBox txtUsuario = null!;
        private TextBox txtClave = null!;
        private Button btnLogin = null!;
        private Button btnNuevoUsuario = null!;

        public frmLogin()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Inicio de Sesión";
            this.Size = new Size(400, 360);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var mainPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(30) };
            this.Controls.Add(mainPanel);

            var titleLabel = new Label
            {
                Text = "SISTEMA CONTABLE",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 60,
                TextAlign = ContentAlignment.MiddleCenter
            };
            mainPanel.Controls.Add(titleLabel);

            var formPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10, 20, 10, 0) };
            mainPanel.Controls.Add(formPanel);

            formPanel.BringToFront();

            var lblUsuario = new Label { Text = "Usuario:", Left = 20, Top = 20, Width = 80 };
            txtUsuario = new TextBox { Left = 110, Top = 17, Width = 200 };

            var lblClave = new Label { Text = "Contraseña:", Left = 20, Top = 60, Width = 80 };
            txtClave = new TextBox { Left = 110, Top = 57, Width = 200, PasswordChar = '•' };

            btnLogin = new Button { Text = "Ingresar", Left = 110, Top = 110, Width = 200, Height = 45 };
            btnLogin.Click += btnLogin_Click;

            btnNuevoUsuario = new Button { Text = "Crear Usuario", Left = 110, Top = 165, Width = 200, Height = 35 };
            btnNuevoUsuario.Click += BtnNuevoUsuario_Click;

            formPanel.Controls.AddRange(new Control[] { lblUsuario, txtUsuario, lblClave, txtClave, btnLogin, btnNuevoUsuario });

            ThemeHelper.ApplyModernFormStyle(this);
            ThemeHelper.StyleButton(btnLogin, true);
        }

        private void BtnNuevoUsuario_Click(object? sender, EventArgs e)
        {
            using var f = new frmUsuario();
            f.ShowDialog(this);
            // Refresh theme if needed
            ThemeHelper.ApplyModernFormStyle(this);
        }

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            string nombreUsuario = txtUsuario.Text.Trim();
            string clave = txtClave.Text;

            if (string.IsNullOrEmpty(nombreUsuario) || string.IsNullOrEmpty(clave))
            {
                MessageBox.Show("Por favor, ingrese su usuario y contraseña.", "Campos Vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;
                using var context = new AppDbContext();
                var usuario = context.Usuarios.FirstOrDefault(u => u.Nombre == nombreUsuario && u.Activo == true);

                if (usuario != null && usuario.Clave == clave) // NOTA: Pendiente Fase 1 (Hashing)
                {
                    // ! Registro en el Gestor de Sesiones !
                    SessionManager.Login(usuario);

                    var main = new frmMain(usuario.Nombre ?? "");
                    main.FormClosed += (s, ev) => this.Close();
                    main.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos.", "Error de Autenticación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error de conexión: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }
    }
}
