param(
    [string]$XcodeDir = "C:\oc2\ios_xcode_project",
    [string]$OutTarGz = "C:\oc2\xcode_src.tar.gz"
)

$ErrorActionPreference = "Stop"
if (Test-Path $OutTarGz) { Remove-Item $OutTarGz -Force }

Write-Output "Compressing Xcode project (excluding Data/) into $OutTarGz..."
tar.exe -czf $OutTarGz --exclude="Data" -C $XcodeDir .
$mb = [math]::Round((Get-Item $OutTarGz).Length / 1MB, 1)
Write-Output "Done! $OutTarGz = $mb MB"
