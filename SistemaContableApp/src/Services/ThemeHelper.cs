using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SistemaContable_app.Services
{
    /// <summary>
    /// Utilidad centralizada para manejar el diseño (UI/UX) de la aplicación.
    /// Define la paleta de colores, estilos de botones, grillas y componentes para asegurar una apariencia consistente y moderna (tipo web).
    /// </summary>
    public static class ThemeHelper
    {
        // --- Colores Modernos Principales ---
        
        /// <summary>Color primario usado para acciones destacadas (ej. Guardar).</summary>
        public static readonly Color PrimaryBlue = ColorTranslator.FromHtml("#2563EB");
        
        /// <summary>Fondo de los encabezados de tablas (Oscuro).</summary>
        public static readonly Color HeaderBg = ColorTranslator.FromHtml("#1E293B");
        
        /// <summary>Texto de los encabezados de tablas (Blanco).</summary>
        public static readonly Color HeaderText = Color.White;
        
        /// <summary>Fondo para elementos seleccionados en una lista o grilla.</summary>
        public static readonly Color SelectionBg = ColorTranslator.FromHtml("#EFF6FF");
        
        /// <summary>Color de texto para elementos seleccionados en una lista o grilla.</summary>
        public static readonly Color SelectionFore = ColorTranslator.FromHtml("#1E40AF");
        
        /// <summary>Color para las líneas divisorias de las tablas.</summary>
        public static readonly Color GridLines = ColorTranslator.FromHtml("#F1F5F9");
        
        // --- Píldoras de Estado (Status Badges) ---
        
        /// <summary>Fondo para estados de éxito (ej. Activo).</summary>
        public static readonly Color StatusSuccessBg = ColorTranslator.FromHtml("#DCFCE7");
        public static readonly Color StatusSuccessText = ColorTranslator.FromHtml("#166534");
        
        /// <summary>Fondo para estados de peligro/error (ej. Inactivo, Cancelado).</summary>
        public static readonly Color StatusDangerBg = ColorTranslator.FromHtml("#FEE2E2");
        public static readonly Color StatusDangerText = ColorTranslator.FromHtml("#991B1B");
        
        /// <summary>Fondo para estados neutrales (ej. Pendiente).</summary>
        public static readonly Color StatusNeutralBg = ColorTranslator.FromHtml("#F3F4F6");
        public static readonly Color StatusNeutralText = ColorTranslator.FromHtml("#374151");

        // --- Colores de Controles Básicos ---
        
        /// <summary>Color del borde de los controles estándar (ej. TextBoxes).</summary>
        public static readonly Color ControlBorder = ColorTranslator.FromHtml("#D1D5DB");
        
        /// <summary>Color del texto principal para las etiquetas descriptivas.</summary>
        public static readonly Color LabelText = ColorTranslator.FromHtml("#374151");

        /// <summary>
        /// Aplica un estilo moderno inspirado en dashboards web a un DataGridView.
        /// </summary>
        public static void ApplyModernStyle(DataGridView dgv)
        {
            dgv.EnableHeadersVisualStyles = false;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = GridLines;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AllowUserToResizeRows = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Estilo de Encabezados
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = HeaderBg;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = HeaderText;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = HeaderBg;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 45;

            // Estilo de Filas
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(31, 41, 55); // Slate 800 (Very dark)
            dgv.DefaultCellStyle.SelectionBackColor = SelectionBg;
            dgv.DefaultCellStyle.SelectionForeColor = SelectionFore;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgv.RowTemplate.Height = 40;

            // Estilo de Filas Alternas
            dgv.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F9FAFB");
        }

        /// <summary>
        /// Aplica estilos modernos a todos los controles de un formulario.
        /// </summary>
        public static void ApplyModernFormStyle(Form f)
        {
            f.BackColor = Color.White;
            f.Font = new Font("Segoe UI", 9.5F);

            foreach (Control c in f.Controls)
            {
                ApplyControlStyle(c);
            }
        }

        private static void ApplyControlStyle(Control c)
        {
            if (c is Button btn)
            {
                StyleButton(btn);
            }
            else if (c is Label lbl)
            {
                lbl.ForeColor = LabelText;
                lbl.Font = new Font("Segoe UI Semibold", 9.5F);
            }
            else if (c is TextBox txt)
            {
                txt.BorderStyle = BorderStyle.FixedSingle;
            }
            else if (c is ComboBox cmb)
            {
                cmb.FlatStyle = FlatStyle.Flat;
            }
            else if (c is Panel p)
            {
                p.BackColor = Color.White; // Fondo sólido para evitar parpadeos o invisibilidad
                foreach (Control sub in p.Controls) ApplyControlStyle(sub);
            }
            else if (c is GroupBox gb)
            {
                gb.FlatStyle = FlatStyle.Flat;
                gb.ForeColor = LabelText;
                foreach (Control sub in gb.Controls) ApplyControlStyle(sub);
            }
            else if (c is DateTimePicker dtp)
            {
                dtp.Font = new Font("Segoe UI", 9F);
            }
            else if (c is NumericUpDown num)
            {
                num.Font = new Font("Segoe UI", 9F);
            }
        }

        public static void StyleButton(Button btn, bool primary = false)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            btn.Font = new Font("Segoe UI Semibold", 9.5F);
            btn.Height = 35;

            if (primary || btn.Text.ToLower().Contains("guardar") || btn.Text.ToLower().Contains("agregar"))
            {
                btn.BackColor = PrimaryBlue;
                btn.ForeColor = Color.White;
            }
            else if (btn.Text.ToLower().Contains("eliminar") || btn.Text.ToLower().Contains("borrar"))
            {
                btn.BackColor = Color.Crimson;
                btn.ForeColor = Color.White;
            }
            else
            {
                btn.BackColor = ColorTranslator.FromHtml("#E5E7EB");
                btn.ForeColor = ColorTranslator.FromHtml("#374151");
            }
        }

        /// <summary>
        /// Maneja el evento CellPainting para dibujar etiquetas tipo "píldora" en columnas específicas.
        /// </summary>
        public static void HandleStatusPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Graphics == null) return;

            var dgv = (DataGridView)sender!;
            string colName = dgv.Columns[e.ColumnIndex].Name.ToLower();
            string dataProp = dgv.Columns[e.ColumnIndex].DataPropertyName?.ToLower() ?? "";

            // Identificar si es una columna de "Estado"
            if (colName.Contains("estado") || dataProp.Contains("estado") || colName.Contains("tipo"))
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.ContentForeground);

                string value = e.Value?.ToString() ?? "";
                if (string.IsNullOrEmpty(value)) return;

                Color bg = StatusNeutralBg;
                Color text = StatusNeutralText;

                // Lógica de colores según el texto
                string valLower = value.ToLower();
                if (valLower.Contains("activo") || valLower.Contains("confirmado") || valLower.Contains("ingreso") || valLower.Contains("apertura"))
                {
                    bg = StatusSuccessBg;
                    text = StatusSuccessText;
                }
                else if (valLower.Contains("inactivo") || valLower.Contains("cancelado") || valLower.Contains("egreso") || valLower.Contains("cierre"))
                {
                    bg = StatusDangerBg;
                    text = StatusDangerText;
                }

                DrawPill(e.Graphics, e.CellBounds, value, bg, text, dgv.DefaultCellStyle.Font);
                e.Handled = true;
            }
        }

        private static void DrawPill(Graphics g, Rectangle bounds, string text, Color bgColor, Color textColor, Font font)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Medir texto para ajustar el tamaño de la píldora
            Size textSize = TextRenderer.MeasureText(text, font);
            int padding = 12;
            int hPadding = 6;
            Rectangle pillRect = new Rectangle(
                bounds.X + (bounds.Width - textSize.Width - padding) / 2,
                bounds.Y + (bounds.Height - textSize.Height - hPadding) / 2,
                textSize.Width + padding,
                textSize.Height + hPadding
            );

            // Dibujar fondo redondeado
            using (GraphicsPath path = GetRoundedRect(pillRect, pillRect.Height / 2))
            using (Brush brush = new SolidBrush(bgColor))
            {
                g.FillPath(brush, path);
            }

            // Dibujar texto
            TextRenderer.DrawText(g, text, font, pillRect, textColor, TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
        }

        private static GraphicsPath GetRoundedRect(Rectangle bounds, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = radius * 2;
            Rectangle arc = new Rectangle(bounds.X, bounds.Y, diameter, diameter);

            path.AddArc(arc, 180, 90);
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();
            return path;
        }

        // ─────────────────────────────────────────────────────────
        // Métodos Nuevos para el Dashboard Moderno
        // ─────────────────────────────────────────────────────────

        /// <summary>
        /// Aplica el estilo de botón de barra lateral estilo web moderno.
        /// </summary>
        public static void StyleSidebarButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 80, 115);
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(80, 105, 145);
            btn.BackColor = Color.Transparent;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI Semibold", 10F);
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(20, 0, 0, 0);
            btn.Height = 45;
            btn.Cursor = Cursors.Hand;
            btn.Dock = DockStyle.Top;
        }

        /// <summary>
        /// Pinta un panel blanco con bordes redondeados y sombra sutil (card blanca).
        /// </summary>
        public static void PaintCard(object? sender, PaintEventArgs e)
        {
            if (sender is Panel panel)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);

                using GraphicsPath path = GetRoundedRect(rect, 12);
                using SolidBrush brush = new SolidBrush(Color.White);
                using Pen pen = new Pen(Color.FromArgb(229, 231, 235), 1);
                e.Graphics.FillPath(brush, path);
                e.Graphics.DrawPath(pen, path);
            }
        }

        /// <summary>
        /// Pinta un panel con gradiente diagonal y bordes redondeados (card de color).
        /// </summary>
        public static void PaintGradientCard(Panel panel, PaintEventArgs e, Color color1, Color color2)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);

            using GraphicsPath path = GetRoundedRect(rect, 12);
            using LinearGradientBrush brush = new LinearGradientBrush(rect, color1, color2, 135f);
            e.Graphics.FillPath(brush, path);
        }
    }
}
