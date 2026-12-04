<# Starts the API (https://localhost:5001). In a second terminal run: cd client; npm start #>
$root = Split-Path -Parent $PSScriptRoot
dotnet run --project "$root/src/Car.Web" --launch-profile https
