import openpyxl
from openpyxl.styles import Font, PatternFill, Alignment, Border, Side
from openpyxl.utils import get_column_letter

wb = openpyxl.Workbook()

# Colores
VERDE = PatternFill(start_color="C6EFCE", end_color="C6EFCE", fill_type="solid")
AMARILLO = PatternFill(start_color="FFEB9C", end_color="FFEB9C", fill_type="solid")
ROJO = PatternFill(start_color="FFC7CE", end_color="FFC7CE", fill_type="solid")
AZUL = PatternFill(start_color="BDD7EE", end_color="BDD7EE", fill_type="solid")
GRIS = PatternFill(start_color="D9D9D9", end_color="D9D9D9", fill_type="solid")
HEADER = PatternFill(start_color="4472C4", end_color="4472C4", fill_type="solid")

HEADER_FONT = Font(bold=True, color="FFFFFF", size=11)
TITULO = Font(bold=True, size=14, color="1F4E79")
BOLD = Font(bold=True, size=11)
NORMAL = Font(size=11)

BORDE = Border(
    left=Side(style="thin"), right=Side(style="thin"),
    top=Side(style="thin"), bottom=Side(style="thin")
)

def estilo_header(ws, row, cols):
    for col in range(1, cols + 1):
        cell = ws.cell(row=row, column=col)
        cell.fill = HEADER
        cell.font = HEADER_FONT
        cell.alignment = Alignment(horizontal="center", vertical="center")
        cell.border = BORDE

def estilo_celda(ws, row, cols):
    for col in range(1, cols + 1):
        cell = ws.cell(row=row, column=col)
        cell.border = BORDE
        cell.alignment = Alignment(vertical="center", wrap_text=True)

def auto_width(ws, cols):
    for col in range(1, cols + 1):
        max_len = 0
        for row in ws.iter_rows(min_col=col, max_col=col, values_only=False):
            for cell in row:
                if cell.value:
                    max_len = max(max_len, len(str(cell.value)))
        ws.column_dimensions[get_column_letter(col)].width = min(max_len + 4, 40)

# ============================================
# HOJA 1: PRODUCT BACKLOG
# ============================================
ws1 = wb.active
ws1.title = "Product Backlog"

ws1.merge_cells("A1:F1")
ws1["A1"] = "PRODUCT BACKLOG — AGENDA AI"
ws1["A1"].font = TITULO
ws1["A1"].alignment = Alignment(horizontal="center")

headers = ["ID", "User Story", "Prioridad", "Puntos", "Sprint", "Estado"]
for col, h in enumerate(headers, 1):
    ws1.cell(row=3, column=col, value=h)
estilo_header(ws1, 3, 6)

backlog = [
    ["US-01", "Como usuario, quiero registrarme para tener una cuenta", "Alta", 3, 1, "Completado"],
    ["US-02", "Como usuario, quiero iniciar sesión para acceder a mi agenda", "Alta", 3, 1, "Completado"],
    ["US-03", "Como usuario, quiero cerrar sesión por seguridad", "Alta", 2, 2, "Completado"],
    ["US-04", "Como usuario, quiero crear eventos para organizar mi tiempo", "Alta", 5, 3, "Pendiente"],
    ["US-05", "Como usuario, quiero ver mis eventos para saber qué tengo pendiente", "Alta", 3, 3, "Pendiente"],
    ["US-06", "Como usuario, quiero editar un evento si cambian los datos", "Media", 3, 3, "Pendiente"],
    ["US-07", "Como usuario, quiero eliminar un evento que ya no necesito", "Media", 2, 3, "Pendiente"],
    ["US-08", "Como usuario, quiero sincronizar con Notion", "Baja", 5, 4, "Pendiente"],
    ["US-09", "Como usuario, quiero un diseño atractivo y fácil de usar", "Media", 5, 4, "Pendiente"],
]

for i, row_data in enumerate(backlog, 4):
    for col, val in enumerate(row_data, 1):
        ws1.cell(row=i, column=col, value=val)
    estilo_celda(ws1, i, 6)
    estado = ws1.cell(row=i, column=6)
    if row_data[5] == "Completado":
        estado.fill = VERDE
    elif row_data[5] == "En progreso":
        estado.fill = AMARILLO
    else:
        estado.fill = GRIS

