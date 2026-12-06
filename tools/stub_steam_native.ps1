param(
    [string]$Path = "C:\oc2\overcooked2-ios\unity\Assets\Plugins\Assembly-CSharp-firstpass\Steamworks\NativeMethods.cs"
)

$ErrorActionPreference = "Stop"
$lines = Get-Content $Path
$out = New-Object System.Collections.Generic.List[string]
$stubbed = 0

for ($i = 0; $i -lt $lines.Count; $i++) {
    $line = $lines[$i]
    # Skip [DllImport(...)] and [return: MarshalAs(...)] attributes directly preceding extern methods
    if ($line -match '^\s*\[DllImport\(' -or $line -match '^\s*\[return:\s*MarshalAs\(') {
        continue
    }
    if ($line -match '^(\s*)public static extern\s+([^\s]+)\s+([^(]+)\((.*)\);\s*$') {
        $indent = $Matches[1]
        $retType = $Matches[2]
        $name = $Matches[3]
        $rawParams = $Matches[4]

        # Strip [In], [Out], [MarshalAs(...)] attributes from parameter list
        $cleanParams = [regex]::Replace($rawParams, '\[[^\]]+\]\s*', '')

        # Collect any 'out' parameters so we can assign default(T) to them
        $outInits = New-Object System.Collections.Generic.List[string]
        if ($cleanParams.Trim() -ne "") {
            foreach ($p in ($cleanParams -split ',')) {
                $pt = $p.Trim()
                if ($pt -match '^out\s+(.+?)\s+([A-Za-z0-9_]+)$') {
                    $pType = $Matches[1].Trim()
                    $pName = $Matches[2].Trim()
                    $outInits.Add("$pName = default($pType);")
                }
            }
        }

        $bodyParts = New-Object System.Collections.Generic.List[string]
        foreach ($oi in $outInits) { $bodyParts.Add($oi) }
        if ($retType -ne "void") {
            $bodyParts.Add("return default($retType);")
        }
        $body = if ($bodyParts.Count -gt 0) { " " + ($bodyParts -join " ") + " " } else { "" }

        $out.Add("${indent}public static $retType $name($cleanParams) {$body}")
        $stubbed++
    } else {
        $out.Add($line)
    }
}

Set-Content -Path $Path -Value $out -Encoding UTF8
Write-Output "Stubbed $stubbed extern methods in NativeMethods.cs"
