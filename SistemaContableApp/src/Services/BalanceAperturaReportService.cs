using QuestPDF.Fluent;
using SistemaContable_app.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SistemaContable_app.Services
{
    public class BalanceAperturaReportService : ReportService
    {
        private List<BalanceApertura> _items;

        public BalanceAperturaReportService(List<BalanceApertura> items)
        {
            _items = items ?? new List<BalanceApertura>();
            Title = "Reporte Balance de Apertura";
            Subtitle = $"Total: {_items.Count} registros";
        }

        public void GenerarReporte()
        {
            var fileName = GetReportPath("BalanceApertura");

            GenerateReport(fileName, container =>
            {
                container.Column(col =>
                {
                    col.Item().Text(Title).FontSize(16).Bold();
                    col.Item().Text(Subtitle).FontSize(10);

                    col.Item().PaddingTop(10).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(1f); // CuentaId
                            columns.RelativeColumn(3f); // Cuenta Nombre / Codigo
                            columns.RelativeColumn(1.5f); // Debe
                            columns.RelativeColumn(1.5f); // Haber
                        });

                        table.Header(header =>
                        {
                            header.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten2).Padding(5).Text("Cuenta").Bold();
                            header.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten2).Padding(5).Text("Detalle").Bold();
                            header.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten2).Padding(5).Text("Debe").Bold();
                            header.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten2).Padding(5).Text("Haber").Bold();
                        });

                        foreach (var item in _items)
                        {
                            table.Cell().BorderBottom(0.5f).Padding(5)
                                .Text(item.Cuenta?.Codigo ?? item.CuentaId?.ToString() ?? "");
                            table.Cell().BorderBottom(0.5f).Padding(5)
                                .Text(item.Cuenta?.Nombre ?? "");
                            table.Cell().BorderBottom(0.5f).Padding(5)
                                .Text($"${item.Debe:GetDecimalFormat()}");
                            table.Cell().BorderBottom(0.5f).Padding(5)
                                .Text($"${item.Haber:GetDecimalFormat()}");
                        }
                    });

                    // Totales
                    col.Item().PaddingTop(15).Row(row =>
                    {
                        var totalDebe = _items.Sum(x => x.Debe ?? 0m);
                        var totalHaber = _items.Sum(x => x.Haber ?? 0m);

                        row.RelativeItem().Column(c2 =>
                        {
                            c2.Item().Text($"Total Debe: ${totalDebe:N2}").FontSize(11);
                        });

                        row.RelativeItem().Column(c2 =>
                        {
                            c2.Item().Text($"Total Haber: ${totalHaber:N2}").FontSize(11);
                        });
                    });

                    col.Item().PaddingTop(10).Text($"Generado el: {ReportDate:dd/MM/yyyy HH:mm:ss}").FontSize(9);
                });
            });
        }
    }

    internal static class DecimalHelpers
    {
        public static string GetDecimalFormat(this BalanceApertura _)
        {
            return "N2";  
        
        }
    }
}
