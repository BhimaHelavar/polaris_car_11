<#
 Runs the same checks as CI. Run this before every push.
 Usage:  ./scripts/check.ps1            (everything)
         ./scripts/check.ps1 -SkipClient (back end only)
#>
param([switch]$SkipClient)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
Set-Location $root

function Step($name, [scriptblock]$action) {
    Write-Host "`n==> $name" -ForegroundColor Cyan
    & $action
    if ($LASTEXITCODE -ne 0) { throw "$name failed" }
}

$env:CI = 'true'   # turns warnings into errors, same as the pipeline

Step 'Format check'  { dotnet format Car.slnx --verify-no-changes --verbosity minimal }
Step 'Build'         { dotnet build Car.slnx -c Release --nologo }
Step 'Tests'         { dotnet test Car.slnx -c Release --no-build --nologo }

if (-not $SkipClient) {
    Push-Location client
    try {
        Step 'Client install' { npm ci }
        Step 'Client lint'    { npm run lint }
        Step 'Client test'    { npm run test:ci }
        Step 'Client build'   { npm run build }
    } finally { Pop-Location }
}

Write-Host "`nAll checks passed." -ForegroundColor Green
