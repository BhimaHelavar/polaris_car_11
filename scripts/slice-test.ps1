<# Fast feedback for one slice: runs only the tests whose namespace mentions your slice, plus the architecture rules.
   Usage: ./scripts/slice-test.ps1 Workflow #>
param([Parameter(Mandatory)][ValidateSet('Access','Raise','Workflow','Evidence','Activity')][string]$Slice)
$root = Split-Path -Parent $PSScriptRoot
dotnet test "$root/Car.slnx" --nologo --filter "FullyQualifiedName~.$Slice.|FullyQualifiedName~Architecture"
