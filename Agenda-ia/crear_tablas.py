from conexion import get_connection

def crear_tablas():
    try:
        conexion = get_connection()
        cursor = conexion.cursor()

        cursor.execute("""
        CREATE TABLE IF NOT EXISTS usuario (
            id_usuario SERIAL PRIMARY KEY,
            nombre VARCHAR(100),
            correo VARCHAR(100) UNIQUE,
            password VARCHAR(255)
        );
        """)

        cursor.execute("""
        CREATE TABLE IF NOT EXISTS evento (
            id_evento SERIAL PRIMARY KEY,
            id_usuario INT REFERENCES usuario(id_usuario),
            tipo VARCHAR(50),
            descripcion TEXT,
            fecha DATE,
            hora TIME,
            recordatorio_enviado BOOLEAN DEFAULT FALSE
        );
        """)

        conexion.commit()
        print("Tablas creadas correctamente")
        cursor.close()
        conexion.close()
    except Exception as e:
        print("Error:", e)

if __name__ == "__main__":
    crear_tablas()
