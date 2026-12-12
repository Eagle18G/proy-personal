# 🛡️ Guía de Defensa: Sistema Contable App

Esta guía está diseñada para ayudarte a preparar la defensa de tu proyecto. Contiene los puntos clave que debes dominar, la arquitectura del sistema, y una lista de posibles preguntas que los evaluadores podrían hacerte.

---

## 1. Resumen Ejecutivo del Proyecto
**¿Qué es?** 
Es una aplicación de escritorio diseñada para la gestión contable de una empresa o entidad. Permite el registro de operaciones financieras y la generación de reportes clave.

**¿Qué problema resuelve?**
Automatiza y organiza el ciclo contable (Cuentas, Asientos, Libro Diario, Libro Mayor), reduciendo errores manuales, garantizando la integridad de los datos financieros y facilitando el cierre de periodos.

---

## 2. Tecnologías y Arquitectura

Debes estar preparado para justificar **por qué** elegiste estas tecnologías:

- **Lenguaje:** C# con .NET 9.0 o superior. *(Justificación: Es robusto, fuertemente tipado, ideal para aplicaciones empresariales y cuenta con excelente soporte).*
- **Interfaz de Usuario:** Windows Forms (WinForms). *(Justificación: Permite un desarrollo rápido de interfaces de escritorio nativas en Windows, ideal para sistemas internos de gestión).*
- **Acceso a Datos (ORM):** Entity Framework Core. *(Justificación: Permite mapear objetos C# directamente a tablas de base de datos, agiliza el desarrollo, previene inyección SQL y facilita el mantenimiento a través de Migraciones).*
- **Base de Datos:** SQL Server. *(Justificación: Es un motor relacional potente, seguro y transaccional, vital para la consistencia en sistemas financieros).*

### Patrón de Diseño / Arquitectura
El proyecto sigue una arquitectura **en capas lógicas** (Separación de responsabilidades):
1. **Capa de Presentación (`src/Forms` y `src/Core`):** Formularios interactivos y la interfaz gráfica.
2. **Capa de Lógica de Negocio (`src/Services`):** Contiene las reglas del negocio, generación de reportes y manejo de sesiones.
3. **Capa de Acceso a Datos (`src/Data` y `src/Models`):** Definición de entidades y contexto de Entity Framework (`AppDbContext`).

---

## 3. Puntos Fuertes para Destacar en la Defensa

Si te piden que muestres lo mejor de tu proyecto, destaca estos elementos técnicos:

> [!TIP]
> **1. Seguridad en la Cadena de Conexión:** 
> Destaca que no tienes contraseñas "hardcodeadas" en el código. El sistema usa autenticación de Windows por defecto y permite leer la configuración desde un archivo `appsettings.json` (ignorado en git) o variables de entorno. Esto es una excelente práctica de seguridad.

> [!NOTE]
> **2. Entity Framework Migrations & SQL Manual:** 
> El proyecto usa `Migrations` de EF Core para crear el esquema, pero también integra scripts SQL (`Database/SQL/`) para Vistas, Triggers y Procedimientos Almacenados, demostrando dominio tanto de ORMs modernos como de SQL puro.

> [!IMPORTANT]
> **3. Arquitectura Limpia (Formularios Genéricos):**
> Menciona el uso de `BaseCrudForm.cs` y `EntityEditorForm.cs`. Esto demuestra que aplicaste principios de reutilización de código (DRY - Don't Repeat Yourself) y herencia orientada a objetos para estandarizar las pantallas de CRUD (Crear, Leer, Actualizar, Borrar).

---

## 4. Módulos Principales (El Flujo del Sistema)

Explica el sistema como un flujo lógico:
1. **Configuración Inicial:** Se definen las **Cuentas** contables y los **Periodos** fiscales o **Gestiones**.
2. **Operación Diaria:** Registro de transacciones en **Asientos Contables** y sus respectivos **Detalles de Asiento** (Debe/Haber).
3. **Procesamiento:** Generación automática del **Libro Diario** y **Libro Mayor**.
4. **Reportes:** Visualización e impresión de balances a través de los servicios (`ReportService`).

---

## 5. Preguntas Frecuentes del Jurado y Respuestas

**P: ¿Por qué usaste Entity Framework Core en lugar de ADO.NET clásico?**
**R:** *Para aumentar la productividad y seguridad. EF Core mapea las tablas a objetos directamente, me permite usar LINQ para las consultas evitando escribir SQL manual propenso a errores, y facilita la actualización de la base de datos mediante migraciones.*

**P: ¿Cómo garantizas que en un asiento contable el "Debe" y el "Haber" cuadren?**
**R:** *Se maneja mediante validaciones en la capa de interfaz de usuario y lógica de negocio antes de guardar los datos a través del `AppDbContext`. Si los totales no coinciden, el sistema no permite persistir el asiento contable.*

**P: ¿Qué pasa si el servidor de base de datos cambia de IP o requiere contraseña?**
**R:** *El sistema es flexible. Implementé la clase `DatabaseConfig.cs` que permite leer la cadena de conexión desde un archivo externo (`appsettings.json`) o variables de entorno. Así no hay que recompilar la aplicación para cambiar de base de datos.*

**P: ¿Para qué sirven los archivos en la carpeta `Migrations/`?**
**R:** *Son archivos generados automáticamente por Entity Framework que guardan un historial de los cambios en la estructura de la base de datos (creación de tablas, nuevas columnas). Permiten sincronizar el código C# con el esquema de SQL Server de forma controlada.*

**P: ¿Cómo manejas la concurrencia o los errores al guardar un Asiento complejo con múltiples detalles?**
**R:** *Al usar Entity Framework (`AppDbContext.SaveChanges()`), las operaciones de inserción de un Asiento y sus Detalles se envuelven automáticamente en una transacción de base de datos. Si un detalle falla, se hace un "rollback" y no se guarda nada a medias, garantizando la consistencia.*

---

## 6. Recomendaciones para la Presentación

1. **Haz una demostración en vivo (Live Demo) preparada:** Crea usuarios, cuentas y al menos un asiento contable completo antes de la defensa para mostrar datos reales.
2. **Muestra el código de `AppDbContext.cs`:** Los evaluadores técnicos siempre quieren ver cómo configuraste la base de datos.
3. **Muestra la herencia en formularios:** Abre `BaseCrudForm.cs` para demostrar cómo aplicaste Programación Orientada a Objetos para no repetir código en las vistas.
4. **Mantén la calma:** Si el sistema falla durante la demo (efecto demo), abre Visual Studio en modo Debug y muestra cómo sabes leer la Excepción para encontrar el error. Eso demuestra más conocimiento que un sistema perfecto.
