# Registro de aprobación: ADR-0007

- Artefacto aprobado: [`ADR-0007-agent-studio-runtime.md`](../adr/ADR-0007-agent-studio-runtime.md)
- Aprobador: Mark
- Fecha: 2026-12-10
- Decisión: Aprobado
- Alcance: límites iniciales, sandbox, allowlist, aprobación humana, retención y seguridad del runtime de Agent Studio.
- Evidencia de aprobación: instrucción explícita del responsable en la conversación de Codex: “apruebala”.
- Commit que registra la decisión: `760d8eb`

## Condiciones

- No auto-aprobación de agentes.
- Sin acceso a producción.
- Máximo de tres iteraciones por quality gate.
- La implementación debe respetar el sandbox, la allowlist y la exclusión de secretos definida en el ADR.
