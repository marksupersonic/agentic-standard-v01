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

## Coherencia de la validación

Usar IDs estables `CA-01`, `CA-02` y siguientes en la spec y en la tabla de su reporte. Marcar la casilla cuando el resultado sea `PASS` o `EXCEPTION`. Una excepción requiere un enlace relativo al ADR aceptado que la respalda.

Registrar comando, commit y conteo de pruebas en el reporte. En las tareas, enlazar esa evidencia. Para las fases con una spec, enlazar su reporte desde la tabla de estado de `PLAN.md`. Antes de marcar una fase como completada, cerrar sus tareas e incluir en el reporte una línea `Aprobación de cierre: [revisión humana](URL)` con el enlace HTTPS a la evidencia.

El validador documental requiere Python 3 y ripgrep. El chequeo comprueba la estructura del enlace. La identidad del aprobador y el alcance de la aprobación se verifican durante la revisión humana.
