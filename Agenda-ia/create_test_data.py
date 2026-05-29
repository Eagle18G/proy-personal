from conexion import get_connection
from werkzeug.security import generate_password_hash
from datetime import datetime, timedelta

def create_test_data():
    try:
        conexion = get_connection()
        cursor = conexion.cursor()

        nombre = "Usuario Prueba"
        correo = "test@ejemplo.com"
        password = "123456"
        hashed_pw = generate_password_hash(password)

        cursor.execute("SELECT id_usuario FROM usuario WHERE correo = %s", (correo,))
        user = cursor.fetchone()

        if not user:
            cursor.execute("INSERT INTO usuario (nombre, correo, password) VALUES (%s, %s, %s) RETURNING id_usuario",
                           (nombre, correo, hashed_pw))
            user_id = cursor.fetchone()[0]
            print(f"Usuario '{correo}' creado.")
        else:
            user_id = user[0]
            print(f"Usuario '{correo}' ya existe.")

        hoy = datetime.now()
        eventos = [
            ("Reunión Agente IA", "Sesión de trabajo para configurar la integración con Notion.", hoy.strftime('%Y-%m-%d'), "10:00:00"),
            ("Revisión de Avances", "Checklist de las funcionalidades de la agenda.", (hoy + timedelta(days=1)).strftime('%Y-%m-%d'), "14:30:00"),
            ("Planificación Semanal", "Organizar las tareas del backlog.", (hoy + timedelta(days=2)).strftime('%Y-%m-%d'), "09:00:00")
        ]

        for tipo, desc, fecha, hora in eventos:
            cursor.execute("""
                INSERT INTO evento (id_usuario, tipo, descripcion, fecha, hora)
                VALUES (%s, %s, %s, %s, %s)
            """, (user_id, tipo, desc, fecha, hora))

        conexion.commit()
        print(f"{len(eventos)} eventos de ejemplo añadidos.")
        cursor.close()
        conexion.close()
        print(f"\nLogin: {correo}")
        print(f"Password: {password}")
    except Exception as e:
        print(f"Error: {e}")

if __name__ == "__main__":
    create_test_data()
