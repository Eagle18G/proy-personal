using Microsoft.Data.SqlClient;
using System;
using System.IO;
using System.Linq;

namespace SistemaContable_app.Services
{
        /// <summary>
        /// Inicializador simple que ejecuta los scripts SQL ubicados en la carpeta `SQL` del proyecto.
        /// Mantener los scripts en archivos `.sql` permite controlar cambios de esquema sin incrustar SQL en C#.
        /// </summary>
        public static class DbInitializer
        {
                /// <summary>
                /// Ejecuta, en orden alfabético, todos los archivos `*.sql` encontrados en la carpeta `SQL`.
                /// Si no existe la carpeta, no hace nada (no lanza excepción).
                /// </summary>
                public static void InitializeDatabase(string connectionString)
                {
                        try
                        {
                                using var sqlConn = new SqlConnection(connectionString);
                                sqlConn.Open();

                                // Rutas habituales: desde bin/Debug/net*/ la carpeta del proyecto suele estar 3 niveles arriba
                                var baseDir = AppDomain.CurrentDomain.BaseDirectory ?? Directory.GetCurrentDirectory();
                                var sqlFolder = Path.Combine(baseDir, "..", "..", "..", "SQL");
                                sqlFolder = Path.GetFullPath(sqlFolder);

                                if (!Directory.Exists(sqlFolder))
                                {
                                        // Ruta alternativa: carpeta SQL junto al ejecutable
                                        sqlFolder = Path.Combine(baseDir, "SQL");
                                }

                                if (!Directory.Exists(sqlFolder))
                                {
                                        System.Diagnostics.Debug.WriteLine($"DbInitializer: carpeta SQL no encontrada ('{sqlFolder}'). Ningún script ejecutado.");
                                        return;
                                }

                                var files = Directory.GetFiles(sqlFolder, "*.sql").OrderBy(f => f, StringComparer.OrdinalIgnoreCase).ToArray();
                                foreach (var file in files)
                                {
                                        try
                                        {
                                                var sql = File.ReadAllText(file);
                                                if (string.IsNullOrWhiteSpace(sql))
                                                {
                                                        System.Diagnostics.Debug.WriteLine($"DbInitializer: archivo vacío, se omite '{Path.GetFileName(file)}'.");
                                                        continue;
                                                }

                                                using var cmd = new SqlCommand(sql, sqlConn) { CommandTimeout = 120 };
                                                cmd.ExecuteNonQuery();
                                                System.Diagnostics.Debug.WriteLine($"DbInitializer: ejecutado '{Path.GetFileName(file)}'.");
                                        }
                                        catch (Exception exFile)
                                        {
                                                System.Diagnostics.Debug.WriteLine($"DbInitializer: error ejecutando '{Path.GetFileName(file)}': {exFile.Message}");
                                        }
                                }
                        }
                        catch (Exception ex)
                        {
                                System.Diagnostics.Debug.WriteLine($"DbInitializer: error de inicialización: {ex.Message}");
                        }
                }
        }
}
