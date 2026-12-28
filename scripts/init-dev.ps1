# Creates this machine's development secrets. Safe to re-run: existing files are left alone.
param([string]$AdminEmail = "admin@businesssquare.local")
$ErrorActionPreference = "Stop"
$root = Split-Path $PSScriptRoot -Parent
$envFile = Join-Path $root ".env"
$settingsFile = Join-Path $root "src/Hosts/BusinessSquare.Api/appsettings.Development.local.json"

if ((Test-Path $envFile) -or (Test-Path $settingsFile)) {
    Write-Output "Development secrets already exist; nothing changed."
    exit 0
}

function New-Secret([int]$bytes) {
    $buffer = New-Object byte[] $bytes
    $rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
    $rng.GetBytes($buffer)
    $rng.Dispose()
    return [Convert]::ToBase64String($buffer).Replace("+", "x").Replace("/", "y").TrimEnd("=")
}

# 127.0.0.1, not localhost: Windows tries IPv6 first, where the container does not listen, and each connection stalls.
$databasePassword = New-Secret 24
$settings = [ordered]@{
    ConnectionStrings = @{ Default = "Host=127.0.0.1;Port=5434;Database=businesssquare;Username=businesssquare;Password=$databasePassword" }
    Jwt = @{ Secret = New-Secret 48 }
    AdminSeed = [ordered]@{ Email = $AdminEmail; Password = "Bs1!" + (New-Secret 12) }
}
$utf8 = New-Object System.Text.UTF8Encoding $false
[IO.File]::WriteAllText($envFile, "POSTGRES_PASSWORD=$databasePassword`n", $utf8)
[IO.File]::WriteAllText($settingsFile, ($settings | ConvertTo-Json), $utf8)
Write-Output "Created .env and appsettings.Development.local.json."
Write-Output "The first admin's email and password are in $settingsFile"
