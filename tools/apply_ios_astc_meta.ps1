param(
    [string]$AssetsDir = "C:\oc2\overcooked2-ios\unity\Assets",
    [int]$AstcFormat = 56, # ASTC_RGBA_6x6 (same 3.56 bpp as RGB 6x6, preserves alpha safely)
    [int]$Max3DSize = 1024,
    [int]$MaxUISize = 2048
)

$ErrorActionPreference = "Stop"
$metas = Get-ChildItem $AssetsDir -Recurse -Filter "*.meta"
$updated = 0
$skipped = 0

foreach ($f in $metas) {
    $txt = Get-Content $f.FullName -Raw
    if ($txt -notmatch "(?m)^TextureImporter:") {
        continue
    }
    if ($txt -match "buildTarget:\s*iPhone") {
        $skipped++
        continue
    }
    if ($txt -notmatch "(?m)^  platformSettings:\r?\n") {
        $skipped++
        continue
    }

    $lower = $f.FullName.ToLowerInvariant()
    $isUI = ($txt -match "(?m)^\s*textureType:\s*8\b") -or ($lower -match "\\gui\\|\\sprite\\")
    $maxSize = if ($isUI) { $MaxUISize } else { $Max3DSize }

    $iosBlock = @"
  platformSettings:
  - buildTarget: iPhone
    maxTextureSize: $maxSize
    resizeAlgorithm: 0
    textureFormat: $AstcFormat
    textureCompression: 1
    compressionQuality: 50
    crunchedCompression: 0
    allowsAlphaSplitting: 0
    overridden: 1
    androidETC2FallbackOverride: 0
"@

    $newTxt = [regex]::Replace($txt, "(?m)^  platformSettings:\r?\n", ($iosBlock + "`r`n"), 1)
    if ($newTxt -ne $txt) {
        [System.IO.File]::WriteAllText($f.FullName, $newTxt)
        $updated++
    }
}

Write-Output "Updated $updated texture .meta files with iOS ASTC_RGBA_6x6 (3D=$Max3DSize, UI=$MaxUISize). Skipped: $skipped"
