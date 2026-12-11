# Agent instructions

## Source of truth

Read `PLAN.md` and `.specify/memory/constitution.md` before changing project files. Work only on approved tasks supported by a specification.

## Required workflow

1. Inspect the repository and current status.
2. Create or update the relevant specification, plan, and tasks.
3. Record architectural decisions in `docs/adr/`.
4. Make the smallest change in an isolated worktree when implementation begins.
5. Run the applicable validation gates and record evidence.
6. Al aprobar una especificación, actualiza su estado en `spec.md` y enlaza la evidencia verificable de aprobación humana para la revisión correspondiente.
7. Antes de marcar una fase como completada en `PLAN.md`, verifica que `spec.md`, `tasks.md` y el reporte de validación reflejen el mismo estado de avance. Registra el resultado de cada criterio de aceptación y enlaza la evidencia de cualquier excepción aprobada.

## Safety boundaries

- Never put credentials or sensitive data in prompts, logs, commits, or artifacts.
- Do not modify the constitution, permissions, security gates, or protected branches autonomously.
- Do not access production systems in the MVP.
- Stop and request human approval for significant scope or architecture changes.

## Language

Operational documentation is Spanish. Code identifiers, YAML keys, and technical artifact names may use English.
