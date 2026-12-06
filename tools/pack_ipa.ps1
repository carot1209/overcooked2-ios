param(
    [Parameter(Mandatory=$true)]
    [string]$AppNoDataZip,
    [string]$DataDir = "C:\oc2\ios_xcode_project\Data",
    [string]$OutIpa = "C:\oc2\Overcooked2-iOS.ipa"
)

$ErrorActionPreference = "Stop"
$work = "C:\oc2\ipa_stage"
if (Test-Path $work) { Remove-Item -Recurse -Force $work }
New-Item -ItemType Directory -Force -Path $work | Out-Null

Write-Output "1/3 Extracting $AppNoDataZip..."
Expand-Archive -Path $AppNoDataZip -DestinationPath $work -Force

$appDir = Join-Path $work "Payload\Overcooked2.app"
if (-not (Test-Path $appDir)) {
    throw "Payload\Overcooked2.app not found in $AppNoDataZip"
}

Write-Output "2/3 Copying iOS Data/ (~1.6 GB) into Payload\Overcooked2.app\Data..."
Copy-Item -Path $DataDir -Destination (Join-Path $appDir "Data") -Recurse -Force

Write-Output "3/3 Packing $OutIpa..."
if (Test-Path $OutIpa) { Remove-Item $OutIpa -Force }
tar.exe -a -c -f $OutIpa -C $work Payload

$mb = [math]::Round((Get-Item $OutIpa).Length / 1MB, 1)
Write-Output "DONE! Unsigned IPA ready for iloader: $OutIpa ($mb MB)"
