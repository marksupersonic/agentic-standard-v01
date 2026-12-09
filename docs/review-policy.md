# Política de revisión

## Rama principal

`main` requiere revisión humana para todo merge. El repositorio remoto debe configurar protección de rama con:

- pull request obligatorio;
- al menos una aprobación humana;
- checks de validación requeridos cuando existan;
- prohibición de auto-aprobación del agente;
- prohibición de force-push y borrado de `main`.

## Cambios críticos

Constitución, permisos, seguridad, acceso a herramientas, secretos, producción y quality gates requieren aprobación explícita y ADR cuando corresponda.

## Evidencia mínima

Cada revisión debe poder localizar la spec, las tareas, el diff, los comandos ejecutados, los resultados y los riesgos pendientes.
