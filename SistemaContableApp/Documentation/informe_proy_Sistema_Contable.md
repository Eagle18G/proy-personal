# INFORME TÉCNICO INTEGRAL DEL PROYECTO: SISTEMA CONTABLE (SistemaContable_App)

**Nombre del Documento:** `informe proy Sistema Contable`  
**Fecha de Emisión:** Septiembre 2026  
**Tecnología Base:** .NET 9.0 (C#) | Windows Forms | Entity Framework Core 9 | Microsoft SQL Server | QuestPDF  
**Estado:** Producción / Operativo  

---

## 1. RESUMEN EJECUTIVO Y FICHA TÉCNICA

El proyecto **SistemaContable_App** es una solución integral de software de escritorio diseñada bajo los principios normativos de la contabilidad financiera moderna y la **Partida Doble**. Permite gestionar con precisión el ciclo contable completo de una organización, abarcando desde la configuración de gestiones fiscales y periodos, la administración de un plan de cuentas jerárquico, el registro y validación en tiempo real de asientos contables con sus respectivas líneas de detalle, hasta la emisión automática de reportes financieros oficiales (Libro Diario, Libro Mayor, Balances) en formato PDF de alta calidad.

```mermaid
graph TD
    UI[Capa de Presentación / Frontend\nWindows Forms + ThemeHelper]
    BL[Capa de Negocio y Servicios / Backend\nValidators + Report Services + SessionManager]
    ORM[Capa de Acceso a Datos\nEntity Framework Core 9 - AppDbContext]
    DB[(Base de Datos Relacional\nSQL Server - SistemaContableDB)]

    UI <--> BL
    BL <--> ORM
    ORM <--> DB
```

### Ficha Técnica del Proyecto
| Parámetro | Especificación |
| :--- | :--- |
| **Arquitectura de Software** | Arquitectura en 3 Capas (Presentación, Lógica de Negocio/Servicios, Datos) |
| **Lenguaje de Programación** | C# 13.0 / .NET 9.0 (`net9.0-windows`) |
| **Entorno Gráfico (Frontend)** | Windows Forms (WinForms) con sistema personalizado de temas oscuros/modernos (`ThemeHelper`) |
| **ORM / Acceso a Datos** | Entity Framework Core 9.0 (Code-First / Reverse DbContext con mapeo a Vistas y Triggers) |
| **Motor de Base de Datos** | Microsoft SQL Server 2019/2022 (Transact-SQL) |
| **Generador de Reportes** | QuestPDF v2024.12.0 (Vectorial, exportación a PDF) |
| **Autenticación y Seguridad** | Windows Authentication por defecto / Variables de entorno (`DB_CONNECTION`) |

---

## 2. ARQUITECTURA COMPLETA DE BASE DE DATOS (`SistemaContableDB`)

La base de datos relacional `SistemaContableDB` implementa un diseño relacional normalizado (3FN) con salvaguardas estrictas a nivel de motor (Constraints, Triggers y Stored Procedures) para garantizar que jamás se vulnere la integridad contable ni se alteren periodos cerrados.

```mermaid
erDiagram
    Gestion ||--o{ Periodo : "contiene (1:N)"
    Gestion ||--o{ AsientoContable : "agrupa"
    Periodo ||--o{ AsientoContable : "registra (1:N)"
    Usuario ||--o{ AsientoContable : "elabora (1:N)"
    AsientoContable ||--|{ DetalleAsiento : "posee (1:N)"
    Cuenta ||--o{ DetalleAsiento : "afecta (1:N)"
    Cuenta ||--o{ Cuenta : "cuenta padre (recursivo)"

    Gestion {
        int id_gestion PK
        int anio
        smalldatetime fecha_inicio
        smalldatetime fecha_cierre
        bit cerrado
    }

    Periodo {
        int id_periodo PK
        varchar nombre
        smalldatetime fecha_inicio
        smalldatetime fecha_cierre
        bit cerrado
        int id_gestion FK
    }

    Usuario {
        int id_usuario PK
        varchar nombre
        varchar email
        varchar clave
        bit activo
    }

    Cuenta {
        int id_cuenta PK
        varchar codigo_cuenta
        varchar nombre_cuenta
        varchar tipo
        varchar tipoMovimiento
        int Nivel
        int id_cuenta_padre FK
    }

    AsientoContable {
        int id_asiento PK
        smalldatetime fecha
        varchar descripcion
        varchar Estado_A
        varchar TipoAsiento
        money Monto
        int id_periodo FK
        int id_usuario FK
    }

    DetalleAsiento {
        int id_detalle PK
        money debe
        money haber
        int id_asiento FK
        int id_cuenta FK
    }
```

---

### 2.1. Catálogo de Tablas y Atributos

#### A. Tabla `Gestion` (Años Fiscales)
Define el marco temporal anual de la contabilidad.
- `id_gestion` (`INT`, PK, IDENTITY): Identificador único de la gestión.
- `anio` (`INT`, NOT NULL): Año fiscal (ej. 2025, 2026).
- `fecha_inicio` (`SMALLDATETIME`, NOT NULL): Fecha de apertura del año.
- `fecha_cierre` (`SMALLDATETIME`, NULL): Fecha de clausura del año.
- `cerrado` (`BIT`, NOT NULL): `0` = Abierta para operaciones, `1` = Clausurada y bloqueada.

#### B. Tabla `Periodo` (Meses / Ciclos Operativos)
Subdivisiones operativas mensuales de una gestión.
- `id_periodo` (`INT`, PK, IDENTITY): Identificador único del periodo.
- `nombre` (`VARCHAR(100)`, NULL): Nombre descriptivo (ej. "Enero 2026").
- `fecha_inicio` (`SMALLDATETIME`, NOT NULL): Fecha inicial del mes.
- `fecha_cierre` (`SMALLDATETIME`, NOT NULL): Fecha final del mes.
- `cerrado` (`BIT`, NOT NULL): `0` = Habilitado, `1` = Cerrado (inmutable).
- `id_gestion` (`INT`, FK, NOT NULL): Referencia a la tabla `Gestion`.

#### C. Tabla `Cuenta` (Plan de Cuentas Jerárquico)
Estructura de árbol que clasifica los elementos contables.
- `id_cuenta` (`INT`, PK, IDENTITY): Identificador numérico de la cuenta.
- `codigo_cuenta` (`VARCHAR(50)`, NOT NULL): Código contable formateado (ej. `1.1.01.001`).
- `nombre_cuenta` (`VARCHAR(100)`, NOT NULL): Denominación de la cuenta (ej. "Caja General").
- `tipo` (`VARCHAR(20)`, NULL): `Activo`, `Pasivo`, `Patrimonio`, `Ingreso`, `Gasto`.
- `tipoMovimiento` (`VARCHAR(20)`, NULL): `Deudor` o `Acreedor`.
- `Nivel` (`INT`, NULL): Nivel de profundidad en el árbol contable (1 = Grupo, 2 = Rubro, 3 = Cuenta, 4 = Subcuenta).
- `id_cuenta_padre` (`INT`, FK, NULL): Relación reflexiva para cuentas agrupadoras.

#### D. Tabla `AsientoContable` (Cabecera de Comprobantes)
Representa el comprobante contable físico o digital.
- `id_asiento` (`INT`, PK, IDENTITY): Correlativo del comprobante.
- `fecha` (`SMALLDATETIME`, NOT NULL): Fecha de emisión.
- `descripcion` (`VARCHAR(255)`, NULL): Glosa explicativa de la transacción.
- `Estado_A` (`VARCHAR(20)`, NOT NULL): Estado (`ABIERTO`, `CERRADO`, `ANULADO`).
- `TipoAsiento` (`VARCHAR(20)`, NOT NULL): Clasificación (`Apertura`, `Ingreso`, `Egreso`, `Diario`, `Ajuste`, `Cierre`).
- `Monto` (`MONEY`, NOT NULL): Total general sumado del comprobante.
- `id_periodo` (`INT`, FK, NULL): Periodo contable al que pertenece.
- `id_usuario` (`INT`, FK, NULL): Usuario que registró la transacción.

#### E. Tabla `DetalleAsiento` (Cuerpo / Partidas Contables)
Filas que contienen los débitos y créditos individuales.
- `id_detalle` (`INT`, PK, IDENTITY): Identificador de la partida.
- `debe` (`MONEY`, NOT NULL): Importe cargado al Debe.
- `haber` (`MONEY`, NOT NULL): Importe abonado al Haber.
- `id_asiento` (`INT`, FK, NOT NULL): Asiento padre al que pertenece (Eliminación en Cascada).
- `id_cuenta` (`INT`, FK, NULL): Cuenta contable afectada.

#### F. Tabla `Usuario` (Seguridad y Trazabilidad)
- `id_usuario` (`INT`, PK, IDENTITY): Identificador de usuario.
- `nombre` (`VARCHAR(100)`, NOT NULL): Nombre de usuario / Login.
- `email` (`VARCHAR(100)`, NOT NULL): Correo electrónico corporativo.
- `clave` (`VARCHAR(100)`, NOT NULL): Contraseña de acceso.
- `activo` (`BIT`, NOT NULL): Indicador de habilitación en el sistema.

---

### 2.2. Lógica Programada en SQL: Procedimientos Almacenados (Stored Procedures)

1. **`sp_InsertarAsiento`**:
   - Inicializa un asiento contable en estado `ABIERTO` con `Monto = 0` y devuelve el `@id_generado` vía parámetro `OUTPUT`.
2. **`sp_InsertarDetalleAsiento`**:
   - Inserta una partida al Debe o al Haber. Valida previamente que el asiento se encuentre en estado `ABIERTO`, denegando inserciones en asientos cerrados o anulados.
3. **`sp_CerrarAsiento`**:
   - **Garante de la Partida Doble**: Calcula `SUM(debe)` y `SUM(haber)`. Si existe discrepancia, emite un error severo (`RAISERROR`) y revierte la operación. Si cuadra exactamente, cambia el estado a `CERRADO`.

---

### 2.3. Desencadenadores Automáticos (Triggers)

1. **`trg_ActualizarMontoAsiento`** (En tabla `DetalleAsiento`):
   - Se dispara tras cada `INSERT`, `UPDATE` o `DELETE`. Recalcula automáticamente la sumatoria total de los débitos y actualiza el campo `Monto` en la cabecera `AsientoContable`, manteniendo los totales sincronizados.
2. **`trg_ProtegerPeriodoCerrado`** (En tabla `AsientoContable`):
   - Candado de seguridad legal: Inspecciona si el periodo contable asociado al asiento tiene `cerrado = 1`. Si el periodo está cerrado, ejecuta inmediatamente un `ROLLBACK TRANSACTION`, impidiendo cualquier alteración a la historia contable.

---

### 2.4. Vistas SQL de Alto Rendimiento

- **`vw_LibroDiario`**: Consolida y aplana cabeceras y detalles en un único flujo cronológico, incluyendo nombres de cuentas, usuarios y periodos, filtrando comprobantes anulados.
- **`vw_LibroMayor`**: Agrupa y totaliza débitos, créditos y saldos acumulados por cada cuenta contable para un periodo o rango determinado.

---

### 2.5. Índices de Optimización (Performance)
- `IX_Cuenta_Codigo`: Búsqueda instantánea por código contable.
- `IX_Cuenta_Nombre`: Búsqueda por autocompletado de texto.
- `IX_Asiento_Fecha_Periodo`: Índice compuesto (`id_periodo`, `fecha`) para generación ultrarrápida de reportes mensuales.

---

## 3. ARQUITECTURA DEL BACKEND Y CAPA DE NEGOCIO (C# / .NET 9)

El backend de la aplicación se encuentra en el espacio de nombres `SistemaContable_app` y está modularizado en `Core`, `Data`, `Models` y `Services`.

```mermaid
graph LR
    subgraph Services
        BV[BusinessValidator]
        AV[AccountingValidator]
        DV[DataValidator]
        PV[PrerequisiteValidator]
        RS[ReportService / QuestPDF]
        SM[SessionManager]
        DBConfig[DatabaseConfig]
    end

    subgraph Data
        DbContext[AppDbContext]
    end

    subgraph Models
        M1[AsientoContable]
        M2[DetalleAsiento]
        M3[Cuenta]
        M4[Gestion & Periodo]
        M5[Usuario]
    end

    Services --> DbContext
    DbContext --> Models
```

### 3.1. Acceso a Datos y Mapeo ORM (`AppDbContext.cs`)
- **Compatibilidad con Triggers**: Se configuró `tb.UseSqlOutputClause(false)` en `AsientoContable` y `DetalleAsiento`, permitiendo que Entity Framework Core 9 funcione armónicamente con los triggers nativos de SQL Server sin colisiones con la cláusula `OUTPUT`.
- **Integridad Referencial Declarativa**:
  - `DetalleAsiento -> AsientoContable`: `OnDelete(DeleteBehavior.Cascade)`.
  - `DetalleAsiento -> Cuenta`: `OnDelete(DeleteBehavior.SetNull)`.
  - `AsientoContable -> Periodo`: `OnDelete(DeleteBehavior.SetNull)`.
  - `Periodo -> Gestion`: `OnDelete(DeleteBehavior.SetNull)`.

### 3.2. Motor de Validaciones Multinivel
Para evitar errores de usuario antes de tocar la base de datos, el backend cuenta con un conjunto de validadores desacoplados:

1. **`BusinessValidator.cs`**: Reglas de negocio avanzadas, coherencia de periodos frente a gestiones y validación de estados de comprobantes.
2. **`AccountingValidator.cs`**: Regla de oro de partida doble en memoria (`Debe == Haber`), evitando llamadas infructuosas a la base de datos.
3. **`DataValidator.cs`**: Integridad sintáctica de formularios, rangos numéricos, emails válidos y obligatoriedad de campos.
4. **`PrerequisiteValidator.cs`**: Verifica que existan cuentas y periodos abiertos antes de permitir la creación de asientos contables.
5. **`SmartValidationDialog.cs`**: Diálogo enriquecido de interfaz gráfica que notifica al usuario advertencias o errores con explicaciones amigables.

### 3.3. Servicios de Reportes Financieros en PDF (`QuestPDF`)
La aplicación implementa una suite especializada de generación de documentos en PDF con diseño corporativo:
- **`LibroDiarioReportService.cs`**: Genera el formato legal del Libro Diario con cabecera de folio, columnas de Cuenta, Glosa, Debe, Haber y sumas iguales al pie de página.
- **`LibroMayorReportService.cs`**: Emite el extracto de movimientos por cuenta con cálculo dinámico de saldo deudor/acreedor.
- **`AsientosReportService.cs`**: Ficha individual de comprobante de diario para firma y archivo físico.
- **`CuentasReportService.cs`**: Catálogo general y plan de cuentas ordenado jerárquicamente.
- **`BalanceAperturaReportService.cs`**: Estado de situación inicial de la empresa.

---

## 4. FRONTEND Y CAPA DE PRESENTACIÓN (WINDOWS FORMS)

La capa de usuario está construida sobre Windows Forms (.NET 9), enriquecida con un sistema de diseño moderno con paleta oscura profesional (`ThemeHelper`).

```mermaid
graph TD
    Login[frmLogin] --> Main[frmMain - Dashboard Principal]
    Main --> FrmCuentas[frmCuenta - Plan de Cuentas]
    Main --> FrmGestion[frmGestion - Gestiones Fiscales]
    Main --> FrmPeriodo[frmPeriodo - Períodos Mensuales]
    Main --> FrmAsientos[frmAsientoContable - Asientos]
    FrmAsientos --> FrmDetalle[frmDetalleAsiento - Líneas Debe/Haber]
    Main --> FrmDiario[frmLibroDiario - Libro Diario]
    Main --> FrmUsuarios[frmUsuario - Gestión de Usuarios]
    Main --> FrmReportes[frmReportes - Centro de Reportes PDF]
```

### 4.1. Sistema de Temas y Experiencia Visual (`ThemeHelper.cs`)
- **Paleta de Colores**:
  - Fondo Principal / Menú Lateral: Dark Navy (`#111827` / `#1F2937`)
  - Acentos y Acciones Primarias: Royal Blue / Indigo (`#2563EB` / `#3B82F6`)
  - Éxito / Estado Abierto: Emerald Green (`#10B981`)
  - Peligro / Estado Cerrado / Botones de Eliminación: Crimson Red (`#EF4444`)
  - Tablas (DataGrids): Estilo cebra con cabeceras oscuras y selección suave.
- **Componentes Base**: `BaseCrudForm` y `EntityEditorForm` proporcionan una experiencia estandarizada en todos los formularios para crear, editar, eliminar, buscar y refrescar información sin duplicación de código.

### 4.2. Detalle de Pantallas Principales

1. **`frmLogin` (Control de Acceso)**:
   - Validación de credenciales contra la tabla `Usuario`.
   - Control de cuentas inactivas y guardado de sesión activa en `SessionManager`.
2. **`frmMain` (Dashboard y Navegación Principal)**:
   - Menú lateral moderno con iconos y acceso rápido a módulos.
   - Indicador en tiempo real del usuario en sesión y estado del sistema.
3. **`frmCuenta` (Catálogo Contable)**:
   - Visualización del plan de cuentas en cuadrícula y selector de cuentas agrupadoras.
4. **`frmGestion` y `frmPeriodo` (Tiempo Contable)**:
   - Control de fechas, creación de periodos mensuales y botones de acción rápida para **Abrir / Cerrar Periodos**.
5. **`frmAsientoContable` y `frmDetalleAsiento` (Módulo Transaccional)**:
   - Grilla interactiva para añadir cuentas al Debe y al Haber.
   - Cálculo dinámico en vivo de totales `Total Debe`, `Total Haber` y `Diferencia`.
   - Bloqueo automático de guardado si la diferencia no es estrictamente `0.00`.
6. **`frmLibroDiario` y `frmReportes` (Visualización y Salida)**:
   - Filtros por rango de fechas, estados y exportación directa a PDF con apertura automática del visor predeterminado.

---

## 5. FLUJO INTEGRAL DE OPERACIÓN (END-TO-END)

```mermaid
sequenceDiagram
    autonumber
    actor Contable as Usuario / Contador
    participant UI as Interfaz (WinForms)
    participant BL as Lógica de Negocio (Validators)
    participant EF as Acceso a Datos (EF Core 9)
    participant DB as Motor SQL Server

    Contable->>UI: Ingresa Asiento (Fecha, Glosa, Tipo)
    Contable->>UI: Agrega cuentas al Debe y Haber
    UI->>BL: Solicita validación (AccountingValidator)
    BL-->>UI: Comprueba Partida Doble (Debe == Haber) y Periodo Abierto
    UI->>EF: Invoca SaveChangesAsync()
    EF->>DB: Inicia Transacción (INSERT Asiento + INSERT Detalles)
    DB->>DB: Trigger actualiza Monto total y valida candados
    DB-->>EF: Transacción Exitosa (COMMIT)
    EF-->>UI: Confirmación de registro
    UI->>Contable: Muestra mensaje de éxito y actualiza grilla
```

1. **Configuración Inicial**: Se crea la Gestión anual y sus Periodos mensuales (abiertos).
2. **Plan de Cuentas**: Se estructuran las cuentas de Activo, Pasivo, Capital, Ingreso y Gasto.
3. **Transacciones Diarias**: El usuario registra asientos en el periodo vigente. Las sumas del Debe y Haber se validan antes de persistir.
4. **Cierre de Periodo**: Una vez auditado el mes, se marca el periodo como `cerrado`, activando el candado de inmutabilidad en el motor de base de datos.
5. **Emisión de Reportes**: Se generan balances y libros diarios oficiales en PDF para presentación fiscal.

---

## 6. HERRAMIENTAS DE MANTENIMIENTO Y SCRIPTS DEL PROYECTO

El proyecto cuenta con utilitarios en `Database/SQL/` para administración y despliegue:
- [01_SeedData.sql](file:///c:/Users/AUDELINO/Documents/Proy_SistemaContable/SistemaContable_App/Database/SQL/01_SeedData.sql): Poblado inicial de datos (usuario admin, gestión actual, periodo inicial y catálogo básico).
- [ResetAndSeedDatabase.sql](file:///c:/Users/AUDELINO/Documents/Proy_SistemaContable/SistemaContable_App/Database/SQL/ResetAndSeedDatabase.sql): Limpieza total de base de datos con reinicio de correlativos y restauración de datos semilla.
- [EliminarAsientosYPeriodos.sql](file:///c:/Users/AUDELINO/Documents/Proy_SistemaContable/SistemaContable_App/Database/SQL/EliminarAsientosYPeriodos.sql): Limpieza segura de transacciones desactivando temporalmente triggers de periodos cerrados.
- [GenerarBaseDeDatos.bat](file:///c:/Users/AUDELINO/Documents/Proy_SistemaContable/SistemaContable_App/Database/SQL/EntregaFinal/GenerarBaseDeDatos.bat): Script automatizado para construcción completa de tablas, restricciones, procedimientos, triggers y vistas desde cero.

---

## 7. CONCLUSIÓN

El sistema **SistemaContable_App** presenta una arquitectura sólida, modular y de alto rendimiento. La sincronización entre la seguridad a nivel de base de datos en SQL Server y la validación en tiempo real en la capa de negocio C# garantiza una experiencia de usuario fluida y libre de inconsistencias contables, convirtiéndolo en un software contable confiable y listo para producción.
