# Tareas: Agent Registry

## Precondiciones

- [ ] T001 Aprobar `spec.md` y resolver preguntas abiertas de stack. Aprobación registrada en el [PR #4](https://github.com/marksupersonic/agentic-standard-v01/pull/4). Queda pendiente consolidar la decisión del stack.
- [ ] T002 Registrar ADR del stack y persistencia del piloto. La persistencia está documentada en el [ADR-0006](../../docs/adr/ADR-0006-postgresql.md).

## Dominio y aplicación

- [x] T003 Crear entidad `Agent` y value objects necesarios.
- [x] T004 Implementar reglas de validación y errores de dominio.
- [x] T005 Implementar casos de uso CRUD y transiciones de estado.
- [x] T006 Añadir pruebas unitarias de dominio y aplicación.

## Adaptadores e infraestructura

- [x] T007 Crear contratos HTTP y mapeos sin filtrar secretos.
- [x] T008 Implementar persistencia y migración inicial.
- [x] T009 Añadir pruebas de integración de persistencia y API.
- [x] T010 Añadir auditoría administrativa segura.

## Calidad y cierre

- [x] T011 Ejecutar gates de compilación, pruebas, arquitectura y seguridad.
- [x] T012 Completar reporte de validación por criterio de aceptación.
- [x] T013 Obtener revisión humana y merge.

## Definition of Done

- [ ] Todos los criterios de aceptación están en `pass` o tienen excepción aprobada.
- [ ] El dominio no depende de frameworks ni infraestructura.
- [ ] No hay secretos en código, pruebas, logs o configuración versionada.
- [ ] Existe evidencia reproducible de los quality gates.
