using Microsoft.EntityFrameworkCore;
using SistemaContable_app.Models;
using SistemaContable_app.Services;
using System;

namespace SistemaContable_app.Data
{
    /// <summary>
    /// Contexto principal de la base de datos utilizado por Entity Framework Core.
    /// Define los DbSet y la configuración de mapeo de las entidades al esquema relacional.
    /// </summary>
    public class AppDbContext : DbContext
    {
        // Define las tablas (DbSet) que Entity Framework debe conocer.
        
        /// <summary>
        /// Tabla de Cuentas Contables.
        /// </summary>
        public DbSet<Cuenta> Cuentas { get; set; } = null!;
        
        /// <summary>
        /// Tabla de Asientos Contables (cabecera).
        /// </summary>
        public DbSet<AsientoContable> Asientos { get; set; } = null!;
        
        /// <summary>
        /// Tabla de Detalles de Asientos (líneas del debe/haber).
        /// </summary>
        public DbSet<DetalleAsiento> DetallesAsiento { get; set; } = null!;
        
        /// <summary>
        /// Tabla de Periodos Contables.
        /// </summary>
        public DbSet<Periodo> Periodos { get; set; } = null!;
        
        /// <summary>
        /// Tabla de Usuarios del Sistema.
        /// </summary>
        public DbSet<Usuario> Usuarios { get; set; } = null!;
        
        /// <summary>
        /// Tabla de Gestiones Fiscales.
        /// </summary>
        public DbSet<Gestion> Gestiones { get; set; } = null!;
        
        /// <summary>
        /// Vista del Libro Diario.
        /// </summary>
        public DbSet<LibroDiario> LibroDiario { get; set; } = null!;
        
        /// <summary>
        /// Vista del Libro Mayor.
        /// </summary>
        public DbSet<LibroMayor> LibroMayor { get; set; } = null!;
        
        /// <summary>
        /// Tabla para Balances de Apertura o saldos iniciales.
        /// </summary>
        public DbSet<BalanceApertura> BalanceApertura { get; set; } = null!;

        /// <summary>
        /// Configura el contexto para conectarse a la base de datos SQL Server,
        /// utilizando la cadena de conexión proveída por el servicio DatabaseConfig.
        /// </summary>
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var connectionString = DatabaseConfig.GetConnectionString();
                optionsBuilder.UseSqlServer(connectionString);
            }
        }

        /// <summary>
        /// Constructor por defecto del contexto.
        /// </summary>
        public AppDbContext()
        {
        }

        /// <summary>
        /// Configura el modelo (tablas, relaciones, restricciones) al momento de ser creado por primera vez.
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Mapear tablas (si no usas atributos [Table], puede hacerse aquí)
            modelBuilder.Entity<Usuario>().ToTable("Usuario");
            modelBuilder.Entity<Cuenta>().ToTable("Cuenta");

            // AsientoContable y DetalleAsiento tienen triggers habilitados en SQL Server.
            // EF Core 7+ usa OUTPUT para recuperar IDs generados, lo cual es incompatible
            // con triggers a menos que se deshabilite explícitamente con UseSqlOutputClause(false).
            modelBuilder.Entity<AsientoContable>().ToTable("AsientoContable",
                tb => tb.UseSqlOutputClause(false));
            modelBuilder.Entity<DetalleAsiento>().ToTable("DetalleAsiento",
                tb => tb.UseSqlOutputClause(false));

            modelBuilder.Entity<Periodo>().ToTable("Periodo");
            modelBuilder.Entity<Gestion>().ToTable("Gestion");
            modelBuilder.Entity<BalanceApertura>().ToTable("BalanceApertura");
            
            // Estas entidades se generan como VISTAS en la inicialización de la BD
            modelBuilder.Entity<LibroDiario>().ToView("LibroDiario");
            modelBuilder.Entity<LibroMayor>().ToView("LibroMayor");

            // Relaciones: Configuración de claves foráneas y comportamientos al eliminar

            // Relación: Un Asiento tiene un Usuario (Si se borra el usuario, el campo en asiento queda nulo)
            modelBuilder.Entity<AsientoContable>()
                .HasOne(a => a.Usuario)
                .WithMany(u => u.Asientos)
                .HasForeignKey(a => a.UsuarioId)
                .OnDelete(DeleteBehavior.SetNull);

            // Relación: Un Asiento pertenece a un Periodo (Si se borra el periodo, el campo en asiento queda nulo)
            modelBuilder.Entity<AsientoContable>()
                .HasOne(a => a.Periodo)
                .WithMany(p => p.Asientos)
                .HasForeignKey(a => a.PeriodoId)
                .OnDelete(DeleteBehavior.SetNull);

            // Relación: Un Detalle pertenece a un Asiento (Si se borra el asiento, se borran sus detalles en cascada)
            modelBuilder.Entity<DetalleAsiento>()
                .HasOne(d => d.Asiento)
                .WithMany(a => a.Detalles)
                .HasForeignKey(d => d.AsientoId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relación: Un Detalle afecta a una Cuenta (Si se borra la cuenta, el campo en el detalle queda nulo)
            modelBuilder.Entity<DetalleAsiento>()
                .HasOne(d => d.Cuenta)
                .WithMany(c => c.Detalles)
                .HasForeignKey(d => d.CuentaId)
                .OnDelete(DeleteBehavior.SetNull);

            // Relación: Un Periodo pertenece a una Gestión (Si se borra la gestión, el campo en periodo queda nulo)
            modelBuilder.Entity<Periodo>()
                .HasOne(p => p.Gestion)
                .WithMany(g => g.Periodos)
                .HasForeignKey(p => p.GestionId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}