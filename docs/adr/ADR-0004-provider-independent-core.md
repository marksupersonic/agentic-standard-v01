# ADR-0004: Núcleo independiente del proveedor de IA

- Estado: Aceptado
- Fecha: 2026-12-09
- Aprobado por: usuario responsable del proyecto

## Decisión

Los proveedores se integran mediante puertos y adaptadores; el dominio no los referencia directamente.

## Consecuencia

Se reduce el acoplamiento, a cambio de definir contratos de integración explícitos.
