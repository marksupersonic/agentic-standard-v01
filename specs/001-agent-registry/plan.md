# Plan: Agent Registry

## Especificación relacionada

[`spec.md`](spec.md)

## Diseño propuesto

Aplicar Clean Architecture con un dominio independiente de ASP.NET Core, EF Core, PostgreSQL y proveedores de IA.

### Dominio

- `Agent`: identidad, versión, rol, capacidades, permisos y estado.
- `AgentStatus`: `inactive` y `active` como estados mínimos.
- Reglas de validación y transiciones de estado.
- Errores de dominio para duplicados, datos inválidos y transiciones no permitidas.

### Aplicación

- `CreateAgent`.
- `GetAgent`.
- `ListAgents`.
- `UpdateAgentMetadata`.
- `ActivateAgent`.
- `DeactivateAgent`.

Los casos de uso dependerán de puertos de repositorio y auditoría. No conocerán HTTP, EF Core ni PostgreSQL.

### Adaptadores

- API HTTP para exponer los casos de uso.
- Persistencia mediante EF Core detrás de una abstracción.
- Adaptador de auditoría sin secretos.

### Infraestructura

- PostgreSQL como base de datos relacional para el piloto.
- Migración inicial revisable.
- Configuración no sensible mediante el mecanismo del entorno.

## Contrato

El contrato inicial está en [`contracts/agent-registry.yaml`](contracts/agent-registry.yaml). Deberá versionarse junto con la implementación.

## Validación

- Unitarias: reglas de dominio, validación y transiciones.
- Integración: persistencia y adaptador HTTP.
- Arquitectura: independencia del dominio.
- Aceptación: cada criterio de `spec.md` recibe `pass`, `fail` o `blocked`.

## Riesgos

- Fijar .NET 10 sin confirmar disponibilidad; registrar la decisión en un ADR.
- Confundir permisos declarativos con enforcement real; el runtime debe hacerlos cumplir.
- Introducir autenticación o secretos antes de tener un modelo aprobado.
