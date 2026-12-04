# deploy-local.ps1 — Maintainer-only local deployment helper (Windows).
#
# WARNING: This script is NOT part of the released mod and is useless to players.
# It depends on the maintainer's local RimWorld install layout and the rimworld-build
# MCP client. It does not upload anything to the Workshop; publishing is done in-game.
#
# Prerequisite: close the running RimWorld instance first so the DLL is not locked.
# The script never force-closes the game.
#
# The BuildDll default below points at one local build output; pass -BuildDll to
# match the current `build_mod` output directory after each rebuild.

[CmdletBinding()]
param(
    [string]$BuildDll = 'E:\RimWorld\_State\build\out_20261204_014643\Map Quest Marker.dll',
    [string]$TargetModDir = 'E:\RimWorld\1.7\Mods\MICVCHAN_MapQuestMarker',
    [string]$ProjectRoot = 'E:\RimWorld\ModsDev\Map Quest Marker',
    [string]$McpClient = 'E:\RimWorld\_State\mcp_client.py',
    [string]$Version = '1.7'
)

$ErrorActionPreference = 'Stop'

# 1. Lock check: only block the 1.7 instance; a 1.6 process does not affect it.
$proc = Get-Process -Name 'RimWorld*' -ErrorAction SilentlyContinue |
    Where-Object { $_.Path -like '*\1.7\RimWorld.exe' }
if ($proc)
{
    Write-Host "[deploy] RimWorld 1.7 is running (PID $($proc.Id -join ',')); close it before deploying." -ForegroundColor Red
    exit 1
}

# 2. Output DLL exists.
if (-not (Test-Path $BuildDll)) { throw "Build output not found: $BuildDll" }

# 3. MCP install_dll: back up the old DLL, overwrite, read back loadability.
#    Multi-version layout: the DLL lands in <TargetModDir>\<Version>\Assemblies,
#    mapped by LoadFolders.xml; the mod root stays shared About/Languages/Source.
$versionDir = Join-Path $TargetModDir $Version
$mcpArgs = @{
    dllPath      = $BuildDll
    targetModDir = $versionDir
    renameTo     = 'MapQuestMarker'
    confirm      = $true
} | ConvertTo-Json -Compress
$env:MCP_ARGS = $mcpArgs

$resp = python $McpClient install_dll 180 | ConvertFrom-Json
if (-not $resp.data.ok) { throw "install_dll failed: $($resp.data.message)" }
Write-Host "[deploy] DLL installed: $($resp.data.installed)"
Write-Host "[deploy] postInstallMissing=$($resp.data.postInstallMissing)"

# 4. Sync About / Languages static files (wildcard copy to avoid a nested Languages\Languages).
Copy-Item (Join-Path $ProjectRoot 'About\About.xml') (Join-Path $TargetModDir 'About\About.xml') -Force
Copy-Item (Join-Path $ProjectRoot 'LoadFolders.xml') (Join-Path $TargetModDir 'LoadFolders.xml') -Force
$langSrc = Join-Path $ProjectRoot 'Languages'
$langDst = Join-Path $TargetModDir 'Languages'
New-Item -ItemType Directory -Path $langDst -Force | Out-Null
Copy-Item (Join-Path $langSrc '*') $langDst -Recurse -Force

# 4b. Sync Source/ (reviewable source shipped inside the mod folder; the game
#     loader ignores this subfolder, it is not an Assemblies/Defs/Languages dir).
$srcSrc = Join-Path $ProjectRoot 'Source'
$srcDst = Join-Path $TargetModDir 'Source'
New-Item -ItemType Directory -Path $srcDst -Force | Out-Null
Copy-Item (Join-Path $srcSrc '*') $srcDst -Recurse -Force

# 5. Hash check: deployed DLL must match the build output.
$cur = Join-Path $TargetModDir "$Version\Assemblies\MapQuestMarker.dll"
$h1 = (Get-FileHash $BuildDll -Algorithm SHA1).Hash
$h2 = (Get-FileHash $cur -Algorithm SHA1).Hash
if ($h1 -ne $h2) { throw "Deployed hash mismatch: output $h1 / deployed $h2" }
Write-Host "[deploy] Hash matches: $($h2.Substring(0, 12))  $((Get-Item $cur).Length) B"

Write-Host ""
Write-Host "[deploy] $Version deployment complete." -ForegroundColor Green
Write-Host "Workshop publishing (maintainer decides; this script does not upload):"
Write-Host "  1. In-game: Mods -> select Map Quest Marker -> Advanced... -> Upload to Steam Workshop."
Write-Host "  2. Published folder carries About/, Languages/, Source/, LoadFolders.xml and <Version>/Assemblies/MapQuestMarker.dll."
Write-Host "  3. Optional: add a 1:1 preview at About/Preview.png."
Write-Host "  4. packageId: micvchan.mapquestmarker (Harmony Id is the same)."
