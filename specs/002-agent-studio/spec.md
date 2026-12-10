# Especificación: MakBot Agent Studio mínimo

**ID:** 002  
**Estado:** Propuesta  
**Versión:** 0.1.0

## Problema

El Agent Registry define agentes, pero aún no existe una aplicación supervisable que coordine ejecuciones, aprobaciones y evidencias sin permitir que un agente salte los controles.

## Objetivo

Construir un Agent Studio mínimo para crear proyectos, iniciar ejecuciones secuenciales, aplicar quality gates, solicitar aprobaciones humanas y conservar evidencias no sensibles.

## Alcance

- Crear y consultar proyectos.
- Seleccionar agentes activos del Agent Registry.
- Crear ejecuciones con workflow y tareas aprobadas.
- Mantener estados válidos y transiciones controladas.
- Suspender una ejecución para aprobación humana.
- Registrar evidencias, decisiones y logs resumidos.
- Cancelar ejecuciones pendientes o en curso.
- Rechazar configuraciones con secretos.
- Exponer una API mínima para supervisión.

## Fuera de alcance

- Auto-merge.
- Acceso a producción.
- Concurrencia libre o delegación dinámica.
- Memoria vectorial, Redis, RabbitMQ o microservicios.
- Cliente móvil o interfaz completa.
- Aprendizaje autónomo.
- Modificación autónoma de permisos, constitución o quality gates.

## Estados de ejecución

```text
Requested → Running → AwaitingApproval → Running → Succeeded
                              ├────────→ Failed
Requested/Running/AwaitingApproval → Cancelled
Running → Failed
```

Las transiciones inválidas deben rechazarse como errores de dominio.

## Reglas de negocio

1. Sólo agentes activos pueden ser seleccionados.
2. Una ejecución requiere proyecto, workflow y tareas aprobadas.
3. El Orchestrator no puede aprobar su propia ejecución.
4. Un quality gate fallido bloquea la siguiente transición.
5. La aprobación humana es obligatoria antes de integrar cambios críticos.
6. Los logs no deben contener secretos, prompts privados ni credenciales.
7. Cada transición produce evidencia auditable.

## Criterios de aceptación

- [ ] Se puede crear y consultar un proyecto.
- [ ] Se puede crear una ejecución con un agente activo.
- [ ] Se rechaza un agente inexistente o inactivo.
- [ ] Las transiciones válidas funcionan y las inválidas fallan.
- [ ] Un quality gate fallido bloquea la ejecución.
- [ ] `AwaitingApproval` requiere una aprobación humana identificada.
- [ ] Cancelar una ejecución conserva la evidencia.
- [ ] Los logs resumidos excluyen secretos.
- [ ] El runtime no permite auto-aprobación ni acceso a producción.
- [ ] Existen pruebas de dominio, aplicación y API proporcionales.

## Preguntas abiertas

- ¿Qué identidad o directorio representa a la persona que aprueba una ejecución?
- ¿Cuál será el primer adaptador de `IAgentRunner` para el MVP: proceso local aislado o integración con Codex?
- ¿Qué periodo de retención deben tener evidencias y logs resumidos?
- ¿Qué mecanismo de autenticación tendrá la API de supervisión?

Estas decisiones deben resolverse en T001 y documentarse en un ADR antes de implementar el runtime.

## Aprobación

Requiere revisión y aprobación humana antes de implementar el runtime.
