<# Fixes formatting for both the back end and the client. #>
$root = Split-Path -Parent $PSScriptRoot
Set-Location $root
dotnet format Car.slnx
Push-Location client
npm run format
Pop-Location
