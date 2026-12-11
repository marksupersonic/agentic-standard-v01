# Tareas: MakBot Agent Studio mínimo

## Especificación y dominio

- [x] T001 Obtener aprobación verificable de `spec.md` y del ADR-0007.
- [x] T002 Crear ADR de runtime y modelo de ejecución.
- [x] T003 Implementar estados, transiciones y errores de dominio. Evidencia: `dotnet test tests/MakBot.AgentStudio.Domain.Tests -m:1` con SDK .NET 11.0.100, siete casos aprobados en `4dfc77f`. Véase el [reporte de validación](validation-report.md). La aplicación deberá obtener la identidad humana del host autenticado al integrar las aprobaciones.
- [ ] T004 Implementar proyectos, ejecuciones, gates, aprobaciones y evidencias.
- [ ] T005 Añadir pruebas unitarias de dominio.

## Aplicación y adaptadores

- [ ] T006 Implementar puertos y casos de uso del runtime.
- [ ] T007 Integrar descubrimiento de agentes activos.
- [ ] T008 Implementar persistencia PostgreSQL y migración.
- [ ] T009 Implementar API de supervisión.
- [ ] T010 Implementar sanitización de logs y allowlist de herramientas.
- [ ] T011 Añadir pruebas de integración de API y persistencia.

## Quality gates y cierre

- [ ] T012 Ejecutar build, pruebas, arquitectura y seguridad.
- [ ] T013 Completar reporte de validación por criterio.
- [ ] T014 Obtener revisión humana y merge.

## Definition of Done

- [ ] No existe transición inválida sin rechazo explícito.
- [ ] No existe auto-aprobación.
- [ ] No existe acceso a producción.
- [ ] Cada ejecución tiene evidencia y logs sanitizados.
- [ ] Todos los criterios de aceptación tienen `pass` o excepción aprobada.
