# Informe Técnico Detallado de la Base de Datos: SistemaContableDB

Este documento presenta la arquitectura, estructuras, optimizaciones y lógica transaccional de la base de datos `SistemaContableDB`, extraído a partir de la implementación viva en SQL Server.

La base de datos sigue estrictamente los principios de contabilidad de **Partida Doble**, asegurando la integridad referencial y la coherencia de los balances.

---

## 1. Arquitectura Principal (Modelo Entidad-Relación)

La información se distribuye en tres grandes bloques lógicos:

### A. Organización del Tiempo Contable
- **Tabla `Gestion`**: Representa el año fiscal (Ej: 2024). Posee fechas de inicio, cierre y un estado booleano (`cerrado`) que actúa como candado para evitar alteraciones en años ya auditados.
- **Tabla `Periodo`**: Subdivisión de una gestión (generalmente meses, Ej: Enero 2024). También cuenta con su propio candado de seguridad (`cerrado`), para realizar cierres mensuales de manera independiente.

### B. Estructura y Plan de Cuentas
- **Tabla `Cuenta`**: Es el catálogo de todas las cuentas contables (Activos, Pasivos, Patrimonio, Ingresos y Gastos). Posee una estructura jerárquica (relación recursiva mediante `id_cuenta_padre`) que permite tener cuentas agrupadoras y cuentas de detalle. 

### C. Registro de Transacciones (El Núcleo)
- **Tabla `AsientoContable` (Cabecera)**: Representa el comprobante físico. Almacena la `fecha`, `descripcion` (glosa), el `Monto` total y la relación con el `Periodo` y `Usuario` responsable.
- **Tabla `DetalleAsiento` (Cuerpo)**: Las filas o partidas individuales del comprobante. Cada fila afecta a una única `Cuenta` e inserta un valor en el `Debe` o en el `Haber`.

### D. Otras entidades
- **Tabla `Usuario`**: Control de acceso y trazabilidad de quién registra las operaciones.
- **Tabla `__EFMigrationsHistory`**: Uso interno del ORM (Entity Framework Core) para rastreo de versiones.

---

## 2. Índices de Optimización (Performance)

Se implementaron índices no agrupados (*Non-Clustered Indexes*) estratégicos para garantizar que las consultas de reportes y autocompletado en el front-end tengan tiempos de respuesta inmediatos:

1. **`IX_Cuenta_Codigo` (Tabla Cuenta)**:
   - Acelera las búsquedas cuando el usuario ingresa un código de cuenta directamente (Ej: `1.1.1.01`).
2. **`IX_Cuenta_Nombre` (Tabla Cuenta)**:
   - Acelera las búsquedas alfanuméricas de autocompletado cuando se escribe el nombre de la cuenta (Ej: "Caja...").
3. **`IX_Asiento_Fecha_Periodo` (Tabla AsientoContable)**:
   - Un índice compuesto (`id_periodo`, `fecha`) que permite al motor de base de datos recuperar miles de comprobantes instantáneamente al generar Libros Diarios y Libros Mayores de un mes específico.
4. **`IX_Asiento_Fecha` (Tabla AsientoContable)**:
   - Acelera el ordenamiento cronológico general de transacciones.

*(Además, todas las tablas cuentan con su Índice Agrupado `CLUSTERED` nativo para sus Llaves Primarias).*

---

## 3. Reglas de Negocio en SQL (Stored Procedures)

Para maximizar la seguridad, la lógica de validación crítica está programada directamente en el motor de base de datos a través de *Procedimientos Almacenados*. 

- **`sp_InsertarAsiento`**: 
  Crea una nueva cabecera de asiento marcando su estado como **`ABIERTO`** y el monto inicializado en `0`.
- **`sp_InsertarDetalleAsiento`**: 
  Añade una fila al debe o al haber. *Regla de Negocio*: Obliga a que el asiento principal esté en estado **`ABIERTO`**. Rechaza la inserción si el comprobante ya fue cerrado o anulado.
- **`sp_CerrarAsiento`**: 
  Procedimiento crítico que sella el comprobante. 
  *Regla de Negocio (Partida Doble)*: Suma automáticamente todos los montos del `Debe` y todos los montos del `Haber` de ese comprobante. Si existe una diferencia de un solo centavo entre ambos, el procedimiento falla intencionalmente (`RAISERROR`) y no permite cerrar el asiento.

---

## 4. Automatización y Seguridad Fuerte (Triggers)

Los *Triggers* (Desencadenadores) actúan como guardianes silenciosos, evitando errores de usuario y sincronizando montos.

- **`trg_ActualizarMontoAsiento`** (Trigger en `DetalleAsiento`):
  - **Función**: Sincronización automática de totales.
  - **Acción**: Tras cada `INSERT`, `UPDATE` o `DELETE` de un detalle, este trigger recalcula la sumatoria del comprobante y actualiza la columna `Monto` en la cabecera `AsientoContable`. Evita inconsistencias de datos.
- **`trg_ProtegerPeriodoCerrado`** (Trigger en `AsientoContable`):
  - **Función**: Protección legal/contable.
  - **Acción**: Antes de permitir cualquier inserción o modificación en un asiento, verifica si el mes (`Periodo`) al que pertenece está bloqueado (`cerrado = 1`). De ser así, aborta la transacción con un `ROLLBACK` a nivel de servidor, asegurando que nadie (ni siquiera los administradores) pueda alterar la contabilidad histórica de meses cerrados.

---

## 5. Estructuras de Reportes (Vistas SQL)

Para simplificar las consultas complejas de múltiples `JOINS` y evitar la saturación de RAM en la aplicación, se utilizan *Views* (Vistas).

- **`vw_LibroDiario`**: 
  Aplana la estructura de cabecera y detalles en un único reporte cronológico, inyectando los nombres de cuentas, periodos y usuarios, ocultando los comprobantes `ANULADOS`.
- **`vw_LibroMayor`**: 
  Reagrupa y totaliza todos los detalles en torno a las cuentas contables, permitiendo calcular rápidamente saldos iniciales, flujos y saldos acumulados durante un periodo específico.
