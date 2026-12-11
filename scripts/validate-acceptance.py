"""Validate the repository's Markdown convention for acceptance evidence."""

import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
CRITERION = r"CA-[0-9]{2,}"


def require(condition, message):
    if not condition:
        raise ValueError(message)


def section(text):
    parts = text.split("## Criterios de aceptación\n", 1)
    require(len(parts) == 2, "falta la sección de criterios de aceptación")
    return re.split(r"^#{1,2} ", parts[1], maxsplit=1, flags=re.M)[0]


def indexed(items):
    result = {}
    for key, value in items:
        require(key not in result, f"criterio duplicado: {key}")
        result[key] = value
    return result


def approved_exception(report, evidence):
    match = re.search(r"\[[^\]]+\]\(([^()\s]*ADR-[0-9]+-[^()\s]+\.md)\)", evidence)
    if not match:
        return False
    adr = (report.parent / match[1]).resolve()
    return adr.is_file() and adr.parent == ROOT / "docs/adr" and all(
        re.search(pattern, adr.read_text(encoding="utf-8"), re.M)
        for pattern in (r"^- Estado: Aceptado$", r"^- Aprobado por: \S")
    )


def validate(spec, report, completed):
    criteria = []
    for line in section(spec.read_text(encoding="utf-8")).splitlines():
        if not line.strip():
            continue
        match = re.fullmatch(rf"- \[([ x])\] ({CRITERION}) \S.*", line)
        require(match, f"criterio sin ID o con formato inválido: {line}")
        criteria.append((match[2], match[1] == "x"))
    criteria = indexed(criteria)
    require(criteria, "la spec no tiene criterios")
    if not report.is_file():
        require(not completed and not any(criteria.values()), f"falta {report.name}")
        return

    text = report.read_text(encoding="utf-8")
    rows = []
    for line in section(text).splitlines():
        if not line.startswith("|") or line.startswith(("| Criterio |", "|---")):
            continue
        match = re.fullmatch(rf"\| ({CRITERION}) .+? \| (PASS|FAIL|BLOCKED|EXCEPTION) \| (\S.*?) \|", line)
        require(match, f"fila de evidencia inválida: {line}")
        rows.append((match[1], (match[2], match[3])))
    results = indexed(rows)
    require(criteria.keys() == results.keys(),
            f"IDs faltantes: {sorted(criteria.keys() - results.keys())}; IDs extra: {sorted(results.keys() - criteria.keys())}")
    for key, (status, evidence) in results.items():
        if status == "EXCEPTION":
            require(approved_exception(report, evidence), f"{key}: excepción sin enlace a un ADR aceptado")
        satisfied = status in {"PASS", "EXCEPTION"}
        require(criteria[key] == satisfied, f"{key}: casilla y resultado {status} no coinciden")
        require(not completed or satisfied, f"{key}: fase completada con criterio {status}")
    if completed:
        require(re.search(r"^Aprobación de cierre: \[[^\]]+\]\(https://[^\s)]+\)$", text, re.M),
                "falta enlace HTTPS de aprobación humana del cierre")
        tasks = (spec.parent / "tasks.md").read_text(encoding="utf-8")
        require(not re.search(r"^- \[ \] T[0-9]+\b", tasks, re.M), "fase completada con tareas pendientes")


def main():
    phase_specs = {2: "001-agent-registry", 3: "002-agent-studio"}
    checked = set()
    phases = set()
    plan = (ROOT / "PLAN.md").read_text(encoding="utf-8")
    for phase, status, evidence in re.findall(r"^\| (\d+) — [^|]+ \| ([^|]+?) \| (.+) \|$", plan, re.M):
        phase = int(phase)
        require(phase not in phases, f"fase duplicada: {phase}")
        phases.add(phase)
        linked = re.findall(r"\]\((specs/[^/()]+/validation-report\.md)\)", evidence)
        if phase in phase_specs:
            expected = f"specs/{phase_specs[phase]}/validation-report.md"
            require(expected in linked, f"fase {phase}: falta el enlace a {expected}")
        for path in linked:
            report = ROOT / path
            require(report.is_file(), f"fase {phase}: no existe {path}")
            spec = report.with_name("spec.md")
            validate(spec, report, status == "Completada")
            checked.add(spec)
    require(phase_specs.keys() <= phases, "faltan fases con spec en la tabla de PLAN.md")
    for spec in sorted(ROOT.glob("specs/*/spec.md")):
        if spec not in checked:
            validate(spec, spec.with_name("validation-report.md"), False)
    print("PASS: coherencia de criterios y evidencia de cierre")


if __name__ == "__main__":
    try:
        main()
    except (OSError, ValueError) as error:
        sys.exit(f"FAIL regla 7: {error}")
