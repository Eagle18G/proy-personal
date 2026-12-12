using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.IO;

namespace SistemaContable_app.Services
{
    /// <summary>
    /// Clase base abstracta para la generación de reportes en PDF utilizando la biblioteca QuestPDF.
    /// Define la estructura común de los reportes (encabezados, pie de página, estilo) y la lógica de guardado.
    /// </summary>
    public abstract class ReportService
    {
        /// <summary>Título principal del reporte, mostrado en el encabezado superior.</summary>
        protected string Title { get; set; } = "Reporte";
        
        /// <summary>Subtítulo opcional para contexto adicional (ej. el periodo filtrado).</summary>
        protected string Subtitle { get; set; } = "";
        
        /// <summary>Fecha y hora de generación del reporte, se imprime automáticamente.</summary>
        protected DateTime ReportDate { get; set; } = DateTime.Now;

        /// <summary>
        /// Genera un documento PDF base con encabezado estándar
        /// </summary>
        protected void GenerateReport(string fileName, Action<IContainer> content)
        {
            try
            {
                QuestPDF.Settings.License = LicenseType.Community;

                Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Margin(20);

                        page.Header().Element(header =>
                        {
                            header.Column(col =>
                            {
                                col.Item().Text(Title)
                                    .FontSize(24)
                                    .Bold();

                                if (!string.IsNullOrEmpty(Subtitle))
                                {
                                    col.Item().Text(Subtitle)
                                        .FontSize(14);
                                }

                                col.Item().Text($"Fecha: {ReportDate:dd/MM/yyyy HH:mm}")
                                    .FontSize(10);

                                col.Item().BorderBottom(1f).BorderColor("#000000");
                            });
                        });

                        page.Content().Element(content);

                        page.Footer().AlignCenter().Text("SistemaContable")
                            .FontSize(10);
                    });
                }).GeneratePdf(fileName);

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = fileName,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                throw new Exception($"Error generando reporte: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Obtiene ruta de guardado de reportes (carpeta Reportes en Documentos)
        /// </summary>
        protected string GetReportPath(string fileName)
        {
            var reportsFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "SistemaContable_Reportes"
            );

            if (!Directory.Exists(reportsFolder))
                Directory.CreateDirectory(reportsFolder);

            return Path.Combine(reportsFolder, $"{fileName}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
        }
    }
}
