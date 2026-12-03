# Static check for the Map Quest Marker repository.
# Validates About.xml, language XML well-formedness, key parity across built-in
# languages, and that no compiled DLL is committed. Does not compile the mod —
# the RimWorld assemblies are not shipped in this repo.

[CmdletBinding()]
param(
    [string]$Root = (Join-Path $PSScriptRoot '..')
)

$ErrorActionPreference = 'Stop'
$Root = (Resolve-Path $Root).Path

# 1. About.xml must parse and carry the required metadata fields.
$about = Join-Path $Root 'About\About.xml'
if (-not (Test-Path $about)) { throw "Missing About.xml: $about" }
[xml]$aboutXml = Get-Content -LiteralPath $about -Raw
foreach ($field in 'name', 'author', 'packageId') {
    if (-not $aboutXml.ModMetaData.$field) { throw "About.xml missing <$field>" }
}
Write-Host "[about] name=$($aboutXml.ModMetaData.name) packageId=$($aboutXml.ModMetaData.packageId)"

# 2. Every language Keyed file parses, and key sets match the English baseline.
$langRoot = Join-Path $Root 'Languages'
$dirs = Get-ChildItem $langRoot -Directory
if (-not $dirs) { throw 'No language folders under Languages/' }

$baseline = $null
foreach ($d in $dirs) {
    $xmlPath = Join-Path $d.FullName 'Keyed\MapQuestMarker.xml'
    if (-not (Test-Path $xmlPath)) { throw "Missing Keyed file: $xmlPath" }
    [xml]$x = Get-Content -LiteralPath $xmlPath -Raw
    $keys = @($x.LanguageData.ChildNodes | ForEach-Object Name | Sort-Object)
    if ($null -eq $baseline) {
        $baseline = $keys
    }
    else {
        $diff = Compare-Object $baseline $keys
        if ($diff) { throw "$($d.Name) key parity mismatch:`n$($diff | Out-String)" }
    }
    Write-Host "[lang] $($d.Name): $($keys.Count) keys"
}

# 3. No compiled DLL or binary assembly is committed.
$dlls = Get-ChildItem $Root -Recurse -File -Filter '*.dll' |
    Where-Object { $_.FullName -notmatch '\\\.git\\' }
if ($dlls) { throw ("DLLs must not be committed:`n" + ($dlls.FullName -join "`n")) }

Write-Host 'check OK'
