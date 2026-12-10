# MakBot Agentic Standard

Estándar reutilizable para desarrollo de software asistido por agentes, con especificación primero, Clean Architecture, permisos explícitos y supervisión humana.

## Estado

Versión documental inicial `0.1.0-draft`. El runtime y el producto MakBot Agent Studio están fuera de esta fase.

## Inicio rápido

1. Lee [`PLAN.md`](PLAN.md) y [`AGENTS.md`](AGENTS.md).
2. Lee la constitución en [`.specify/memory/constitution.md`](.specify/memory/constitution.md).
3. Para una feature, usa las plantillas de [`templates/`](templates/).
4. Ejecuta la lista de validación en [`docs/validation-report.md`](docs/validation-report.md).
5. Ejecuta el validador reproducible: `bash scripts/validate-standard.sh`.

La guía completa de incorporación está en [`docs/getting-started.md`](docs/getting-started.md), las convenciones en [`docs/conventions.md`](docs/conventions.md) y la política de revisión en [`docs/review-policy.md`](docs/review-policy.md).

## Estructura

- `agents/`: contratos de los agentes del MVP.
- `standards/`: reglas de arquitectura, código, seguridad, datos y pruebas.
- `workflows/`: workflows declarativos.
- `templates/`: artefactos de especificación y validación.
- `docs/`: guía, decisiones y evidencia.

## Principio de operación

El estándar describe permisos y gates, pero el orquestador, los adaptadores de herramientas y el sandbox deben hacerlos cumplir técnicamente.
