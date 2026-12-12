# Guía para Extender la Base de Datos

Esta guía detalla paso a paso cómo extender a la perfección la base de datos del **Sistema Contable**, el cual utiliza **Entity Framework Core (EF Core)** con el enfoque *Code-First* (Primero el Código).

Siguiendo esta arquitectura, cualquier cambio estructural en la base de datos (nuevas tablas, nuevas columnas, relaciones) debe hacerse **primero en el código C#** y luego reflejarse en SQL Server a través de *Migraciones*.

---

## Paso 1: Crear o Modificar el Modelo (Entidad)

Toda tabla de la base de datos tiene su contraparte como clase C# dentro de la carpeta `src/Models`.

### Para crear una nueva tabla:
1. Crea un nuevo archivo `.cs` en `src/Models` (ej: `Factura.cs`).
2. Define la clase con sus propiedades. Utiliza **Data Annotations** para definir claves primarias, nombres de columnas en la DB y tipos de datos:

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaContable_app.Models
{
    public class Factura
    {
        [Key] // Define que es la llave primaria
        [Column("id_factura")]
        public int Id { get; set; }

        [Column("numero_factura")]
        public string Numero { get; set; } = string.Empty;

        [Column("total", TypeName = "decimal(18, 2)")]
        public decimal Total { get; set; }

        // Llave Foránea (Relación con otra tabla)
        [Column("id_usuario")]
        public int? UsuarioId { get; set; }
        
        [ForeignKey("UsuarioId")]
        public virtual Usuario? Usuario { get; set; }
    }
}
```

> [!TIP]
> Si sólo necesitas agregar una nueva columna a una tabla existente, abre el archivo del modelo actual (por ejemplo, `Cuenta.cs`) y agrega la nueva propiedad con su atributo `[Column("nombre_columna")]`.

---

## Paso 2: Registrar la Entidad en el AppDbContext

Para que Entity Framework reconozca la nueva clase como una tabla, debes agregarla al archivo `src/Data/AppDbContext.cs`.

1. Abre `AppDbContext.cs`.
2. Agrega una nueva propiedad `DbSet<T>`:

```csharp
public DbSet<Factura> Facturas { get; set; } = null!;
```

---

## Paso 3: Configurar Relaciones y Detalles Específicos (Fluent API)

Si la nueva tabla tiene relaciones complejas, reglas específicas o es una Vista (`View`), debes configurarlo dentro del método `OnModelCreating` en `AppDbContext.cs`.

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    // Mapear el nombre real de la tabla en SQL Server
    modelBuilder.Entity<Factura>().ToTable("Factura");

    // Configurar comportamiento al eliminar (Foreign Keys)
    modelBuilder.Entity<Factura>()
        .HasOne(f => f.Usuario)
        .WithMany() // O `WithMany(u => u.Facturas)` si agregaste la lista en Usuario.cs
        .HasForeignKey(f => f.UsuarioId)
        .OnDelete(DeleteBehavior.SetNull); // SetNull, Cascade o Restrict
}
```

> [!IMPORTANT]
> **Manejo de Triggers:** Si tu nueva tabla tendrá *Triggers* (Disparadores) en SQL Server (como en `AsientoContable`), debes deshabilitar el `OUTPUT` de EF Core, de lo contrario dará error al guardar:
> ```csharp
> modelBuilder.Entity<Factura>().ToTable("Factura", tb => tb.UseSqlOutputClause(false));
> ```

---

## Paso 4: Generar y Aplicar la Migración

Una vez que el código C# está listo, hay que enviar estos cambios a SQL Server. 

Abre una terminal (PowerShell o CMD) en la raíz del proyecto (donde está el archivo `.csproj`) y ejecuta los siguientes comandos:

### 1. Crear la Migración
Este comando lee tus cambios en el código y genera un script de migración en la carpeta `Migrations`.
```bash
dotnet ef migrations add AgregarTablaFacturas
```
*(Cambia "AgregarTablaFacturas" por un nombre descriptivo de lo que hiciste).*

### 2. Actualizar la Base de Datos
Este comando aplica la migración generada a la base de datos SQL Server real.
```bash
dotnet ef database update
```

---

## ✅ Resumen de Buenas Prácticas

- **Nunca modifiques la base de datos directamente desde SQL Server Management Studio (SSMS).** Hazlo siempre desde el código (`Models` + `AppDbContext`) usando migraciones. De lo contrario, el código y la base de datos se desincronizarán.
- **Nombres de Columnas:** Usa `[Column("nombre_columna")]` en minúsculas y con guión bajo (snake_case) para mantener el estándar de nombres en SQL, mientras en C# mantienes PascalCase (`public int MiPropiedad`).
- **Eliminación en Cascada:** Ten cuidado al usar `DeleteBehavior.Cascade`. En sistemas contables suele ser más seguro usar `DeleteBehavior.SetNull` o validaciones por código para evitar perder historial de datos por accidente.
- **Vistas:** Si necesitas crear una Vista (View) en SQL, mapea el modelo en `AppDbContext` usando `.ToView("NombreVista")` y asegúrate de no intentar hacer `.SaveChanges()` sobre ella.
