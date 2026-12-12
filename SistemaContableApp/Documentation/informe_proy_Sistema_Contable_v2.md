# INFORME COMPLETO Y DIDÁCTICO DEL PROYECTO: SISTEMA CONTABLE
## (Versión 2.0 - Explicación Detallada y Accesible para Todo Público)

**Documento:** `informe proy Sistema Contable (Versión 2.0)`  
**Proyecto:** SistemaContable_App  
**Autoría:** Equipo de Desarrollo de Software  
**Dirigido a:** Evaluadores, contadores, desarrolladores, administradores y público general.  

---

## ÍNDICE GENERAL

1. [Introducción y ¿Qué es este Sistema?](#1-introducción-y-qué-es-este-sistema)
2. [Glosario Rápido: Conceptos Clave en Palabras Simples](#2-glosario-rápido-conceptos-clave-en-palabras-simples)
3. [La Arquitectura en 3 Capas: ¿Cómo Funciona por Dentro?](#3-la-arquitectura-en-3-capas-cómo-funciona-por-dentro)
4. [La Base de Datos: El Gran Archivo Digital de la Empresa](#4-la-base-de-datos-el-gran-archivo-digital-de-la-empresa)
   - 4.1. Las Tablas (Los Archivadores)
   - 4.2. Las Relaciones (Cómo se Conectan los Datos)
   - 4.3. Los Procedimientos Almacenados (Los Procedimientos Estandarizados)
   - 4.4. Los Triggers (Los Guardianes Automáticos)
   - 4.5. Las Vistas e Índices (Vías Rápidas de Consulta)
5. [El Backend: El Cerebro Lógico del Sistema (C# / .NET 9)](#5-el-backend-el-cerebro-lógico-del-sistema-c--net-9)
   - 5.1. El Puente de Datos (Entity Framework Core)
   - 5.2. Los Validadores Inteligentes (Control de Calidad en Memoria)
   - 5.3. El Motor de Reportes PDF (QuestPDF)
6. [El Frontend: La Cara Visible y Amigable (Windows Forms)](#6-el-frontend-la-cara-visible-y-amigable-windows-forms)
   - 6.1. Diseño Visual Moderno y Sistema de Colores Inteligentes
   - 6.2. Recorrido por Todas las Pantallas del Sistema
7. [Un Día en la Vida del Sistema: Guía de Uso Paso a Paso](#7-un-día-en-la-vida-del-sistema-guía-de-uso-paso-a-paso)
8. [Seguridad, Mantenimiento y Resolución de Dudas Frecuentes](#8-seguridad-mantenimiento-y-resolución-de-dudas-frecuentes)
9. [Conclusiones del Proyecto](#9-conclusiones-del-proyecto)

---

## 1. INTRODUCCIÓN Y ¿QUÉ ES ESTE SISTEMA?

Toda empresa o negocio necesita saber exactamente cuánto dinero tiene, cuánto le deben, cuánto debe y si está ganando o perdiendo plata. Antiguamente, esto se hacía a mano en grandes libros de papel. Si alguien se equivocaba sumando un centavo, había que revisar cientos de páginas para encontrar el error.

**SistemaContable_App** es una aplicación de escritorio moderna diseñada para automatizar y blindar toda la contabilidad de una empresa. Su objetivo principal es:
1. **Evitar errores humanos**: El sistema no te deja guardar nada si las cuentas no cuadran exactamente.
2. **Proteger la historia contable**: Si un mes contable ya fue auditado y cerrado, el sistema le pone un "candado de acero" para que nadie pueda alterar el pasado.
3. **Emitir reportes oficiales al instante**: Con un solo clic, genera documentos en PDF de aspecto profesional (Libro Diario, Libro Mayor, Balances) listos para imprimir o presentar a impuestos y directores.

---

## 2. GLOSARIO RÁPIDO: CONCEPTOS CLAVE EN PALABRAS SIMPLES

Para que cualquier persona pueda entender este informe sin ser contador ni programador, definimos estos conceptos clave:

- **Partida Doble:** La regla de oro de la contabilidad creada hace más de 500 años. Dice que *"no hay deudor sin acreedor"*. Es decir, todo dinero que entra a algún lugar (Debe), tuvo que salir de otro lugar (Haber). Ambos lados **siempre deben sumar exactamente lo mismo**.
- **Gestión:** El año fiscal completo de la empresa (ejemplo: Año 2025 o 2026).
- **Período:** La división mensual del año (ejemplo: Enero, Febrero, Marzo). Se maneja por separado para poder cerrar los meses conforme van terminando.
- **Plan de Cuentas:** La lista organizada de todas las alcancías o categorías de dinero de la empresa (ejemplo: *1000 - Caja General*, *2000 - Cuentas por Pagar*, *4000 - Ingresos por Ventas*).
- **Asiento Contable:** La constancia o comprobante de una operación comercial (ejemplo: "Se compraron escritorios por $500 pagando en efectivo").
- **Detalle de Asiento:** Las filas individuales que explican de dónde salió y a dónde fue a parar cada centavo de ese comprobante.
- **Libro Diario:** El registro cronológico donde aparecen todas las transacciones día por día.
- **Libro Mayor:** El reporte ordenado por cuenta, donde puedes ver todo lo que pasó exclusivamente con una cuenta (por ejemplo, ver todas las entradas y salidas que tuvo la "Caja Chica").

---

## 3. LA ARQUITECTURA EN 3 CAPAS: ¿CÓMO FUNCIONA POR DENTRO?

Imagina un restaurante de alta cocina:
- El **Frontend** es el comedor, las mesas elegantes y la carta donde el cliente interactúa agradablemente.
- El **Backend** son los meseros y el chef ejecutivo, quienes reciben los pedidos, verifican que los ingredientes sean correctos y aplican las recetas.
- La **Base de Datos** es la despensa y la bodega blindada donde todos los insumos y registros históricos se guardan de forma segura.

```mermaid
graph TD
    subgraph CAPA 1: FRONTEND [1. Capa de Presentación - Lo que el usuario ve y toca]
        UI1[Pantalla de Login]
        UI2[Menú Principal y Dashboard]
        UI3[Ventanas de Cuentas, Gestiones y Periodos]
        UI4[Ventana de Asientos y Cálculos en Vivo]
        UI5[Visualizador y Exportador a PDF]
    end

    subgraph CAPA 2: BACKEND [2. Capa Lógica y Servicios - El cerebro que piensa y valida]
        V1[Validadores de Partida Doble]
        V2[Validadores de Reglas de Negocio]
        V3[Controlador de Sesión y Usuarios]
        V4[Generador de Documentos QuestPDF]
        EF[Entity Framework Core 9 - ORM]
    end

    subgraph CAPA 3: BASE DE DATOS [3. Capa de Almacenamiento - La bóveda de datos SQL Server]
        T1[(Tablas Relacionales)]
        T2{{Triggers de Seguridad Automática}}
        T3[[Procedimientos Almacenados]]
        T4[Vistas Optimizadas e Índices]
    end

    UI1 & UI2 & UI3 & UI4 & UI5 <==>|Acciones del usuario y respuestas visuales| V1 & V2 & V3 & V4
    V1 & V2 & V3 & V4 <==> EF
    EF <==>|Consultas seguras y transacciones SQL| T1 & T2 & T3 & T4
```

---

## 4. LA BASE DE DATOS: EL GRAN ARCHIVO DIGITAL DE LA EMPRESA

La base de datos se llama **`SistemaContableDB`** y funciona sobre **Microsoft SQL Server**. Está estructurada para ser rápida, limpia e indestructible frente a errores de carga.

### 4.1. Las Tablas (Los Archivadores Digitales)

```mermaid
erDiagram
    Gestion ||--o{ Periodo : "se divide en"
    Periodo ||--o{ AsientoContable : "contiene"
    Usuario ||--o{ AsientoContable : "registra"
    AsientoContable ||--|{ DetalleAsiento : "se desglosa en"
    Cuenta ||--o{ DetalleAsiento : "es afectada por"
    Cuenta ||--o{ Cuenta : "cuenta agrupadora padre"
```

1. **`Gestion` (Años Fiscales):**
   - Guarda los años de trabajo (ej: 2026).
   - Tiene una casilla llamada `cerrado`. Cuando el año termina y se audita, se marca en `1` (Cerrado) y ya nadie puede cambiar nada de ese año.
2. **`Periodo` (Meses Contables):**
   - Divide la gestión en los 12 meses.
   - Cada mes tiene su propia fecha de inicio, fin y su propio candado de seguridad `cerrado`.
3. **`Cuenta` (El Plan de Cuentas):**
   - Guarda el código (ej: `1.1.01`) y el nombre de la cuenta (ej: `Banco Nacional`).
   - Soporta cuentas "padre" e "hijas". Por ejemplo, la cuenta "Activo" es el padre de "Activo Corriente", y este es padre de "Caja General".
4. **`AsientoContable` (Cabecera del Comprobante):**
   - Es la carátula de cada transacción. Almacena la fecha, la descripción (glosa), el tipo de comprobante (Ingreso, Egreso, Traspaso) y a qué mes (`Periodo`) y usuario corresponde.
5. **`DetalleAsiento` (Las Partidas):**
   - Son las líneas del asiento. Cada una dice qué cuenta se usó y cuánto dinero va al **Debe** o al **Haber**.
6. **`Usuario` (Usuarios del Sistema):**
   - Almacena los nombres, correos y contraseñas de las personas autorizadas a usar el sistema.

---

### 4.2. Los Procedimientos Almacenados (Las Reglas Estandarizadas)

Son programas que viven directamente dentro del servidor SQL para ejecutar tareas complejas con máxima seguridad:

- **`sp_InsertarAsiento`**: Crea un comprobante nuevo y lo marca en estado `ABIERTO`.
- **`sp_InsertarDetalleAsiento`**: Agrega una línea al comprobante. Si el comprobante estuviera cerrado, el procedimiento se niega a escribir.
- **`sp_CerrarAsiento`**: Es el "inspector". Suma todo el Debe y todo el Haber. Si hay una diferencia de aunque sea 1 centavo, **rechaza el cierre** y avisa que el asiento no cuadra. Si todo está perfecto, sella el comprobante como `CERRADO`.

---

### 4.3. Los Triggers (Los Guardianes Silenciosos)

Un *Trigger* (o disparador) es un vigilante que salta automáticamente cuando alguien intenta agregar, cambiar o borrar algo en la base de datos:

1. **El Guardián de Totales (`trg_ActualizarMontoAsiento`):**  
   Cada vez que agregas, modificas o quitas un renglón de un comprobante, este guardián suma de inmediato los montos y actualiza la carátula del asiento. Así nunca hay números desfasados.
2. **El Guardián del Tiempo Cerrado (`trg_ProtegerPeriodoCerrado`):**  
   Si intentas modificar o borrar un comprobante que pertenece a un mes que ya está **Cerrado**, este guardián bloquea la operación al instante y te dice: *"Acceso Denegado: No se pueden alterar datos de un período cerrado"*.

---

### 4.4. Vistas e Índices (Caminos de Alta Velocidad)

- **Vistas (`vw_LibroDiario` y `vw_LibroMayor`):** En lugar de que la computadora tarde segundos buscando y uniendo 5 tablas diferentes, las vistas tienen la información ya organizada para mostrar reportes en milisegundos.
- **Índices:** Funcionan igual que el índice alfabético de una enciclopedia. Permiten buscar una cuenta contable o un asiento por fecha en una fracción de segundo, incluso si la empresa tiene 500.000 transacciones.

---

## 5. EL BACKEND: EL CEREBRO LÓGICO DEL SISTEMA (C# / .NET 9)

El backend es el motor programado en C# bajo la versión más moderna de Microsoft (.NET 9). Se encarga de procesar la información antes de enviarla a la base de datos o mostrársela al usuario.

```mermaid
graph LR
    subgraph Validaciones en Tiempo Real
        A[Datos del Formulario] --> B[DataValidator\nRevisa campos vacíos y formatos]
        B --> C[BusinessValidator\nRevisa fechas y periodos vigentes]
        C --> D[AccountingValidator\nRevisa Partida Doble en memoria]
    end
    D -->|Si todo es válido| E[AppDbContext / EF Core]
    D -->|Si hay error| F[SmartValidationDialog\nAviso claro al usuario]
```

### 5.1. El Conector Inteligente (`AppDbContext.cs`)
Utiliza **Entity Framework Core 9**, una tecnología que traduce los objetos de código C# en lenguaje SQL. Está configurado especialmente para permitir que los Triggers de SQL funcionen en armonía con la aplicación sin generar bloqueos.

### 5.2. Los 4 Niveles de Validación
Para que el usuario nunca vea errores crudos de programación, el sistema tiene 4 capas de verificación:
1. **`DataValidator.cs`**: Revisa que no dejes campos vacíos, que los correos tengan formato `@` y que los números sean positivos.
2. **`BusinessValidator.cs`**: Revisa que la fecha del asiento pertenezca al año y mes que tienes seleccionado.
3. **`AccountingValidator.cs`**: Verifica que el Debe y el Haber sean exactamente iguales antes de guardar.
4. **`PrerequisiteValidator.cs`**: Si eres un usuario nuevo e intentas hacer un asiento sin antes haber creado una Gestión o un Plan de Cuentas, el sistema te guía amablemente diciéndote qué te falta configurar primero.

### 5.3. El Generador de Reportes PDF (`QuestPDF`)
En lugar de exportar documentos planos o tablas feas, el sistema incorpora **QuestPDF**, una librería de diseño vectorial que crea documentos PDF con:
- Cabecera oficial con nombre de la empresa y fecha de emisión.
- Tablas con líneas limpias y colores ejecutivos.
- Numeración de páginas ("Página 1 de X") y pie de página con espacio para firmas de auditoría y contabilidad.

---

## 6. EL FRONTEND: LA CARA VISIBLE Y AMIGABLE (WINDOWS FORMS)

El diseño fue creado para que trabajar horas frente a la pantalla no canse la vista y sea intuitivo.

### 6.1. Sistema de Diseño Visual y Colores con Significado
La aplicación utiliza una paleta de colores inteligente (`ThemeHelper.cs`):
- **Azul Oscuro / Marino (`#111827`):** Transmite elegancia, seguridad y profesionalismo.
- **Verde Esmeralda (`#10B981`):** Indica que el período está **Abierto**, el asiento está **Cuadrado** y el estado es **Correcto**.
- **Rojo Carmesí (`#EF4444`):** Indica botones de peligro (Eliminar), meses **Cerrados** o **Diferencia en el asiento (Descuadre)**.
- **Azul Real (`#2563EB`):** Botones principales de acción como *Guardar*, *Agregar* o *Generar Reporte*.

---

### 6.2. Recorrido por las Pantallas

```mermaid
graph TD
    A[Inicio de Sesión - frmLogin] --> B[Menú Principal - frmMain]
    B --> C[1. Plan de Cuentas - frmCuenta]
    B --> D[2. Gestiones Anuales - frmGestion]
    B --> E[3. Periodos Mensuales - frmPeriodo]
    B --> F[4. Asientos Contables - frmAsientoContable]
    F --> G[5. Detalle de Asiento - frmDetalleAsiento]
    B --> H[6. Libro Diario en Pantalla - frmLibroDiario]
    B --> I[7. Centro de Reportes PDF - frmReportes]
    B --> J[8. Usuarios del Sistema - frmUsuario]
```

1. **Pantalla de Inicio de Sesión (`frmLogin`):**  
   Pide tu usuario y contraseña. Si la cuenta está deshabilitada, no permite el paso.
2. **Menú Principal y Dashboard (`frmMain`):**  
   Un panel lateral con acceso a todos los módulos y la información del usuario conectado en la parte superior.
3. **Módulo de Plan de Cuentas (`frmCuenta`):**  
   Muestra el árbol de cuentas. Permite buscar rápidamente por código o nombre y crear nuevas cuentas clasificándolas como Activo, Pasivo, etc.
4. **Módulo de Gestiones y Períodos (`frmGestion` y `frmPeriodo`):**  
   Permite crear el año fiscal y los 12 meses. Cuenta con el botón **"Abrir / Cerrar"** que activa o desactiva los candados de seguridad.
5. **Módulo de Asientos y Detalles (`frmAsientoContable` y `frmDetalleAsiento`):**  
   Aquí es donde ocurre la magia contable. Mientras vas agregando cuentas al Debe y al Haber, la pantalla te muestra en vivo:
   - **Total Debe:** `$ 1.500,00`
   - **Total Haber:** `$ 1.500,00`
   - **Diferencia:** `$ 0,00` (En verde brillante).  
   Si hay diferencia, el botón *Guardar* permanece bloqueado y la diferencia se resalta en rojo.
6. **Módulo de Reportes PDF (`frmReportes`):**  
   Permite seleccionar qué quieres imprimir (Libro Diario, Libro Mayor, Balance de Apertura) y para qué rango de fechas. Al presionar "Generar PDF", abre el documento listo en tu lector de PDF favorito.

---

## 7. UN DÍA EN LA VIDA DEL SISTEMA: GUÍA DE USO PASO A PASO

Para entender cómo se usa en la vida real, veamos el ejemplo de una empresa que inicia actividades:

```mermaid
sequenceDiagram
    autonumber
    actor C as Contador / Usuario
    participant APP as SistemaContable_App
    participant PDF as Lector de PDF

    C->>APP: 1. Inicia sesión con su usuario y clave
    C->>APP: 2. Crea la Gestión (ej: 2026) y el Periodo (ej: Enero 2026)
    C->>APP: 3. Revisa o amplía su Plan de Cuentas
    C->>APP: 4. Ingresa un Asiento (ej: Aporte de Capital por $10.000)
    Note over APP: Verifica en vivo que Debe ($10.000) == Haber ($10.000)
    C->>APP: 5. Presiona 'Guardar' (Asiento registrado con éxito)
    C->>APP: 6. A fin de mes, hace clic en 'Cerrar Periodo' (Candado activado)
    C->>APP: 7. Entra a Reportes y solicita el 'Libro Diario de Enero'
    APP->>PDF: Genera y abre el documento PDF oficial
```

1. **Paso 1 - Apertura:** A principio de año, el administrador crea la **Gestión 2026** y los periodos mensuales en estado *Abierto*.
2. **Paso 2 - Operación Diaria:** Durante el mes, el auxiliar contable registra compras, ventas y pagos. Si intenta guardar un asiento chueco o sin balancear, el sistema lo corrige al momento.
3. **Paso 3 - Cierre Mensual:** Al terminar el mes de Enero, el contador revisa los números y presiona **"Cerrar Periodo"**. A partir de ese segundo, nadie puede alterar ningún comprobante de Enero.
4. **Paso 4 - Rendición de Cuentas:** El contador entra a *Reportes*, selecciona *Enero 2026*, presiona *Exportar a PDF* y obtiene su Libro Diario y Mayor listos para la firma del gerente general.

---

## 8. SEGURIDAD, MANTENIMIENTO Y RESOLUCIÓN DE DUDAS FRECUENTES

### ¿Cómo se cuida la base de datos?
- **Autenticación Integrada:** No hay contraseñas de bases de datos escritas en el código. Se utiliza la autenticación segura de Windows del propio equipo.
- **Protección de Datos Históricos:** Los triggers en SQL impiden cualquier borrado accidental en meses cerrados.

### ¿Qué herramientas de mantenimiento existen?
En la carpeta `Database/SQL/` se encuentran scripts listos para cualquier escenario:
1. **`01_SeedData.sql`**: Inserta los datos mínimos para empezar a trabajar (usuario admin, año actual y cuentas base).
2. **`ResetAndSeedDatabase.sql`**: Borra todas las pruebas hechas por los usuarios, reinicia los IDs en 1 y deja el sistema completamente limpio y listo para el primer día de trabajo real.
3. **`EliminarAsientosYPeriodos.sql`**: Limpia transacciones de prueba desactivando temporalmente los candados de seguridad cuando sea necesario reiniciar las operaciones.

---

## 9. CONCLUSIONES DEL PROYECTO

El proyecto **SistemaContable_App** ha sido concebido y desarrollado con los más altos estándares de calidad tanto en ingeniería de software como en normativa contable:

1. **Robustez:** Es virtualmente imposible generar descuadres contables gracias a las validaciones cruzadas entre el Frontend, el Backend y la Base de Datos.
2. **Facilidad de Uso:** Cualquier persona sin conocimientos avanzados de computación puede operar la aplicación gracias a su interfaz clara, mensajes de ayuda didácticos y código visual por colores.
3. **Escalabilidad y Rendimiento:** La estructura en SQL Server con índices, vistas y procedimientos almacenados garantiza que la empresa puede crecer durante años registrando cientos de miles de transacciones sin que el sistema pierda velocidad.
4. **Profesionalismo Visual:** Los reportes en PDF generados con QuestPDF cumplen con el formato formal requerido por normativas tributarias y societarias.

---
*Fin del Informe Técnico Versión 2.0*
