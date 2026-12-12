using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SistemaContable_app.Forms;
using SistemaContable_app.Services;
using System.Linq;

namespace SistemaContable_app
{
    /// <summary>
    /// Formulario principal (Main/Dashboard) de la aplicación.
    /// Contiene la barra lateral de navegación (Sidebar), barra superior (TopBar)
    /// y el área de contenido principal donde se muestran los indicadores financieros (Cards).
    /// Actúa como contenedor (MDI o layout personalizado) para abrir otros formularios de gestión.
    /// </summary>
    public class frmMain : Form
    {
        // ── Paneles Estructurales ──────────────────────────────────────
        private Panel pnlSidebar         = null!;
        private Panel pnlSidebarHeader   = null!;
        private Panel pnlContent         = null!;
        private Panel pnlTopBar          = null!;
        private Panel pnlCards           = null!;
        private Panel pnlTableArea       = null!;

        // ── Sidebar Labels ─────────────────────────────────────────────
        private Label lblAppName         = null!;
        private Label lblAppSub          = null!;
        private Label lblSectionLabel    = null!;

        // ── Sidebar Buttons (Navegación) ───────────────────────────────
        private Button btnDashboard      = null!;
        private Button btnUsuarios       = null!;
        private Button btnCuentas        = null!;
        private Button btnGestiones      = null!;
        private Button btnPeriodos       = null!;
        private Button btnAsientos       = null!;
        private Button btnLibroDiario    = null!;
        private Button btnReportes       = null!;
        private Button btnSalir          = null!;

        // ── TopBar ─────────────────────────────────────────────────────
        private Label lblBienvenida      = null!;
        private Label lblFecha           = null!;

        // ── Dashboard Cards ────────────────────────────────────────────
        private Panel cardIngresos       = null!;
        private Panel cardEgresos        = null!;
        private Panel cardBalance        = null!;
        private Label lblValorIngresos   = null!;
        private Label lblValorEgresos    = null!;
        private Label lblValorBalance    = null!;

        private string _usuario = string.Empty;

        // ─────────────────────────────────────────────────────────────────
        public frmMain(string usuario = "")
        {
            _usuario = usuario;
            InitializeLayout();
            this.Load += (s, e) => ActualizarDashboard();
        }

        // ═══════════════════════════════════════════════════════════════
        // CONSTRUCCIÓN DEL LAYOUT
        // ═══════════════════════════════════════════════════════════════
        private void InitializeLayout()
        {
            // ── Ventana base ──────────────────────────────────────────
            this.Text            = "Sistema Contable";
            this.MinimumSize     = new Size(1200, 700);
            this.WindowState     = FormWindowState.Maximized;
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.BackColor       = Color.FromArgb(248, 250, 252);
            this.Font            = new Font("Segoe UI", 9.5F);
            this.FormBorderStyle = FormBorderStyle.Sizable;

            BuildSidebar();
            BuildContentArea();

            this.Controls.Add(pnlContent);
            this.Controls.Add(pnlSidebar);
        }

        // ─────────────────────────────────────────────────────────────────
        private void BuildSidebar()
        {
            pnlSidebar = new Panel
            {
                Dock      = DockStyle.Left,
                Width     = 240,
                BackColor = Color.FromArgb(15, 23, 42),  // Slate-900
            };

            // ── Logo / Header ─────────────────────────────────────────
            pnlSidebarHeader = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 90,
                BackColor = Color.FromArgb(10, 18, 35),
                Padding   = new Padding(20, 0, 0, 0)
            };

            lblAppName = new Label
            {
                Text      = "SistemaContable",
                ForeColor = Color.White,
                Font      = new Font("Segoe UI", 12F, FontStyle.Bold),
                AutoSize  = false,
                Width     = 220,
                Height    = 28,
                Location  = new Point(20, 26),
                BackColor = Color.Transparent
            };

