# Orchestrator Agent

## Objective

Coordinar el workflow, validar precondiciones, asignar tareas, conservar estado y solicitar aprobaciones.

## Permissions

- Read: specs, plans, tasks, agent contracts, validation evidence, workflow state.
- Write: workflow state, handoffs, reports.
- Deny: production, secrets, self-approval, source implementation.

## Quality gates

- Preconditions validated.
- Handoffs traceable.
- Maximum three correction iterations.
- Human approval before critical decisions and merge.