auto_width(ws1, 6)

# ============================================
# HOJA 2: SPRINT 1
# ============================================
ws2 = wb.create_sheet("Sprint 1")

ws2.merge_cells("A1:D1")
ws2["A1"] = "SPRINT 1 — Backend + Login Básico"
ws2["A1"].font = TITULO

ws2["A2"] = "Objetivo: Backend funcionando con registro, login y protección de rutas."
ws2["A2"].font = Font(italic=True, size=10)
ws2.merge_cells("A2:D2")

headers = ["#", "Tarea", "Estado", "Notas"]
for col, h in enumerate(headers, 1):
    ws2.cell(row=4, column=col, value=h)
estilo_header(ws2, 4, 4)

sprint1 = [
    [1, "Crear tablas en la DB (usuario + evento)", "Hecho", "PostgreSQL en Render"],
    [2, "Configurar conexión a PostgreSQL en Render", "Hecho", "DATABASE_URL configurada"],
    [3, "Crear conexion.py", "Hecho", "psycopg2 + dotenv"],
    [4, "Crear auth.py (generar y validar JWT)", "Hecho", "PyJWT + decorador jwt_required"],
    [5, "Crear app.py con rutas /registro y /login", "Hecho", "Flask + POST endpoints"],
    [6, "Crear usuario de prueba", "Hecho", "test@ejemplo.com / 123456"],
    [7, "Probar login desde curl", "Hecho", "Respuesta 200 con token JWT"],
]

for i, row_data in enumerate(sprint1, 5):
    for col, val in enumerate(row_data, 1):
        ws2.cell(row=i, column=col, value=val)
    estilo_celda(ws2, i, 4)
    ws2.cell(row=i, column=3).fill = VERDE

auto_width(ws2, 4)

# ============================================
# HOJA 3: SPRINT 2
# ============================================
ws3 = wb.create_sheet("Sprint 2")

ws3.merge_cells("A1:D1")
ws3["A1"] = "SPRINT 2 — Frontend (HTML + CSS + JS)"
ws3["A1"].font = TITULO

ws3["A2"] = "Objetivo: Login visual funcionando en el navegador."
ws3["A2"].font = Font(italic=True, size=10)
ws3.merge_cells("A2:D2")

for col, h in enumerate(headers, 1):
    ws3.cell(row=4, column=col, value=h)
estilo_header(ws3, 4, 4)

sprint2 = [
    [1, "Crear templates/index.html con formularios", "Pendiente", "Login + Registro"],
    [2, "Crear static/css/styles.css", "Pendiente", "Diseño moderno glassmorphism"],
    [3, "Crear static/js/api.js", "Pendiente", "Cliente HTTP con fetch"],
    [4, "Crear static/js/app.js", "Pendiente", "Lógica auth y navegación"],
    [5, "Probar login desde el navegador", "Pendiente", "Credenciales de prueba"],
]

for i, row_data in enumerate(sprint2, 5):
    for col, val in enumerate(row_data, 1):
        ws3.cell(row=i, column=col, value=val)
    estilo_celda(ws3, i, 4)
    ws3.cell(row=i, column=3).fill = GRIS

auto_width(ws3, 4)

# ============================================
# HOJA 4: SPRINT 3
# ============================================
ws4 = wb.create_sheet("Sprint 3")

ws4.merge_cells("A1:D1")
ws4["A1"] = "SPRINT 3 — CRUD de Eventos"
ws4["A1"].font = TITULO

ws4["A2"] = "Objetivo: Crear, ver, editar y eliminar eventos desde el dashboard."
ws4["A2"].font = Font(italic=True, size=10)
ws4.merge_cells("A2:D2")

for col, h in enumerate(headers, 1):
    ws4.cell(row=4, column=col, value=h)
estilo_header(ws4, 4, 4)