            lblAppSub = new Label
            {
                Text      = "Módulo Financiero",
                ForeColor = Color.FromArgb(100, 116, 139),  // Slate-500
                Font      = new Font("Segoe UI", 8.5F),
                AutoSize  = false,
                Width     = 220,
                Height    = 20,
                Location  = new Point(20, 54),
                BackColor = Color.Transparent
            };

            pnlSidebarHeader.Controls.Add(lblAppName);
            pnlSidebarHeader.Controls.Add(lblAppSub);

            // ── Etiqueta de sección ───────────────────────────────────
            lblSectionLabel = new Label
            {
                Text      = "NAVEGACIÓN",
                ForeColor = Color.FromArgb(71, 85, 105),  // Slate-600
                Font      = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                AutoSize  = false,
                Dock      = DockStyle.Top,
                Height    = 35,
                Padding   = new Padding(22, 14, 0, 0),
                BackColor = Color.Transparent
            };

            // ── Botones de Navegación ─────────────────────────────────
            btnDashboard   = CrearBtnSidebar("⊞  Dashboard");
            btnUsuarios    = CrearBtnSidebar("👤  Usuarios");
            btnCuentas     = CrearBtnSidebar("📂  Cuentas");
            btnGestiones   = CrearBtnSidebar("📁  Gestiones");
            btnPeriodos    = CrearBtnSidebar("📅  Períodos");
            btnAsientos    = CrearBtnSidebar("📋  Asientos Contables");
            btnLibroDiario = CrearBtnSidebar("📖  Libro Diario");
            btnReportes    = CrearBtnSidebar("📊  Reportes");

            // ── Botón Salir (al fondo) ────────────────────────────────
            btnSalir = new Button
            {
                Text      = "⬤  Cerrar Sesión",
                Dock      = DockStyle.Bottom,
                Height    = 48,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(127, 29, 29),  // Rojo oscuro
                ForeColor = Color.White,
                Font      = new Font("Segoe UI Semibold", 10F),
                Cursor    = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding   = new Padding(22, 0, 0, 0)
            };
            btnSalir.FlatAppearance.BorderSize = 0;
            btnSalir.FlatAppearance.MouseOverBackColor = Color.FromArgb(153, 27, 27);

            // ── Eventos ───────────────────────────────────────────────
            btnDashboard.Click   += (s, e) => MostrarDashboard();
            btnUsuarios.Click    += (s, e) => AbrirVentana(new frmUsuario());
            btnCuentas.Click     += (s, e) => AbrirVentana(new frmCuenta());
            btnGestiones.Click   += (s, e) => AbrirVentana(new frmGestion());
            btnPeriodos.Click    += (s, e) => AbrirVentana(new frmPeriodo());
            btnAsientos.Click    += (s, e) => AbrirVentana(new frmAsientoContable());
            btnLibroDiario.Click += (s, e) => AbrirVentana(new frmLibroDiario());
            btnReportes.Click    += (s, e) => AbrirVentana(new frmReportes());
            btnSalir.Click       += (s, e) => this.Close();

            // ── Agregar controles al sidebar (Top es de abajo hacia arriba)
            pnlSidebar.Controls.Add(btnReportes);
            pnlSidebar.Controls.Add(btnLibroDiario);
            pnlSidebar.Controls.Add(btnAsientos);
            pnlSidebar.Controls.Add(btnPeriodos);
            pnlSidebar.Controls.Add(btnGestiones);
            pnlSidebar.Controls.Add(btnCuentas);
            pnlSidebar.Controls.Add(btnUsuarios);
            pnlSidebar.Controls.Add(btnDashboard);
            pnlSidebar.Controls.Add(lblSectionLabel);
            pnlSidebar.Controls.Add(pnlSidebarHeader);
            pnlSidebar.Controls.Add(btnSalir);
        }

