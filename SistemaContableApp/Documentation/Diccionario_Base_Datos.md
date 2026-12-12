# Diccionario y Arquitectura de la Base de Datos

Este documento explica de forma detallada cómo está estructurada la base de datos del **Sistema Contable**, el propósito de cada tabla y cómo se relacionan entre sí.

La base de datos está diseñada siguiendo los principios de la contabilidad de partida doble y organiza la información en tres pilares: **Tiempo (Gestiones/Periodos)**, **Estructura (Cuentas)** y **Transacciones (Asientos)**.

---

## 1. Organización del Tiempo Contable

Para llevar el registro, el sistema divide el tiempo en años (Gestiones) y meses/subdivisiones (Periodos).

### Tabla: `Gestion`
Representa un año fiscal completo (ej: 2024).
- **id_gestion**: Identificador único.
- **anio**: El año fiscal (ej: 2024).
- **fecha_inicio / fecha_cierre**: Rango de fechas que abarca la gestión.
- **cerrado**: Indica si la gestión ya fue cerrada contablemente (`true` = cerrada, ya no admite movimientos).
- *Relación*: Una gestión contiene **muchos** periodos.

### Tabla: `Periodo`
Representa un fragmento de tiempo dentro de una gestión, comúnmente un mes (ej: Enero 2024).
- **id_periodo**: Identificador único.
- **nombre**: Nombre del periodo (ej: "Enero").
- **fecha_inicio / fecha_cierre**: Rango de fechas del periodo.
- **cerrado**: Indica si el mes está cerrado contablemente.
- **id_gestion**: Llave foránea que lo enlaza con su `Gestion` padre.
- *Relación*: Un periodo pertenece a **una** gestión y contiene **muchos** asientos contables.

---

## 2. Estructura Contable (Plan de Cuentas)

### Tabla: `Cuenta`
Es el catálogo o Plan de Cuentas. Aquí se guardan los rubros contables (Activos, Pasivos, Patrimonio, Ingresos, Egresos).
- **id_cuenta**: Identificador único.
- **codigo_cuenta**: El número de la cuenta (ej: "1.1.1.01").
- **nombre_cuenta**: El nombre (ej: "Caja Moneda Nacional").
- **tipo**: El rubro al que pertenece (Activo, Pasivo, etc.).
- **tipoMovimiento**: Si su saldo natural aumenta por el Debe o por el Haber.
- **Nivel**: Nivel de jerarquía (1=Rubro, 2=Grupo, 3=Cuenta de detalle...).
- **id_cuenta_padre**: (Llave Foránea a sí misma) Sirve para crear el árbol de cuentas. Una cuenta puede ser hija de otra.
- *Relación*: Una cuenta se utiliza en **muchos** Detalles de Asiento.

---

## 3. Registro de Transacciones

El núcleo del sistema. Aquí se registran las operaciones diarias. Utiliza una cabecera (`AsientoContable`) y múltiples filas de detalle (`DetalleAsiento`).

### Tabla: `AsientoContable` (Cabecera)
Representa un comprobante contable físico (Traspaso, Ingreso o Egreso).
- **id_asiento**: Identificador único del comprobante.
- **fecha**: Fecha en la que se realizó la operación.
- **descripcion**: La glosa o detalle general del comprobante.
- **estado_a**: Estado del asiento (Ej: Activo, Anulado).
- **TipoAsiento**: Puede ser de "Ingreso", "Egreso" o "Traspaso".
- **Monto**: El total del comprobante (la suma del Debe o del Haber).
- **id_periodo**: Llave foránea. Indica en qué mes (periodo) se registró.
- **id_usuario**: Llave foránea. Indica qué usuario creó el asiento.
- *Relación*: Un asiento tiene **muchos** Detalles de Asiento.

### Tabla: `DetalleAsiento` (Filas)
Son las filas individuales dentro de un comprobante (el cargo y abono). **Por regla contable, la suma total de los `Debe` de todos los detalles de un asiento debe ser igual a la suma total de los `Haber`.**
- **id_detalle**: Identificador único de la fila.
- **debe**: Monto ingresado en la columna Debe.
- **haber**: Monto ingresado en la columna Haber.
- **id_asiento**: Llave foránea que enlaza esta fila con su comprobante (`AsientoContable`).
- **id_cuenta**: Llave foránea que indica qué cuenta contable se está afectando en esta fila.

---

## 4. Saldos Iniciales

### Tabla: `BalanceApertura`
Se utiliza para registrar los saldos iniciales de las cuentas al iniciar una nueva Gestión o Periodo.
- **id_balance**: Identificador único.
- **id_periodo**: Llave foránea del periodo al que corresponde la apertura.
- **id_cuenta**: Llave foránea de la cuenta.
- **debe / haber**: Los saldos iniciales con los que arranca la cuenta.

---

## 5. Reportes (Vistas SQL)

Estas "tablas" en el código en realidad son **Vistas (Views)** en SQL Server. Se generan dinámicamente sumando datos y no se debe intentar insertar o borrar datos en ellas directamente.

### Vista: `LibroDiario`
Muestra un reporte cronológico de todos los asientos y sus detalles unidos en una sola tabla plana, facilitando la lectura por pantalla.

### Vista: `LibroMayor`
Muestra un reporte por `Cuenta`, calculando el **Saldo Anterior**, sumando el **Total Debe**, el **Total Haber** y calculando el **Saldo Actual**.

---

## 6. Seguridad

### Tabla: `Usuario`
Maneja el acceso al sistema.
- **id_usuario**: Identificador único.
- **nombre**: Nombre real de la persona.
- **username**: Nombre de usuario para iniciar sesión.
- **email**: Correo electrónico.
- **clave**: Contraseña de acceso (debe ir encriptada).
- **activo**: `true` si el usuario tiene permiso de entrar, `false` si está deshabilitado.

---

## Diagrama de Relaciones Resumido

1. `Gestion` (1) -----> (Muchos) `Periodo`
2. `Periodo` (1) -----> (Muchos) `AsientoContable`
3. `Usuario` (1) -----> (Muchos) `AsientoContable`
4. `AsientoContable` (1) -----> (Muchos) `DetalleAsiento`
5. `Cuenta` (1) -----> (Muchos) `DetalleAsiento`
6. `Cuenta` (1) -----> (Muchos) `Cuenta` (Sub-cuentas)
