using System;
using System.Windows.Forms;
using System.Drawing;

namespace SistemaContable_app.Services
{
    /// <summary>
    /// Cuadro de diálogo personalizado para validaciones con devolución de foco.
    /// </summary>
    public class SmartValidationDialog : Form
    {
        private Label lblTitle = null!;
        private Label lblMessage = null!;
        private Label lblSuggestion = null!;
        private Button btnAceptar = null!;
        private Panel pnlHeader = null!;
        private PictureBox picIcon = null!;
        private ValidationMessage validationMessage;

        public SmartValidationDialog(ValidationMessage validation)
        {
            validationMessage = validation;
            InitializeComponent();
            LoadMessage();
        }

        private void InitializeComponent()
        {
            // Propiedades generales del formulario
            this.Text = "Validación del Sistema";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(450, 280);
            this.BackColor = Color.White;
            this.Icon = SystemIcons.Information;

            // Panel Header con color según nivel
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = validationMessage.GetBackColor()
            };

            // Icono según el tipo de validación
            picIcon = new PictureBox
            {
                Image = GetIconImage(validationMessage.GetIcon()),
                SizeMode = PictureBoxSizeMode.StretchImage,
                Size = new Size(40, 40),
                Location = new Point(15, 15)
            };

            // Título
            lblTitle = new Label
            {
                Text = validationMessage.GetTitle(),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = GetTitleColor(),
                AutoSize = false,
                Location = new Point(65, 15),
                Size = new Size(360, 40),
                TextAlign = ContentAlignment.MiddleLeft
            };

            pnlHeader.Controls.Add(picIcon);
            pnlHeader.Controls.Add(lblTitle);

            // Panel de contenido
            Panel pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(15, 15, 15, 70),
                BackColor = Color.White
            };

            // Mensaje principal
            lblMessage = new Label
            {
                Text = validationMessage.Message,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(51, 51, 51),
                AutoSize = false,
                Size = new Size(400, 80),
                Location = new Point(15, 85),
                TextAlign = ContentAlignment.TopLeft,
                Margin = new Padding(0, 10, 0, 10)
            };
            lblMessage.Text = validationMessage.Message;

            pnlContent.Controls.Add(lblMessage);

            // Sugerencia (si existe)
            if (!string.IsNullOrEmpty(validationMessage.Suggestion))
            {
                lblSuggestion = new Label
                {
                    Text = "💡 " + validationMessage.Suggestion,
                    Font = new Font("Segoe UI", 9, FontStyle.Italic),
                    ForeColor = Color.FromArgb(100, 100, 100),
                    AutoSize = false,
                    Size = new Size(400, 60),
                    Location = new Point(15, 170),
                    TextAlign = ContentAlignment.TopLeft,
                    BackColor = Color.FromArgb(245, 245, 245),
                    Padding = new Padding(10, 10, 10, 10)
                };
                pnlContent.Controls.Add(lblSuggestion);
                this.Size = new Size(450, 340);
            }

            // Botón Aceptar
            btnAceptar = new Button
            {
                Text = "Entendido",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(120, 40),
                Location = new Point(this.Width / 2 - 60, this.Height - 55),
                BackColor = validationMessage.Level switch
                {
                    ValidationLevel.Prerequisite => Color.FromArgb(255, 140, 0),
                    ValidationLevel.Data => Color.FromArgb(255, 165, 0),
                    ValidationLevel.Business => Color.FromArgb(220, 53, 69),
                    _ => Color.FromArgb(51, 122, 183)
                },
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat
            };

            btnAceptar.Click += BtnAceptar_Click;
            btnAceptar.FlatAppearance.BorderSize = 0;

            this.Controls.Add(pnlContent);
            this.Controls.Add(pnlHeader);
            this.Controls.Add(btnAceptar);
        }

        private void LoadMessage()
        {
            // El mensaje ya se configura en InitializeComponent
        }

        private void BtnAceptar_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            
            // Devolver foco al control que causó el error
            if (validationMessage.SourceControl != null && validationMessage.SourceControl.CanFocus)
            {
                validationMessage.SourceControl.Focus();
                
                // Si es un TextBox, seleccionar todo el texto
                if (validationMessage.SourceControl is TextBox textBox)
                {
                    textBox.SelectAll();
                }
            }
            
            this.Close();
        }

        private Image GetIconImage(MessageBoxIcon icon)
        {
            return icon switch
            {
                MessageBoxIcon.Warning => SystemIcons.Warning.ToBitmap(),
                MessageBoxIcon.Error => SystemIcons.Error.ToBitmap(),
                MessageBoxIcon.Information => SystemIcons.Information.ToBitmap(),
                _ => SystemIcons.Information.ToBitmap()
            };
        }

        private Color GetTitleColor()
        {
            return validationMessage.Level switch
            {
                ValidationLevel.Prerequisite => Color.FromArgb(184, 82, 0),
                ValidationLevel.Data => Color.FromArgb(184, 100, 0),
                ValidationLevel.Business => Color.FromArgb(177, 0, 0),
                _ => Color.FromArgb(51, 51, 51)
            };
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            btnAceptar.Focus();
        }
    }
}