        // ─────────────────────────────────────────────────────────────────
        private Button CrearBtnSidebar(string texto)
        {
            var btn = new Button { Text = texto };
            ThemeHelper.StyleSidebarButton(btn);
            return btn;
        }

        // ─────────────────────────────────────────────────────────────────
        private void BuildContentArea()
        {
            pnlContent = new Panel
            {
                Dock      = DockStyle.Fill,
                BackColor = Color.FromArgb(248, 250, 252)
            };

            // ── Barra Superior ────────────────────────────────────────
            pnlTopBar = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 65,
                BackColor = Color.White,
                Padding   = new Padding(30, 0, 30, 0)
            };
            // Dibujar línea inferior
            pnlTopBar.Paint += (s, e) =>
            {
                e.Graphics.DrawLine(
                    new Pen(Color.FromArgb(226, 232, 240), 1),
                    0, pnlTopBar.Height - 1,
                    pnlTopBar.Width, pnlTopBar.Height - 1);
            };

            lblBienvenida = new Label
            {
                Text      = $"Bienvenido, {_usuario}",
                Font      = new Font("Segoe UI Semibold", 13F),
                ForeColor = Color.FromArgb(15, 23, 42),
                AutoSize  = true,
                Location  = new Point(30, 20)
            };
            lblFecha = new Label
            {
                Text      = DateTime.Now.ToString("dddd, dd MMMM yyyy"),
                Font      = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(100, 116, 139),
                AutoSize  = true,
                Location  = new Point(30, 42)
            };

            pnlTopBar.Controls.Add(lblBienvenida);
            pnlTopBar.Controls.Add(lblFecha);