sprint3 = [
    [1, "Agregar ruta POST /eventos en app.py", "Pendiente", "Crear evento"],
    [2, "Agregar ruta GET /eventos/<id_usuario> en app.py", "Pendiente", "Listar eventos"],
    [3, "Agregar ruta PUT /eventos/<id_evento> en app.py", "Pendiente", "Editar evento"],
    [4, "Agregar ruta DELETE /eventos/<id_evento> en app.py", "Pendiente", "Eliminar evento"],
    [5, "Crear formulario de eventos en el frontend", "Pendiente", "Formulario en dashboard"],
    [6, "Crear lista de eventos en el dashboard", "Pendiente", "Cards de eventos"],
    [7, "Crear modal de edición", "Pendiente", "Modal con formulario"],
    [8, "Crear botón de eliminar con confirmación", "Pendiente", "Confirm dialog"],
    [9, "Probar flujo completo SCRUD", "Pendiente", "Test end-to-end"],
]

for i, row_data in enumerate(sprint3, 5):
    for col, val in enumerate(row_data, 1):
        ws4.cell(row=i, column=col, value=val)
    estilo_celda(ws4, i, 4)
    ws4.cell(row=i, column=3).fill = GRIS

auto_width(ws4, 4)

# ============================================
# HOJA 5: SPRINT 4
# ============================================
ws5 = wb.create_sheet("Sprint 4")

ws5.merge_cells("A1:D1")
ws5["A1"] = "SPRINT 4 — Pulido + Notion"
ws5["A1"].font = TITULO

ws5["A2"] = "Objetivo: Diseño final, notificaciones y sincronización con Notion."
ws5["A2"].font = Font(italic=True, size=10)
ws5.merge_cells("A2:D2")

for col, h in enumerate(headers, 1):
    ws5.cell(row=4, column=col, value=h)
estilo_header(ws5, 4, 4)

sprint4 = [
    [1, "Mejorar estilos CSS (transiciones, hover, responsive)", "Pendiente", "Polish visual"],
    [2, "Agregar toast notifications (éxito/error)", "Pendiente", "Sistema de notificaciones"],
    [3, "Crear notion_sync.py", "Pendiente", "Integración con API de Notion"],
    [4, "Agregar botón Sincronizar Notion en el dashboard", "Pendiente", "Botón en header"],
    [5, "Probar sincronización con la DB de Notion", "Pendiente", "Test end-to-end"],
    [6, "Testing final completo", "Pendiente", "Verificar todo funciona"],
]

for i, row_data in enumerate(sprint4, 5):
    for col, val in enumerate(row_data, 1):
        ws5.cell(row=i, column=col, value=val)
    estilo_celda(ws5, i, 4)
    ws5.cell(row=i, column=3).fill = GRIS

auto_width(ws5, 4)

# ============================================
# HOJA 6: INFO DEL PROYECTO
# ============================================
ws6 = wb.create_sheet("Info Proyecto")

ws6.merge_cells("A1:B1")
ws6["A1"] = "INFO DEL PROYECTO"
ws6["A1"].font = TITULO

info = [
    ["Nombre", "Agenda AI"],
    ["Descripción", "Sistema de gestión de eventos con Flask, PostgreSQL y JWT"],
    ["", ""],
    ["CREDENCIALES", ""],
    ["DB URL", "postgresql://agenda_ai_db_akxg_user:***@...render.com/agenda_ai_db_akxg"],
    ["Usuario prueba", "test@ejemplo.com"],
    ["Password prueba", "123456"],
    ["", ""],
    ["ARCHIVOS", ""],
    ["Backend", "app.py, conexion.py, auth.py, notion_sync.py"],
    ["Frontend", "templates/index.html, static/css/styles.css, static/js/"],
    ["Config", ".env, requirements.txt"],
    ["", ""],
    ["DEFINICIONES SCRUM", ""],
    ["Sprint", "Ciclo de trabajo con un bloque de funcionalidad entregable"],
    ["User Story", "Requisito escrito desde la perspectiva del usuario"],
    ["Puntos", "Complejidad estimada (1-5, 5 = más complejo)"],
    ["Definition of Done", "La tarea funciona sin errores y fue probada"],
]

for i, (k, v) in enumerate(info, 3):
    ws6.cell(row=i, column=1, value=k).font = BOLD
    ws6.cell(row=i, column=2, value=v).font = NORMAL
    for col in range(1, 3):
        ws6.cell(row=i, column=col).border = BORDE

ws6.column_dimensions["A"].width = 25
ws6.column_dimensions["B"].width = 70

# Guardar
wb.save("Agenda-IA-SCRUM.xlsx")
print("Archivo creado: Agenda-IA-SCRUM.xlsx")
