# Reporte de validación de Agent Studio mínimo

**Estado:** En curso

La tabla sigue el orden de los criterios de la [spec 002](spec.md#criterios-de-aceptación). `BLOCKED` indica que falta implementación o evidencia para validar el criterio completo.

## Criterios de aceptación

| Criterio | Resultado | Evidencia o tarea pendiente |
|---|---|---|
| CA-01 Se puede crear y consultar un proyecto. | BLOCKED | T004, T006 y T009. |
| CA-02 Se puede crear una ejecución con un agente activo. | BLOCKED | T006 y T007. Verificar el alta de una ejecución con un agente elegible. |
| CA-03 Se rechaza un agente inexistente o inactivo. | BLOCKED | T007. Probar ambos rechazos y registrar la evidencia también en el [reporte de la spec 001](../001-agent-registry/validation-report.md). |
| CA-04 Las transiciones válidas funcionan y las inválidas fallan. | PASS | T003. `dotnet test tests/MakBot.AgentStudio.Domain.Tests -m:1` con SDK .NET 11.0.100 sobre `4dfc77f` dio siete pruebas aprobadas. [Revisión del commit](https://github.com/marksupersonic/agentic-standard-v01/pull/15#pullrequestreview-6307116997) |
| CA-05 Un quality gate fallido bloquea la ejecución. | BLOCKED | T004 y T006. Verificar que el fallo impide avanzar. |
| CA-06 `AwaitingApproval` requiere una aprobación humana identificada. | BLOCKED | T003 valida un identificador no vacío. T006 y T009 deben verificar que la identidad provenga del host autenticado. |
| CA-07 Cancelar una ejecución conserva la evidencia. | BLOCKED | T003 verifica la transición de cancelación. T004, T008 y T011 deben verificar que la evidencia se conserve. |
| CA-08 Los logs resumidos excluyen secretos. | BLOCKED | T010 y T012. Falta verificar la sanitización. |
| CA-09 El runtime no permite auto-aprobación ni acceso a producción. | BLOCKED | T006, T009, T010 y T012. Falta evidencia de ambos controles. |
| CA-10 Existen pruebas de dominio, aplicación y API proporcionales. | BLOCKED | T003 aporta pruebas de dominio. El conjunto se verificará al completar T005, T011 y T012. |

## Cierre

[T013](tasks.md) permanece abierta hasta completar el reporte con evidencia de los resultados finales. El cierre de la fase requiere cumplir la definición de terminado y registrar la revisión humana en T014.
