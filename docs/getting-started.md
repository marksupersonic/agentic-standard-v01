# Getting started

## Prerrequisitos

Comprobar las herramientas antes de iniciar una feature:

```bash
git --version
dotnet --info
specify check
codex --version
```

Registrar los resultados en [`tool-versions.md`](tool-versions.md).

## Flujo mínimo

1. Leer `PLAN.md`, `AGENTS.md` y la constitución.
2. Crear o revisar `spec.md` con alcance y criterios de aceptación.
3. Obtener aprobación humana de la especificación.
4. Crear `plan.md`, `tasks.md` y los contratos necesarios.
5. Implementar en un worktree aislado.
6. Ejecutar pruebas y controles de seguridad.
7. Registrar evidencia en un reporte de validación.
8. Solicitar revisión y merge humano.

## Alcance de esta versión

Esta versión contiene estándares y artefactos documentales. No contiene runtime, acceso a producción ni ejecución autónoma de workflows.
