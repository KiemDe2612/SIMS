# BC00333 - navy-blue - http://localhost:5133 - database SIMSDb_BC00333
# Starts the themed Release build in %USERPROFILE%\sims-runs\BC00333\app (the theme CSS is applied only to that copy).
param([ValidateSet('SqlServer','Csv')][string]$Provider = 'SqlServer')
$run = Join-Path $env:USERPROFILE 'sims-runs\BC00333'
$env:ConnectionStrings__DefaultConnection = 'Server=(localdb)\MSSQLLocalDB;Database=SIMSDb_BC00333;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True;Command Timeout=180'
$env:ASPNETCORE_URLS = 'http://localhost:5133'
$env:ASPNETCORE_ENVIRONMENT = 'Production'
$env:Storage__Provider = $Provider
$env:Storage__CsvDirectory = Join-Path $run 'csv'
$env:Seed__LargeDataset__Enabled = 'false'
sqllocaldb start MSSQLLocalDB | Out-Null
Push-Location (Join-Path $run 'app')
try { dotnet SIMS.Web.dll } finally { Pop-Location }
