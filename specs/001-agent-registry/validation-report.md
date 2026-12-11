# Reporte de validación: Agent Registry

**Versión:** 0.1.0  
**Fecha:** 2026-12-10  
**Estado:** cierre pendiente de validación

## Quality gates

| Gate | Resultado | Evidencia |
|---|---|---|
| Validación documental | PASS | `bash scripts/validate-standard.sh` |
| Compilación | PASS | `dotnet build MakBot.AgentRegistry.sln -m:1` sin warnings ni errores |
| Pruebas | PASS | 7 pruebas aprobadas con `.env` |
| Integración PostgreSQL | PASS | Round-trip contra la conexión configurada |
| Dirección de dependencias | PASS | Dominio sin referencias a infraestructura o API |
| Secretos en artefactos | PASS | La conexión se lee desde entorno; no se versionan secretos |
| Registro sin campos de credenciales | PASS | Contrato y modelo no incluyen campos de credenciales |

## Criterios de aceptación

| Criterio | Resultado | Evidencia o pendiente |
|---|---|---|
| CA-01 Crear y recuperar agente | PASS | Servicio, repositorio y prueba de integración |
| CA-02 Rechazar identificador duplicado | PASS | `AgentRegistryServiceTests.Create_rejects_duplicate_identifier` |
| CA-03 Listar y consultar sin secretos | PASS | API y repositorio; revisar contrato durante PR |
| CA-04 Actualizar metadata autorizada | PASS | `AgentRegistryServiceTests.Update_changes_authorized_metadata` |
| CA-05 Activar y desactivar con trazabilidad | PASS | Integración y `AgentRegistryServiceTests.Deactivate_returns_agent_to_inactive_state` |
| CA-06 Excluir agentes inactivos de la selección para ejecución | BLOCKED | El piloto registra el estado. La evidencia de selección queda pendiente de la integración con el catálogo activo de Agent Studio (T007 de la spec 002). |
| CA-07 Pruebas unitarias de reglas | PASS | 3 pruebas unitarias de dominio |
| CA-08 Persistencia y adaptadores | PASS | Migración y prueba de integración PostgreSQL |
| CA-09 Dependencias hacia el dominio | PASS | Comprobación de referencias de proyecto |

## Decisión

El [PR #13](https://github.com/marksupersonic/agentic-standard-v01/pull/13) registró el cierre original. La Fase 2 vuelve a estar en curso porque falta verificar que un agente inactivo quede excluido de la selección para ejecución. La evidencia de T007 se registrará en este reporte y en el [reporte de Agent Studio](../002-agent-studio/validation-report.md) antes del cierre de ambas fases.
