using System;
using SistemaContable_app.Data;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using SistemaContable_app.Models;
using SistemaContable_app.Services;

namespace SistemaContable_app.Forms
{
    /// <summary>
    /// Formulario para la generación e impresión de Reportes.
    /// Permite seleccionar qué reporte generar (Libro Diario, Mayor, Balance, etc.) y establece los parámetros de filtrado.
    /// </summary>
    public partial class frmReportes : Form
    {
        public frmReportes()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.Text = "Reportes";
            this.Size = new System.Drawing.Size(400, 450);
            this.StartPosition = FormStartPosition.CenterScreen;

            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };

            var lblTitulo = new Label
            {
                Text = "Selecciona un reporte",
                Font = new System.Drawing.Font("Arial", 14, System.Drawing.FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 40
            };

            var btnCuentas = new Button
            {
                Text = "Reporte de Cuentas",
                Width = 150,
                Height = 40,
                Top = 60,
                Left = 20
            };
            btnCuentas.Click += BtnCuentas_Click;

            var btnAsientos = new Button
            {
                Text = "Reporte de Asientos",
                Width = 150,
                Height = 40,
                Top = 120,
                Left = 20
            };
            btnAsientos.Click += BtnAsientos_Click;

            var btnLibroDiario = new Button
            {
                Text = "Reporte de Libro Diario",
                Width = 150,
                Height = 40,
                Top = 180,
                Left = 20
            };
            btnLibroDiario.Click += BtnLibroDiario_Click;

            var btnLibroMayor = new Button
            {
                Text = "Reporte de Libro Mayor",
                Width = 150,
                Height = 40,
                Top = 240,
                Left = 20
            };
            btnLibroMayor.Click += BtnLibroMayor_Click;

            var btnSalir = new Button
            {
                Text = "Cerrar",
                Width = 150,
                Height = 40,
                Top = 300,
                Left = 20
            };
            btnSalir.Click += (s, e) => this.Close();

            panel.Controls.Add(lblTitulo);
            panel.Controls.Add(btnCuentas);
            panel.Controls.Add(btnAsientos);
            panel.Controls.Add(btnLibroDiario);
            panel.Controls.Add(btnLibroMayor);
            panel.Controls.Add(btnSalir);

            this.Controls.Add(panel);
        }

        private async void BtnCuentas_Click(object? sender, EventArgs e)
        {
            var btn = sender as Button;
            if (btn != null) btn.Enabled = false;
            try
            {
                using (var ctx = new AppDbContext())
                {
                    var cuentas = await ctx.Cuentas.AsNoTracking().ToListAsync();
                    if (cuentas.Count == 0)
                    {
                        MessageBox.Show("No hay cuentas para mostrar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    var reportService = new CuentasReportService(cuentas);
                    await System.Threading.Tasks.Task.Run(() => reportService.GenerarReporte());
                    MessageBox.Show("Reporte generado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (btn != null) btn.Enabled = true;
            }
        }

        private async void BtnAsientos_Click(object? sender, EventArgs e)
        {
            var btn = sender as Button;
            if (btn != null) btn.Enabled = false;
            try
            {
                using (var ctx = new AppDbContext())
                {
                    var asientos = await ctx.Asientos.Include(a => a.Detalles).Include(a => a.Usuario).Include(a => a.Periodo).AsNoTracking().ToListAsync();
                    if (asientos.Count == 0)
                    {
                        MessageBox.Show("No hay asientos para mostrar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    var reportService = new AsientosReportService(asientos);
                    await System.Threading.Tasks.Task.Run(() => reportService.GenerarReporte());
                    MessageBox.Show("Reporte generado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (btn != null) btn.Enabled = true;
            }
        }

        private async void BtnLibroDiario_Click(object? sender, EventArgs e)
        {
            var btn = sender as Button;
            if (btn != null) btn.Enabled = false;
            try
            {
                using var context = new AppDbContext();
                var libroDiario = await context.DetallesAsiento
                    .AsNoTracking()
                    .Include(d => d.Asiento)
                    .Include(d => d.Cuenta)
                    .Where(d => d.Asiento != null && d.Cuenta != null)
                    .Select(d => new LibroDiario
                    {
                        Fecha = d.Asiento!.Fecha.GetValueOrDefault(),
                        AsientoId = d.AsientoId.GetValueOrDefault(),
                        Cuenta = d.Cuenta!.Nombre,
                        Descripcion = d.Asiento.Descripcion,
                        Debe = d.Debe.GetValueOrDefault(),
                        Haber = d.Haber.GetValueOrDefault()
                    })
                    .ToListAsync();

                if (libroDiario.Count == 0)
                {
                    MessageBox.Show("No hay datos en el Libro Diario para mostrar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var reportService = new LibroDiarioReportService(libroDiario);
                await System.Threading.Tasks.Task.Run(() => reportService.GenerarReporte());
                MessageBox.Show("Reporte de Libro Diario generado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}\n\n{ex.InnerException?.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (btn != null) btn.Enabled = true;
            }
        }

        private async void BtnLibroMayor_Click(object? sender, EventArgs e)
        {
            var btn = sender as Button;
            if (btn != null) btn.Enabled = false;
            try
            {
                using var context = new AppDbContext();
                var libroMayor = await context.DetallesAsiento
                    .AsNoTracking()
                    .Include(d => d.Cuenta)
                    .Where(d => d.Cuenta != null)
                    .GroupBy(d => d.Cuenta!.Nombre)
                    .Select(g => new LibroMayor
                    {
                        CuentaNombre = g.Key,
                        TotalDebe = g.Sum(d => d.Debe.GetValueOrDefault()),
                        TotalHaber = g.Sum(d => d.Haber.GetValueOrDefault()),
                        SaldoActual = g.Sum(d => d.Debe.GetValueOrDefault()) - g.Sum(d => d.Haber.GetValueOrDefault())
                    })
                    .ToListAsync();

                if (libroMayor.Count == 0)
                {
                    MessageBox.Show("No hay datos en el Libro Mayor para mostrar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var reportService = new LibroMayorReportService(libroMayor);
                await System.Threading.Tasks.Task.Run(() => reportService.GenerarReporte());
                MessageBox.Show("Reporte de Libro Mayor generado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}\n\n{ex.InnerException?.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (btn != null) btn.Enabled = true;
            }
        }

        private System.ComponentModel.IContainer? components;
    }
}