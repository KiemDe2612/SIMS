# Runs all tests with coverage and writes an HTML report to TestResults/coverage-report.
# Usage (from the Project_SIMS folder): ./scripts/coverage.ps1
$ErrorActionPreference = "Stop"
$results = Join-Path $PSScriptRoot "../TestResults"
if (Test-Path $results) { Remove-Item $results -Recurse -Force }

dotnet test SIMS.sln --settings coverlet.runsettings --collect:"XPlat Code Coverage" --results-directory $results

if (-not (Get-Command reportgenerator -ErrorAction SilentlyContinue)) {
    dotnet tool install --global dotnet-reportgenerator-globaltool
}
reportgenerator "-reports:$results/**/coverage.cobertura.xml" "-targetdir:$results/coverage-report" "-reporttypes:Html;MarkdownSummaryGithub;TextSummary"
Get-Content "$results/coverage-report/Summary.txt"
