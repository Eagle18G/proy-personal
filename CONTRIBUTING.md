# Contribuir / mantener este repositorio

Este es un repositorio personal de proyectos. Cada carpeta es un proyecto
independiente: trabajá siempre dentro de la carpeta del proyecto que estés
tocando.

## Antes de commitear

1. Revisá qué va a entrar con `git status` y `git diff --cached --stat`.
2. **Nunca** subas secretos (`.env`, tokens, claves) ni dependencias
   (`node_modules/`, `.venv/`, `__pycache__/`). Si algo así aparece en el
   status, está mal: debería estar cubierto por el `.gitignore` raíz o por el
   `.gitignore` del proyecto.
3. Los ejecutables (`.exe`, `.class`) y los archivos generados no se versionan.
4. Si el proyecto tiene tests, corré los del proyecto tocado antes de commitear
   (p. ej. `npm test` en Node, o el script de prueba en Python).

## Mensajes de commit

Se usa [Conventional Commits](https://www.conventionalcommits.org/):

| Tipo | Uso | Ejemplo |
|---|---|---|
| `feat:` | funcionalidad nueva | `feat: agregar reporte por período` |
| `fix:` | corrección de un error | `fix: corregir cálculo de total` |
| `docs:` | solo documentación | `docs: actualizar README de instalación` |
| `chore:` | mantenimiento, limpieza, configuración | `chore: actualizar dependencias` |
| `refactor:` | cambio de código sin cambiar comportamiento | `refactor: separar helper de CSV` |

## Estructura esperada

- Un proyecto por carpeta en la raíz; no mezclar proyectos entre sí.
- Cada proyecto con código debería tener su propio `README.md`: qué es, stack,
  requisitos y cómo ejecutarlo.
- Configuración sensible solo en `.env` local, documentada con un
  `.env.example` cuando aplique.
