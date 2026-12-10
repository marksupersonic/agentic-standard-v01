# Convenciones del proyecto

## Nombres

- Repositorio: `makbot-agentic-standard`.
- Documentos normativos: nombres descriptivos en `kebab-case.md`.
- Agentes: `<role>.md` dentro de `agents/`.
- Workflows: `<workflow>.yaml` dentro de `workflows/`.
- Decisiones: `ADR-NNNN-short-title.md` dentro de `docs/adr/`.
- Features consumidoras: `specs/NNN-name/{spec.md,plan.md,tasks.md}`.

## Versionado

- Usar Semantic Versioning para releases del estándar.
- Mantener cambios no publicados como `X.Y.Z-draft`.
- Registrar cambios en `CHANGELOG.md`.
- No cambiar una versión publicada sin una decisión documentada.

## Revisiones

- Todo cambio debe vincularse a una spec, tarea o ADR.
- `main` es una rama protegida conceptualmente: requiere revisión humana antes del merge.
- La integración debe incluir evidencia de los quality gates aplicables.
- Las excepciones deben quedar registradas y tener responsable.

## Commits

Usar mensajes imperativos y acotados, por ejemplo:

```text
docs: clarify agent permissions
feat: add registry specification
fix: correct workflow gate
refactor: simplify validation template
```
