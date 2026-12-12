using QuestPDF.Fluent;
using SistemaContable_app.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SistemaContable_app.Services
{
    public class LibroMayorReportService : ReportService
    {
        private List<LibroMayor> _libroMayor;

        public LibroMayorReportService(List<LibroMayor> libroMayor)
        {
            _libroMayor = libroMayor ?? new List<LibroMayor>();
            Title = "Reporte de Libro Mayor";
            Subtitle = $"Total: {_libroMayor.Count} cuentas";
        }

        public void GenerarReporte()
        {
            var fileName = GetReportPath("LibroMayor");

            GenerateReport(fileName, container =>
            {
                container.Column(col =>
                {
                    // Tabla de libro mayor
                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(3f);    // CuentaNombre
                            columns.RelativeColumn(2f);    // SaldoAnterior
                            columns.RelativeColumn(2f);    // TotalDebe
                            columns.RelativeColumn(2f);    // TotalHaber
                            columns.RelativeColumn(2f);    // SaldoActual
                        });

                        // Encabezado de tabla
                        table.Header(header =>
                        {
                            header.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten2).Padding(5)
                                .Text("Cuenta").Bold();
                            header.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten2).Padding(5)
                                .Text("Saldo Anterior").Bold();
                            header.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten2).Padding(5)
                                .Text("Total Debe").Bold();
                            header.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten2).Padding(5)
                                .Text("Total Haber").Bold();
                            header.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten2).Padding(5)
                                .Text("Saldo Actual").Bold();
                        });

                        // Datos de tabla
                        foreach (var item in _libroMayor)
                        {
                            table.Cell().BorderBottom(0.5f).Padding(5)
                                .Text(item.CuentaNombre ?? "");
                            table.Cell().BorderBottom(0.5f).Padding(5)
                                .Text($"${item.SaldoAnterior:N2}");
                            table.Cell().BorderBottom(0.5f).Padding(5)
                                .Text($"${item.TotalDebe:N2}");
                            table.Cell().BorderBottom(0.5f).Padding(5)
                                .Text($"${item.TotalHaber:N2}");
                            table.Cell().BorderBottom(0.5f).Padding(5)
                                .Text($"${item.SaldoActual:N2}");
                        }
                    });

                    // Resumen
                    col.Item().PaddingTop(20).Column(summary =>
                    {
                        summary.Item().Text($"Total de cuentas: {_libroMayor.Count}")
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
