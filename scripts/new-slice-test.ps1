<# Prints the commands a slice owner runs for fast feedback on their own slice only.
   Usage: ./scripts/new-slice-test.ps1 Workflow #>
param([Parameter(Mandatory)][ValidateSet('Access','Raise','Workflow','Evidence','Activity')][string]$Slice)
$root = Split-Path -Parent $PSScriptRoot
dotnet test "$root/tests/Car.$Slice.Tests" --nologo
dotnet test "$root/tests/Car.Architecture.Tests" --nologo
