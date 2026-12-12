# 📖 Manual de Usuario: Sistema Contable

Bienvenido al Manual de Usuario del Sistema Contable. Esta guía paso a paso explica cómo operar el programa en el día a día para llevar la contabilidad de manera exitosa.

---

## 1. Inicio de Sesión
Al abrir el programa, verás la pantalla de acceso.
1. Ingresa tu **Nombre de Usuario**.
2. Ingresa tu **Contraseña**.
3. Haz clic en **Ingresar**.
*(Nota: Si es la primera vez que se usa el sistema, utiliza las credenciales de administrador predeterminadas).*

---

## 2. Configuración Inicial (Primeros Pasos)
Antes de poder registrar cualquier transacción de dinero, debes configurar la base del sistema en el siguiente orden:

### A. Crear una Gestión (Año Contable)
La Gestión representa el año fiscal en el que trabajarás.
1. Ve al menú **Configuración** > **Gestiones**.
2. Haz clic en **Nuevo**.
3. Ingresa el nombre (ej: *Gestión 2026*), la fecha de inicio y la fecha de fin.
4. Guarda los cambios.

### B. Crear los Periodos (Meses)
Los periodos dividen la gestión (normalmente en meses).
1. Ve al menú **Configuración** > **Periodos**.
2. Selecciona la Gestión que acabas de crear.
3. Haz clic en **Nuevo** y crea el periodo (ej: *Enero 2026*, *Febrero 2026*), definiendo sus fechas de inicio y fin.
4. **Importante:** Asegúrate de que el periodo en el que vas a trabajar esté en estado **Abierto**.

### C. Configurar el Plan de Cuentas
Aquí registras todas las cuentas contables que la empresa utilizará.
1. Ve al menú **Cuentas** > **Plan de Cuentas**.
2. Haz clic en **Nueva Cuenta**.
3. Ingresa el **Código** de la cuenta (ej. *1.1.1.01*), el **Nombre** (ej. *Caja Moneda Nacional*) y selecciona su **Tipo** (Activo, Pasivo, Patrimonio, Ingreso, Egreso).
4. Guarda la cuenta. Repite este proceso para todo tu catálogo de cuentas.

---

## 3. Operaciones Diarias

### Registro de Asientos Contables (Comprobantes)
Aquí es donde registras las transacciones diarias (compras, ventas, pagos, etc.).
1. Ve al menú **Transacciones** > **Asientos Contables**.
2. Haz clic en **Nuevo Asiento**.
3. Selecciona la **Fecha** de la transacción. El sistema validará que pertenezca a un Periodo Abierto.
4. Escribe la **Glosa** o descripción general (ej. *Pago de servicios básicos*).
5. Selecciona el **Tipo de Comprobante** (Ingreso, Egreso o Traspaso).
6. **Añadir Detalles (Debe y Haber):**
   - En la parte inferior, añade líneas al asiento.
   - Busca y selecciona una Cuenta contable.
   - Ingresa el monto en la columna **Debe** o en la columna **Haber** según corresponda.
7. **Cuadrar el Asiento:** Asegúrate de que el total de la columna "Debe" sea exactamente igual al total de la columna "Haber". El sistema no te permitirá guardar si hay descuadre.
8. Haz clic en **Guardar Asiento**.

---

## 4. Consultas y Reportes

Una vez que tienes asientos registrados, el sistema puede procesar la información automáticamente.

### Libro Diario
El Libro Diario muestra el registro cronológico de todas las transacciones.
1. Ve al menú **Reportes** > **Libro Diario**.
2. Filtra por la **Gestión** y el **Periodo** que deseas consultar.
3. El sistema mostrará la lista ordenada de todos los asientos con sus totales. Puedes exportarlo o imprimirlo.

### Libro Mayor
El Libro Mayor muestra los movimientos de una cuenta específica y calcula su saldo actual.
1. Ve al menú **Reportes** > **Libro Mayor** (o Mayorización).
2. Selecciona una **Cuenta** específica (ej. *Caja Moneda Nacional*).
3. Selecciona las fechas.
4. El sistema listará todos los ingresos y salidas de esa cuenta y te mostrará el saldo final.

### Otros Reportes
Desde el menú de **Reportes** también puedes generar:
- **Balance de Apertura:** Para ver los saldos iniciales.
- **Balance General / Estado de Resultados:** *(Si están implementados en el sistema)*.

---

## 5. Administración de Usuarios
Si tienes permisos de administrador, puedes crear cuentas para otros contadores o cajeros:
1. Ve al menú **Seguridad** o **Administración** > **Usuarios**.
2. Haz clic en **Nuevo**.
3. Define el nombre de usuario, contraseña y el rol (Administrador, Operador, etc.).
4. Guarda los cambios.

---

## 💡 Consejos Útiles
- **Errores al guardar:** Si el botón de guardar está desactivado al crear un asiento, revisa que los totales cuadren y que la fecha esté dentro de un periodo válido.
- **Búsqueda rápida:** En las listas largas (como el Plan de Cuentas), utiliza la barra de búsqueda superior para encontrar datos por código o nombre rápidamente.
