# ADR-0006: Usar PostgreSQL para persistencia

- Estado: Aceptado
- Fecha: 2026-12-10
- Aprobado por: Mark

## Contexto

El piloto Agent Registry necesita persistencia relacional para agentes, estados y auditoría administrativa. El proyecto adopta PostgreSQL como motor objetivo.

## Decisión

Usar PostgreSQL para la persistencia del Agent Registry y mantener el dominio independiente del motor mediante puertos y adaptadores. EF Core podrá utilizarse en infraestructura, sin filtrarse al dominio.

## Consecuencias

- Se requiere validar la versión de PostgreSQL y el proveedor EF Core antes de implementar.
- Las migraciones y pruebas de integración deben ejecutarse contra PostgreSQL.
- La configuración de conexión debe permanecer fuera del repositorio y no contener secretos.

## Alternativas descartadas

- Un motor propietario alternativo: no es el motor objetivo de este proyecto.
- SQLite: útil para pruebas simples, pero no representa suficientemente el entorno relacional previsto para el piloto.
