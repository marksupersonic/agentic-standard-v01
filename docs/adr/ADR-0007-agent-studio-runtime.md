# ADR-0007: Límites iniciales del runtime de Agent Studio

- Estado: Propuesto
- Fecha: 2026-12-10
- Aprobador requerido: Mark

## Contexto

MakBot Agent Studio necesita coordinar ejecuciones sin permitir auto-aprobación, acceso productivo ni escape del workspace. La spec deja cuatro preguntas abiertas que deben resolverse antes de implementar.

## Decisión propuesta

- La aprobación identifica a una persona mediante un `actorId` proporcionado por el host autenticado; el runtime no acepta al agente como aprobador.
- El primer `IAgentRunner` será un proceso local aislado detrás de una allowlist; la integración con proveedores queda fuera del primer corte.
- Evidencias y logs tendrán retención configurable, con un valor inicial de 30 días, sin secretos ni prompts privados.
- La API requerirá un principal autenticado proporcionado por el host; el mecanismo concreto de autenticación se decidirá antes de exponerla fuera del entorno de desarrollo.

## Consecuencias

La implementación inicial será secuencial, limitada a tres iteraciones por gate y sin acceso a producción. T001 debe resolver y aceptar formalmente estas decisiones antes de iniciar el runtime.

## Estado de aprobación

Este ADR permanece propuesto hasta la aprobación humana explícita.
