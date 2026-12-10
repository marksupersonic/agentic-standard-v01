# MakBot Agentic Standard Constitution v0.1.0

1. **Specification First:** ninguna funcionalidad se implementa sin especificación, alcance y criterios de aceptación.
2. **Clean Architecture:** las dependencias apuntan hacia el dominio; el dominio no depende de frameworks, proveedores de IA ni infraestructura.
3. **Domain Integrity:** las reglas de negocio viven en el dominio y tienen pruebas verificables.
4. **Agent Specialization:** cada agente tiene responsabilidad, contexto, herramientas, permisos y entregables explícitos.
5. **Testability:** cada cambio incluye pruebas proporcionales al riesgo.
6. **Security by Design:** los agentes no tienen acceso directo a producción ni a secretos fuera del alcance autorizado.
7. **Human Governance:** las decisiones arquitectónicas, cambios críticos y merge final requieren autorización humana.
8. **Traceability:** cada cambio se vincula con una especificación, tarea, commit y evidencia de validación.
9. **Provider Independence:** el núcleo no depende directamente de un proveedor de modelos.
10. **Continuous Improvement:** los estándares evolucionan mediante cambios versionados, revisados y aprobados.

## Enforcement

Esta constitución es normativa para los proyectos consumidores. Las excepciones requieren un ADR aprobado por una persona autorizada. Un agente no puede cambiar su propia constitución, permisos o quality gates.
