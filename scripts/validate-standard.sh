#!/usr/bin/env bash
set -euo pipefail

ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$ROOT_DIR"

required_files=(
  "PLAN.md"
  "AGENTS.md"
  "README.md"
  ".specify/memory/constitution.md"
  "docs/architecture.md"
  "docs/tool-versions.md"
  "docs/validation-report.md"
)

for file in "${required_files[@]}"; do
  test -s "$file" || { echo "FAIL missing or empty: $file"; exit 1; }
done

test "$(find agents -maxdepth 1 -type f -name '*.md' | wc -l | tr -d ' ')" -eq 5
test "$(find standards -maxdepth 1 -type f -name '*.md' | wc -l | tr -d ' ')" -eq 5
test "$(find workflows -maxdepth 1 -type f -name '*.yaml' | wc -l | tr -d ' ')" -eq 3
test "$(find templates -maxdepth 1 -type f -name '*.md' | wc -l | tr -d ' ')" -eq 5
test "$(find docs/adr -maxdepth 1 -type f -name 'ADR-*.md' | wc -l | tr -d ' ')" -eq 7

for principle in \
  "Specification First" \
  "Clean Architecture" \
  "Human Governance" \
  "Provider Independence"; do
  rg -q "$principle" PLAN.md .specify/memory/constitution.md || {
    echo "FAIL missing principle: $principle"
    exit 1
  }
done

for adr in docs/adr/ADR-*.md; do
  rg -q '^[-] Estado: (Aceptado|Propuesto)$' "$adr" || {
    echo "FAIL ADR has invalid state: $adr"
    exit 1
  }
  if rg -q '^[-] Estado: Aceptado$' "$adr"; then
    rg -q '^[-] Aprobado por: Mark$' "$adr" || {
      echo "FAIL accepted ADR approver missing: $adr"
      exit 1
    }
  else
    rg -q '^[-] Aprobador requerido: Mark$' "$adr" || {
      echo "FAIL proposed ADR required approver missing: $adr"
      exit 1
    }
  fi
done

git diff --check
echo "PASS: MakBot Agentic Standard documentary validation"
