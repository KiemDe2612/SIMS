# Runs all tests with coverage and writes the evidence files to Docs/Asm2/evidence.
# Needs Python 3 (https://www.python.org). Usage, from the Project_SIMS folder:  ./scripts/run-tests-with-evidence.ps1
$ErrorActionPreference = "Stop"
$python = if (Get-Command python -ErrorAction SilentlyContinue) { "python" } else { "py" }
& $python (Join-Path $PSScriptRoot "run_tests_with_evidence.py")
