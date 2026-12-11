# Especificación: MakBot Agent Studio mínimo

**ID:** 002
**Estado:** Aprobada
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

## No alcance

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
8. El límite inicial es de tres iteraciones de corrección por quality gate.
9. Un cambio crítico incluye constitución, permisos, seguridad, acceso a producción, integración de herramientas o merge.
10. El sandbox aplica una allowlist de herramientas y rutas; la declaración documental no sustituye el enforcement.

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

## Riesgos

- Una identidad de aprobación mal validada permitiría auto-aprobación o suplantación.
- Un runner local sin aislamiento podría modificar archivos fuera del workspace.
- Logs o evidencias demasiado detallados podrían filtrar secretos o prompts privados.
- La API sin autenticación fuerte podría permitir cambiar estados o aprobar ejecuciones.

## Decisiones del ADR-0007

- El host autenticado proporciona el `actorId` de la persona que aprueba la ejecución.
- El primer `IAgentRunner` será un proceso local aislado con una allowlist.
- La retención de evidencias y logs resumidos será configurable, con un valor inicial de 30 días.
- La API de supervisión requiere un principal autenticado proporcionado por el host.

El mecanismo concreto de autenticación se decidirá antes de exponer la API fuera del entorno de desarrollo. [ADR-0007](../../docs/adr/ADR-0007-agent-studio-runtime.md)

## Aprobación

La spec y el ADR-0007 fueron aprobados; la implementación puede comenzar respetando sus límites.

- Aprobador: macosfetabasco
- Fecha: 2026-12-10
- Evidencia: [review 6289072100](https://github.com/marksupersonic/agentic-standard-v01/pull/14#pullrequestreview-6289072100)
