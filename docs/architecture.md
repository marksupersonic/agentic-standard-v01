# Arquitectura del estándar

El núcleo conceptual es independiente de proveedores de modelos y se organiza en capas:

1. **Constitution Core:** principios, políticas y restricciones.
2. **Agent Domain:** agentes, specs, tareas, estados, contratos y evidencias.
3. **Agent Application:** workflows, handoffs, reintentos y quality gates.
4. **Tool Adapters:** modelos, Codex, Spec Kit, Git, MCP y CI.
5. **Infrastructure:** persistencia, sandbox, mensajería, observabilidad y secretos.

Las dependencias apuntan hacia el núcleo. En el MVP los workflows son secuenciales, deterministas y con aprobación humana para decisiones críticas.
