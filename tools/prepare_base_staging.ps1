param(
    [string]$GameDir = "C:\Program Files (x86)\Steam\steamapps\common\Overcooked! 2",
    [string]$AssetMapPath = "C:\oc2\scan_all_map\assets_map.json",
    [string]$OutDir = "C:\oc2\base_game_staging"
)

$ErrorActionPreference = "Stop"

Write-Host "Loading AssetMap from $AssetMapPath..."
$data = Get-Content $AssetMapPath -Raw | ConvertFrom-Json
$saSrc = Join-Path $GameDir "Overcooked2_Data\StreamingAssets\Windows"

$bySrc = @{}
foreach ($a in $data) {
    if ($a.Source -and $a.Source.StartsWith($saSrc)) {
        $name = [System.IO.Path]::GetFileName($a.Source)
        if (-not $bySrc.ContainsKey($name)) { $bySrc[$name] = @{ Base = 0; Dlc = 0 } }
        if ($a.Container -match 'downloadablecontent/') { $bySrc[$name].Dlc++ }
        elseif ($a.Container) { $bySrc[$name].Base++ }
    }
}

$excludeBundles = New-Object System.Collections.Generic.HashSet[string] ([System.StringComparer]::OrdinalIgnoreCase)
foreach ($f in (Get-ChildItem $saSrc -File)) {
    $st = $bySrc[$f.Name]
    $isPureDlc = $false
    if (-not $st) {
        if ($f.Name -match 'dlc\d+|combineddlc') { $isPureDlc = $true }
    } elseif ($st.Dlc -gt 0 -and $st.Base -eq 0) {
        $isPureDlc = $true
    }
    if ($isPureDlc) { [void]$excludeBundles.Add($f.Name) }
}

Write-Host "Excluding $($excludeBundles.Count) pure-DLC bundles."

if (Test-Path $OutDir) {
    Write-Host "Cleaning previous staging directory $OutDir..."
    Remove-Item -Recurse -Force $OutDir
}
New-Item -ItemType Directory -Force -Path $OutDir | Out-Null

$linked = 0
$skipped = 0

# Link top-level exe/dlls and Overcooked2_Data
Get-ChildItem $GameDir -Recurse -File | ForEach-Object {
    $rel = $_.FullName.Substring($GameDir.Length).TrimStart('\')
    if ($rel -like "Overcooked2_Data\StreamingAssets\Windows\*") {
        if ($excludeBundles.Contains($_.Name)) {
            $skipped++
            return
        }
    }
    $dst = Join-Path $OutDir $rel
    $dstParent = Split-Path $dst -Parent
    if (-not (Test-Path $dstParent)) {
        New-Item -ItemType Directory -Force -Path $dstParent | Out-Null
    }
    New-Item -ItemType HardLink -Path $dst -Target $_.FullName | Out-Null
    $linked++
}

Write-Host "Done! HardLinked $linked files into $OutDir (skipped $skipped pure-DLC bundles)."
