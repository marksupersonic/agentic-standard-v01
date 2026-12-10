# Plan: MakBot Agent Studio mínimo

## Especificación relacionada

[`spec.md`](spec.md)

## Arquitectura

Mantener Clean Architecture y reutilizar el Agent Registry como puerto de descubrimiento. El runtime no dependerá directamente de un proveedor de modelos.

### Dominio

- `StudioProject`.
- `Execution`.
- `ExecutionState` y transiciones válidas.
- `QualityGateResult`.
- `Approval`.
- `EvidenceRecord`.

### Aplicación

- Crear proyecto.
- Solicitar ejecución.
- Avanzar ejecución sólo si el gate actual pasa.
- Solicitar aprobación humana.
- Aprobar, rechazar o cancelar.
- Consultar estado y evidencias.

### Puertos

- `IAgentCatalog`.
- `IExecutionRepository`.
- `IApprovalService`.
- `IEvidenceStore`.
- `IAgentRunner`.

`IAgentRunner` será un adaptador; el dominio no conocerá Codex, OpenAI, Anthropic ni otro proveedor.

Los cambios críticos son los definidos en `spec.md`; requieren aprobación humana. El límite de corrección es de tres iteraciones por quality gate. El runner debe ejecutarse en un sandbox con allowlist de herramientas y rutas.

### Infraestructura

Persistencia relacional en PostgreSQL, API ASP.NET Core y logs estructurados filtrados. La ejecución real de herramientas queda detrás de un sandbox y una allowlist.

## Quality gates

- Build sin errores ni warnings críticos.
- Pruebas de transiciones de estado.
- Pruebas de permisos y agentes activos.
- Pruebas de aprobación y bloqueo.
- Pruebas de sanitización de logs.
- Pruebas de API y persistencia.
