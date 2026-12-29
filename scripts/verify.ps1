[CmdletBinding()]
param(
    [string]$Configuration = "Release",
    [string]$RimWorldDir = $env:ABYSMALSECURITY_RIMWORLD_DIR
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
Set-Location $root

$props = @()
if (-not [string]::IsNullOrWhiteSpace($RimWorldDir)) {
    $props += "-p:RimWorldDir=$RimWorldDir"
}

$frameworkRoot = [System.IO.Path]::GetFullPath((Join-Path $root "..\AbysmalFramework"))
$frameworkProject = Join-Path $frameworkRoot "Source\Abysmal.Framework.csproj"
$frameworkAssembly = Join-Path $frameworkRoot "Assemblies\Abysmal.Framework.dll"

if (-not (Test-Path -LiteralPath $frameworkRoot -PathType Container)) {
    Write-Host "Error: sibling AbysmalFramework directory missing at '$frameworkRoot'. Cannot build the framework dependency." -ForegroundColor Red
    exit 1
}
if (-not (Test-Path -LiteralPath $frameworkProject -PathType Leaf)) {
    Write-Host "Error: sibling Abysmal Framework project missing at '$frameworkProject'. Cannot build the framework dependency." -ForegroundColor Red
    exit 1
}

Write-Host "Building sibling Abysmal Framework ($Configuration)..."
dotnet build $frameworkProject -c $Configuration @props
if ($LASTEXITCODE -ne 0) {
    Write-Host "Error: sibling Abysmal Framework build failed with exit code $LASTEXITCODE." -ForegroundColor Red
    exit $LASTEXITCODE
}
if (-not (Test-Path -LiteralPath $frameworkAssembly -PathType Leaf)) {
    Write-Host "Error: sibling Abysmal Framework build finished but '$frameworkAssembly' is still missing." -ForegroundColor Red
    exit 1
}

Write-Host "Building Abysmal Security ($Configuration)..."
dotnet build "Source\Abysmal.Security\Abysmal.Security.csproj" -c $Configuration @props
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

Write-Host "Running tests..."
dotnet run --project "Tests\Abysmal.Security.Tests\Abysmal.Security.Tests.csproj" -c $Configuration @props | Tee-Object -Variable testOutput | Out-Host
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
if ($testOutput -notcontains "All Abysmal Security tests passed.") {
    Write-Host "Error: console tests exited 0 without the required marker 'All Abysmal Security tests passed.'." -ForegroundColor Red
    exit 1
}

Write-Host "Verifying localization..."
& (Join-Path $PSScriptRoot "verify-localization.ps1") -Root $root
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

$bundledFramework = Join-Path $root "Assemblies\Abysmal.Framework.dll"
if (Test-Path -LiteralPath $bundledFramework -PathType Leaf) {
    Write-Host "Error: bundled Abysmal.Framework.dll found at '$bundledFramework'. Do not copy the framework assembly into this workspace; the project reference must stay Private=false." -ForegroundColor Red
    exit 1
}

Write-Host "Verification passed."
