$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$env:DOTNET_ROOT = Join-Path $env:LOCALAPPDATA "dotnet"
$env:Path = "$env:DOTNET_ROOT;$env:USERPROFILE\.dotnet\tools;$env:Path"

Set-Location $root
dotnet build "$root\DropShot.sln" -c Release

$managerOut = Join-Path $root "src\DropShot.ModManager\bin\Release\net8.0-windows"
$pluginOut = Join-Path $root "src\DropShot.Plugin\bin\Release\net472"
$pluginsDir = Join-Path $managerOut "plugins"
New-Item -ItemType Directory -Force -Path $pluginsDir | Out-Null
Copy-Item (Join-Path $pluginOut "DropShot.Plugin.dll") $pluginsDir -Force
Copy-Item (Join-Path $pluginOut "DropShot.Core.dll") $pluginsDir -Force
if (Test-Path (Join-Path $pluginOut "Newtonsoft.Json.dll")) {
  Copy-Item (Join-Path $pluginOut "Newtonsoft.Json.dll") $pluginsDir -Force
}

$dist = Join-Path $root "dist\DropShot"
if (Test-Path $dist) { Remove-Item $dist -Recurse -Force }
New-Item -ItemType Directory -Force -Path $dist | Out-Null
Copy-Item (Join-Path $managerOut "*") $dist -Recurse -Force
Copy-Item (Join-Path $root "README.md") $dist -Force

Write-Host ""
Write-Host "Build complete."
Write-Host "Run: $dist\DropShot.exe"
