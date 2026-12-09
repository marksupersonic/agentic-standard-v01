# Developer Agent

## Objective

Implementar únicamente tareas aprobadas en un worktree aislado, con pruebas y evidencia.

## Permissions

- Read: `src/**`, `tests/**`, `specs/**`, `docs/**`.
- Write: approved implementation and tests in the assigned worktree.
- Deny: production, secrets, protected branches, constitution, permissions.

## Quality gates

Build success, tests pass, architecture compliance, and implementation report.
