# Especificación: Agent Registry

**ID:** 001  
**Estado:** Aprobada
**Versión:** 0.1.0

## Problema

El runtime necesita un catálogo consistente para descubrir agentes disponibles, conocer sus capacidades y aplicar sus permisos antes de iniciar una ejecución.

## Objetivo

Construir un registro mínimo de agentes que permita administrar su identidad, versión, rol, capacidades, permisos y estado sin ejecutar todavía workflows ni llamadas a modelos.

## Alcance

- Crear un agente.
- Consultar un agente por identificador.
- Listar agentes.
- Actualizar metadatos autorizados.
- Activar y desactivar un agente.
- Mostrar nombre, versión, rol, capacidades, permisos y estado.
- Rechazar identificadores duplicados y datos inválidos.
- Mantener trazabilidad de las operaciones administrativas.

## Fuera de alcance

- Ejecución de agentes.
- Orquestación de workflows.
- Integración con proveedores de modelos.
- Secretos, credenciales o prompts privados.
- Auto-registro por parte de un agente.
- Acceso a producción.
- UI completa de Agent Studio.

## Reglas de negocio

1. El identificador es obligatorio, único y estable.
2. La versión debe seguir Semantic Versioning o una versión `draft` explícita.
3. Un agente nuevo se crea `inactive` hasta su activación autorizada.
4. Un agente inactivo no puede seleccionarse para ejecución.
5. Un agente debe declarar rol, capacidades y permisos.
6. Los permisos son declarativos y no sustituyen el enforcement del runtime o sandbox.
7. Desactivar un agente no borra su historial ni su definición.
8. Ninguna operación acepta secretos como parte del registro.

## Criterios de aceptación

- [x] CA-01 Se puede crear un agente válido y recuperar su definición.
- [x] CA-02 Un identificador duplicado produce un error de dominio verificable.
- [x] CA-03 Se puede listar y consultar agentes sin exponer secretos.
- [x] CA-04 Se puede actualizar sólo metadata autorizada.
- [x] CA-05 Activar y desactivar cambia el estado y queda trazable.
- [ ] CA-06 Un agente inactivo no aparece como elegible para ejecución.
- [x] CA-07 Las reglas de validación tienen pruebas unitarias.
- [x] CA-08 La persistencia y el adaptador tienen pruebas de integración proporcionales.
- [x] CA-09 La arquitectura mantiene las dependencias dirigidas hacia el dominio.

## Riesgos y preguntas abiertas

- Confirmar stack del piloto: .NET 10/11, ASP.NET Core, EF Core y PostgreSQL.
- Definir mecanismo de identidad y autorización administrativa.
- Definir si las capacidades son texto libre o un catálogo versionado.
- Definir el formato de auditoría sin almacenar datos sensibles.

## Aprobación

La especificación fue aprobada y fusionada en el [PR #4](https://github.com/marksupersonic/agentic-standard-v01/pull/4). El [reporte de validación](validation-report.md) registra la evidencia y los pendientes.
