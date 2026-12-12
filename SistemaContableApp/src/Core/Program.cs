using System;
using SistemaContable_app.Data;
using System.Windows.Forms;
using SistemaContable_app.Services;

namespace SistemaContable_app
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Ejecutar inicializador de Base de Datos una sola vez al arrancar
            try
            {
                var connectionString = DatabaseConfig.GetConnectionString();
                SistemaContable_app.Services.DbInitializer.InitializeDatabase(connectionString);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] DB Initializer failed: {ex.Message}");
            }

            // Modo de prueba: si está definida la variable de entorno TEST_INSERT=1,
            // intentamos insertar un usuario de prueba y salimos mostrando el resultado.
            try
            {
                if (Environment.GetEnvironmentVariable("TEST_INSERT") == "1")
                {
                    Console.WriteLine("Running TEST_INSERT...");
                    try
                    {
                        using var ctx = new AppDbContext();
                        var u = new Models.Usuario
                        {
                            Nombre = "test_auto",
                            Clave = "test",
                            Email = "test_auto@example.com",
                            Activo = true
                        };
                        ctx.Usuarios.Add(u);
                        ctx.SaveChanges();
                        Console.WriteLine("INSERT_OK: Usuario creado con Id=" + u.Id);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("INSERT_ERR: " + ex.ToString());
                    }
                    return;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("TEST MODE ERROR: " + ex.ToString());
            }

            // Le decimos a la aplicación que inicie con nuestro formulario de login
            Application.Run(new frmLogin());
        }


    }
}