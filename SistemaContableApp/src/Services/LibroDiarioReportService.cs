using QuestPDF.Fluent;
using SistemaContable_app.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SistemaContable_app.Services
{
    public class LibroDiarioReportService : ReportService
    {
        private List<LibroDiario> _libroDiario;

        public LibroDiarioReportService(List<LibroDiario> libroDiario)
        {
            _libroDiario = libroDiario ?? new List<LibroDiario>();
            Title = "Reporte de Libro Diario";
            Subtitle = $"Total: {_libroDiario.Count} registros";
        }

        public void GenerarReporte()
        {
            var fileName = GetReportPath("LibroDiario");

            GenerateReport(fileName, container =>
            {
                container.Column(col =>
                {
                    // Tabla de libro diario
                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(1.5f);  // Fecha
                            columns.RelativeColumn(1f);    // AsientoId
                            columns.RelativeColumn(3f);    // Cuenta
                            columns.RelativeColumn(4f);    // Descripcion
                            columns.RelativeColumn(1.5f);  // Debe
                            columns.RelativeColumn(1.5f);  // Haber
                        });

                        // Encabezado de tabla
                        table.Header(header =>
                        {
                            header.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten2).Padding(5)
                                .Text("Fecha").Bold();
                            header.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten2).Padding(5)
                                .Text("Asiento").Bold();
                            header.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten2).Padding(5)
                                .Text("Cuenta").Bold();
                            header.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten2).Padding(5)
                                .Text("Descripcion").Bold();
                            header.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten2).Padding(5)
                                .Text("Debe").Bold();
                            header.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten2).Padding(5)
                                .Text("Haber").Bold();
                        });

                        // Datos de tabla
                        foreach (var item in _libroDiario)
                        {
                            table.Cell().BorderBottom(0.5f).Padding(5)
                                .Text(item.Fecha.ToString("dd/MM/yyyy"));
                            table.Cell().BorderBottom(0.5f).Padding(5)
                                .Text(item.AsientoId.ToString());
                            table.Cell().BorderBottom(0.5f).Padding(5)
                                .Text(item.Cuenta ?? "");
                            table.Cell().BorderBottom(0.5f).Padding(5)
                                .Text(item.Descripcion ?? "");
                            table.Cell().BorderBottom(0.5f).Padding(5)
                                .Text($"${item.Debe:N2}");
                            table.Cell().BorderBottom(0.5f).Padding(5)
                                .Text($"${item.Haber:N2}");
                        }
                    });

                    // Resumen
                    col.Item().PaddingTop(20).Column(summary =>
                    {
                        summary.Item().Text($"Total de registros: {_libroDiario.Count}")
                            .Bold()
                            .FontSize(12);

                        decimal totalDebe = _libroDiario.Sum(d => d.Debe);
                        decimal totalHaber = _libroDiario.Sum(d => d.Haber);

                        summary.Item().Row(row =>
                        {
                            row.RelativeItem().Column(col2 =>
                            {
                                col2.Item().Text($"Total Debe: ${totalDebe:N2}").FontSize(11);
                            });

                            row.RelativeItem().Column(col2 =>
                            {
                                col2.Item().Text($"Total Haber: ${totalHaber:N2}").FontSize(11);
                            });
                        });

                        summary.Item().Text($"Generado el: {ReportDate:dd/MM/yyyy HH:mm:ss}")
                            .FontSize(10);
                    });
                });
            });
        }
    }
}
