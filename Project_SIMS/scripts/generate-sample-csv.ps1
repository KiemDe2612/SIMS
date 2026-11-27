# Generates a student CSV for the import demo.
# Usage (from Project_SIMS): ./scripts/generate-sample-csv.ps1 -Rows 10000 -Out Docs/Asm2/sample-data/students-10000.csv
param(
    [int]$Rows = 10000,
    [string]$Out = "Docs/Asm2/sample-data/students-10000.csv"
)
$random = [System.Random]::new(12345)
$departments = @("SE", "BA", "GD")
$lines = [System.Collections.Generic.List[string]]::new()
$lines.Add("StudentId,FirstName,LastName,Email,DateOfBirth,Address,DepartmentCode")
for ($i = 1; $i -le $Rows; $i++) {
    $id = "GN{0:D5}" -f $i
    $birth = "{0}-{1:D2}-{2:D2}" -f $random.Next(2000, 2006), $random.Next(1, 13), $random.Next(1, 29)
    $lines.Add("$id,Student$i,Sample,$($id.ToLower())@sample.local,$birth,`"$($random.Next(1, 100)) Sample Street, Hanoi`",$($departments[$i % 3])")
}
New-Item -ItemType Directory -Force -Path (Split-Path $Out) | Out-Null
[System.IO.File]::WriteAllLines($Out, $lines, [System.Text.UTF8Encoding]::new($false))
Write-Host "Wrote $Rows rows to $Out"
