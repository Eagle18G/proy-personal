using QuestPDF.Fluent;
using SistemaContable_app.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SistemaContable_app.Services
{
    public class AsientosReportService : ReportService
    {
        private List<AsientoContable> _asientos;

        public AsientosReportService(List<AsientoContable> asientos)
        {
            _asientos = asientos ?? new List<AsientoContable>();
            Title = "Reporte de Asientos Contables";
            Subtitle = $"Total: {_asientos.Count} asientos";
        }

        public void GenerarReporte()
        {
            var fileName = GetReportPath("Asientos");

            GenerateReport(fileName, container =>
            {
                container.Column(col =>
                {
                    // Tabla de asientos
                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(1f);    // No. Asiento
                            columns.RelativeColumn(1.5f);  // Fecha
                            columns.RelativeColumn(3f);    // Descripción
                            columns.RelativeColumn(2f);    // Usuario
                            columns.RelativeColumn(1.5f);  // Período
                        });

                        // Encabezado de tabla
                        table.Header(header =>
                        {
                            header.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten2).Padding(5)
                                .Text("No. Asiento").Bold();
                            header.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten2).Padding(5)
                                .Text("Fecha").Bold();
                            header.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten2).Padding(5)
                                .Text("Descripción").Bold();
                            header.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten2).Padding(5)
                                .Text("Usuario").Bold();
                            header.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten2).Padding(5)
                                .Text("Período").Bold();
                        });

                        // Datos de tabla
                        foreach (var asiento in _asientos)
                        {
                            // Encabezado del asiento
                            table.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten4).Padding(5)
                                .Text(asiento.Id.ToString());
                            table.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten4).Padding(5)
                                .Text(asiento.Fecha?.ToString("dd/MM/yyyy") ?? "");
                            table.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten4).Padding(5)
                                .Text(asiento.Descripcion ?? "").Bold();
                            table.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten4).Padding(5)
                                .Text(asiento.Usuario?.Nombre ?? "");
                            table.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten4).Padding(5)
                                .Text($"{asiento.Periodo?.FechaInicio.Year ?? 0}");

                            // Detalles del asiento (si existen)
                            if (asiento.Detalles != null && asiento.Detalles.Any())
                            {
                                foreach (var detalle in asiento.Detalles)
                                {
                                    table.Cell().PaddingLeft(20).PaddingVertical(2).Text(""); // Columna ID vacía
                                    table.Cell().PaddingVertical(2).Text(""); // Columna Fecha vacía
                                    table.Cell().PaddingVertical(2).Text(detalle.Cuenta?.Nombre ?? $"Cuenta #{detalle.CuentaId}");
                                    table.Cell().AlignRight().PaddingVertical(2).Text(detalle.Debe > 0 ? $"{detalle.Debe:N2}" : "");
                                    table.Cell().AlignRight().PaddingVertical(2).Text(detalle.Haber > 0 ? $"{detalle.Haber:N2}" : "");
                                }
                            }
                        }
                    });

                    // Resumen
                    col.Item().PaddingTop(20).Column(summary =>
                    {
                        summary.Item().Text($"Total de asientos: {_asientos.Count}")
                            .Bold()
                            .FontSize(12);

                        decimal totalDebe = 0;
                        decimal totalHaber = 0;

                        foreach (var asiento in _asientos)
                        {
                            if (asiento.Detalles != null)
                            {
                                totalDebe += asiento.Detalles.Where(d => d.Debe.HasValue).Sum(d => d.Debe ?? 0);
                                totalHaber += asiento.Detalles.Where(d => d.Haber.HasValue).Sum(d => d.Haber ?? 0);
                            }
                        }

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