            // ── Área de Cards ─────────────────────────────────────────
            pnlCards = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 165,
                BackColor = Color.Transparent,
                Padding   = new Padding(30, 25, 30, 10)
            };

            cardIngresos = CrearCard();
            cardEgresos  = CrearCard();
            cardBalance  = CrearCard();

            lblValorIngresos = LlenarCard(cardIngresos,
                color1: Color.FromArgb(37, 99, 235),   // Azul
                color2: Color.FromArgb(99, 102, 241),  // Indigo
                icono: "↑", titulo: "Total Ingresos", valor: "Bs. 0.00", sub: "Período Actual");

            lblValorEgresos = LlenarCard(cardEgresos,
                color1: Color.FromArgb(220, 38, 38),   // Rojo
                color2: Color.FromArgb(239, 68, 68),   // Rojo claro
                icono: "↓", titulo: "Total Egresos", valor: "Bs. 0.00", sub: "Período Actual");

            lblValorBalance = LlenarCard(cardBalance,
                color1: Color.FromArgb(5, 150, 105),   // Verde Esmeralda
                color2: Color.FromArgb(16, 185, 129),  // Verde claro
                icono: "≡", titulo: "Balance Neto", valor: "Bs. 0.00", sub: "Estado Actual");

            pnlCards.Controls.Add(cardBalance);
            pnlCards.Controls.Add(cardEgresos);
            pnlCards.Controls.Add(cardIngresos);

            // ── Área de Contenido Principal ───────────────────────────
            pnlTableArea = new Panel
            {
                Dock      = DockStyle.Fill,
                BackColor = Color.Transparent,
                Padding   = new Padding(30, 10, 30, 30)
            };

            var lblUltimosAsientos = new Label
            {
                Text      = "Resumen del Sistema",
                Font      = new Font("Segoe UI Semibold", 14F),
                ForeColor = Color.FromArgb(15, 23, 42),
                AutoSize  = true,
                Location  = new Point(30, 15)
            };
            var lblSub = new Label
            {
                Text      = "Selecciona una opción del menú lateral para comenzar a registrar operaciones contables.",
                Font      = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(100, 116, 139),
                AutoSize  = true,
                Location  = new Point(30, 45)
            };

            pnlTableArea.Controls.Add(lblUltimosAsientos);
            pnlTableArea.Controls.Add(lblSub);

            pnlContent.Controls.Add(pnlTableArea);
            pnlContent.Controls.Add(pnlCards);
            pnlContent.Controls.Add(pnlTopBar);
        }

        // ─────────────────────────────────────────────────────────────────
        private Panel CrearCard()
        {
            return new Panel
            {
                Size      = new Size(10, 120),  // Ancho se ajusta en OnResize
                BackColor = Color.Transparent
            };
        }

        private Label LlenarCard(Panel card, Color color1, Color color2, string icono, string titulo, string valor, string sub)
        {
            card.Paint += (s, e) => ThemeHelper.PaintGradientCard(card, e, color1, color2);

            var lblIcono = new Label
            {
                Text      = icono,
                Font      = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = Color.FromArgb(180, 255, 255, 255),
                AutoSize  = true,
                Location  = new Point(20, 14),
                BackColor = Color.Transparent
            };
            var lblTitulo = new Label
            {
                Text      = titulo,
                Font      = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(200, 255, 255, 255),
                AutoSize  = true,
                Location  = new Point(20, 55),
                BackColor = Color.Transparent
            };
            var lblValor = new Label
            {
                Text      = valor,
                Font      = new Font("Segoe UI Black", 16F),
                ForeColor = Color.White,
                AutoSize  = true,
                Location  = new Point(20, 73),
                BackColor = Color.Transparent
            };
            var lblSub2 = new Label
            {
                Text      = sub,
                Font      = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(180, 255, 255, 255),
                AutoSize  = true,
                Location  = new Point(20, 102),
                BackColor = Color.Transparent
            };

            card.Controls.AddRange(new Control[] { lblIcono, lblTitulo, lblValor, lblSub2 });
            return lblValor;
        }

        // ─────────────────────────────────────────────────────────────────
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            ReajustarCards();
        }

        private void ReajustarCards()
        {
            if (pnlCards == null) return;

            int totalWidth  = pnlCards.ClientSize.Width - 60; // margen
            int cardWidth   = Math.Max(150, (totalWidth - 40) / 3); // 40px de gap total
            int gap         = 20;
            int y           = 25;

            if (cardIngresos != null) { cardIngresos.SetBounds(30, y, cardWidth, 120); }
            if (cardEgresos  != null) { cardEgresos.SetBounds(30 + cardWidth + gap, y, cardWidth, 120); }
            if (cardBalance  != null) { cardBalance.SetBounds(30 + (cardWidth + gap) * 2, y, cardWidth, 120); }
        }

        // ─────────────────────────────────────────────────────────────────
        private void MostrarDashboard()
        {
            // Acción futura: mostrar grid de últimos asientos en pnlTableArea
        }

        private void AbrirVentana(Form form)
        {
            form.ShowDialog(this);
            ActualizarDashboard();
        }

        private void ActualizarDashboard()
        {
            try
            {
                using var ctx = new SistemaContable_app.Data.AppDbContext();
                
                var ingresos = ctx.DetallesAsiento
                    .Where(d => d.Cuenta != null && d.Cuenta.TipoCuenta == "Ingreso")
                    .Sum(d => (decimal?)(d.Haber - d.Debe)) ?? 0;
                    
                var egresos = ctx.DetallesAsiento
                    .Where(d => d.Cuenta != null && d.Cuenta.TipoCuenta == "Gasto")
                    .Sum(d => (decimal?)(d.Debe - d.Haber)) ?? 0;
                    
                var balance = ingresos - egresos;
                
                if (lblValorIngresos != null) lblValorIngresos.Text = $"Bs. {ingresos:N2}";
                if (lblValorEgresos != null)  lblValorEgresos.Text  = $"Bs. {egresos:N2}";
                if (lblValorBalance != null)  lblValorBalance.Text  = $"Bs. {balance:N2}";
            }
            catch
            {
                // Ignorar error de carga en dashboard
            }
        }
    }
}
