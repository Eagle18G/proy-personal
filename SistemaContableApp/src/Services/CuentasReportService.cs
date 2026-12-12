using QuestPDF.Fluent;
using SistemaContable_app.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SistemaContable_app.Services
{
    public class CuentasReportService : ReportService
    {
        private List<Cuenta> _cuentas;

        public CuentasReportService(List<Cuenta> cuentas)
        {
            _cuentas = cuentas ?? new List<Cuenta>();
            Title = "Reporte de Cuentas";
            Subtitle = $"Total: {_cuentas.Count} cuentas";
        }

        public void GenerarReporte()
        {
            var fileName = GetReportPath("Cuentas");

            GenerateReport(fileName, container =>
            {
                container.Column(col =>
                {
                    // Tabla de cuentas
                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(1.5f);  // Código
                            columns.RelativeColumn(3f);    // Nombre
                            columns.RelativeColumn(2f);    // Tipo
                            columns.RelativeColumn(1.5f);  // Nivel
                            columns.RelativeColumn(2f);    // Tipo Movimiento
                        });

                        // Encabezado de tabla
                        table.Header(header =>
                        {
                            header.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten2).Padding(5)
                                .Text("Código").Bold();
                            header.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten2).Padding(5)
                                .Text("Nombre").Bold();
                            header.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten2).Padding(5)
                                .Text("Tipo").Bold();
                            header.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten2).Padding(5)
                                .Text("Nivel").Bold();
                            header.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten2).Padding(5)
                                .Text("Tipo Movimiento").Bold();
                        });

                        // Datos de tabla
                        foreach (var cuenta in _cuentas)
                        {
                            table.Cell().BorderBottom(0.5f).Padding(5)
                                .Text(cuenta.Codigo ?? "");
                            table.Cell().BorderBottom(0.5f).Padding(5)
                                .Text(cuenta.Nombre ?? "");
                            table.Cell().BorderBottom(0.5f).Padding(5)
                                .Text(cuenta.TipoCuenta ?? "");
                            table.Cell().BorderBottom(0.5f).Padding(5)
                                .Text(cuenta.Nivel?.ToString() ?? "");
                            table.Cell().BorderBottom(0.5f).Padding(5)
                                .Text(cuenta.TipoMovimiento ?? "");
                        }
                    });

                    // Resumen
                    col.Item().PaddingTop(20).Column(summary =>
                    {
                        summary.Item().Text($"Total de registros: {_cuentas.Count}")
                            .Bold()
                            .FontSize(12);

                        summary.Item().Text($"Generado el: {ReportDate:dd/MM/yyyy HH:mm:ss}")
                            .FontSize(10);
                    });
                });
            });
        }
    }
}
