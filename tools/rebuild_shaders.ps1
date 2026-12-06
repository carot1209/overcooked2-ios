param(
    [string]$AssetsDir = "C:\oc2\overcooked2-ios\unity\Assets"
)

$ErrorActionPreference = "Stop"

$shaderFiles = Get-ChildItem $AssetsDir -Recurse -Filter "*.shader"
$rebuilt = 0
$skipped = 0

function Get-DeclaredProps($propBlock) {
    $tex = New-Object System.Collections.Generic.List[string]
    $col = New-Object System.Collections.Generic.List[string]
    $flt = New-Object System.Collections.Generic.List[string]

    foreach ($m in [regex]::Matches($propBlock, '(?m)^\s*(?:\[[^\]]+\]\s*)*(_[A-Za-z0-9_]+)\s*\([^,]+,\s*(2D|Cube|3D|Color|Vector|Float|Int|Range)\b')) {
        $name = $m.Groups[1].Value
        $type = $m.Groups[2].Value
        if ($type -eq '2D') { if (-not $tex.Contains($name)) { $tex.Add($name) } }
        elseif ($type -eq 'Color' -or $type -eq 'Vector') { if (-not $col.Contains($name)) { $col.Add($name) } }
        elseif ($type -eq 'Float' -or $type -eq 'Int' -or $type -eq 'Range') { if (-not $flt.Contains($name)) { $flt.Add($name) } }
    }
    return @{ Tex = $tex; Col = $col; Flt = $flt }
}

function Pick-First($list, $candidates) {
    foreach ($c in $candidates) {
        if ($list.Contains($c)) { return $c }
    }
    return $null
}

foreach ($f in $shaderFiles) {
    $txt = Get-Content $f.FullName -Raw
    $marker = $null
    if ($txt -match '//DummyShaderTextExporter') { $marker = '//DummyShaderTextExporter' }
    elseif ($txt -match '//OC2_AutoRebuilt_') { $marker = [regex]::Match($txt, '//OC2_AutoRebuilt_[A-Za-z0-9_]+').Value }
    if (-not $marker) {
        $skipped++
        continue
    }

    $idx = $txt.IndexOf($marker)
    $header = $txt.Substring(0, $idx)

    $shaderName = ""
    if ($header -match 'Shader\s+"([^"]+)"') { $shaderName = $Matches[1] }

    $props = Get-DeclaredProps $header
    $albedoTex = Pick-First $props.Tex @('_DiffuseMap', '_MainTex', '_Diffuse', '_ColourAlpha', '_Albedo', '_Diffuse_Map', '_Texture', '_DiffuseMap_1', '_sea_texture', '_ScrollTex_01')
    if (-not $albedoTex -and $props.Tex.Count -gt 0) { $albedoTex = $props.Tex[0] }

    $normalTex = Pick-First $props.Tex @('_BumpMap', '_Normal', '_NormalMap1', '_NormalMap')
    $rmeaTex   = Pick-First $props.Tex @('_RMEAO', '_RMEA')
    $emissTex  = Pick-First $props.Tex @('_EmissionMap', '_EmissiveMap', '_Emissive')

    $tintCol   = Pick-First $props.Col @('_Color', '_Colour', '_TintColor', '_ColourMultiplier')
    $hlCol     = Pick-First $props.Col @('_highlight_colour', '_HighlightColor', '_HighlightColour')
    $emissCol  = Pick-First $props.Col @('_EmissiveColour', '_EmissionColor', '_EmissionColour')

    $metalFlt  = Pick-First $props.Flt @('_Metallic', '_Metal')
    $roughFlt  = Pick-First $props.Flt @('_Roughness')
    $glossFlt  = Pick-First $props.Flt @('_Gloss', '_Glossiness')
    $brightFlt = Pick-First $props.Flt @('_Brightness')

    $lower = ($shaderName + " " + $f.Name).ToLowerInvariant()

    # Category 1: Hidden / PostProcessing / ImageEffects -> simple blit passthrough
    if ($shaderName -like "Hidden/*") {
        $body = @"
//OC2_AutoRebuilt_Blit
	SubShader {
		Cull Off ZWrite Off ZTest Always
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			fixed4 frag(v2f_img i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
	}
}
"@
        Set-Content -Path $f.FullName -Value ($header + $body) -Encoding UTF8
        $rebuilt++
        continue
    }

    # Category 2: UI / Particles / Unlit / Billboards / Effects
    $isUIOrUnlit = ($shaderName -match '^(UI/|Sprites/|Particles/|Mobile/Particles|Unlit/|GUI/)') -or
                   ($lower -match 'particle|pfx|billboard|ui_move|ui_clip|screentransition|screenwipe|additive|steam|smoke|wind|confetti')

    if ($isUIOrUnlit) {
        $isAdditive = ($lower -match 'additive')
        $blendLine = if ($isAdditive) { "Blend SrcAlpha One" } else { "Blend SrcAlpha OneMinusSrcAlpha" }
        $texDecl = if ($albedoTex) { "sampler2D $albedoTex;`n			float4 ${albedoTex}_ST;" } else { "" }
        $uvExpr  = if ($albedoTex) { "TRANSFORM_TEX(v.uv, $albedoTex)" } else { "v.uv" }
        $colDecl = if ($tintCol) { "fixed4 $tintCol;" } else { "" }
        $sampleExpr = if ($albedoTex) { "fixed4 c = tex2D($albedoTex, i.uv) * i.color;" } else { "fixed4 c = i.color;" }
        if ($tintCol) { $sampleExpr += "`n				c *= $tintCol;" }

        $body = @"
//OC2_AutoRebuilt_Unlit
	SubShader {
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
		Cull Off
		Lighting Off
		ZWrite Off
		$blendLine

		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			$texDecl
			$colDecl

			struct appdata {
				float4 vertex : POSITION;
				float2 uv : TEXCOORD0;
				fixed4 color : COLOR;
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				fixed4 color : COLOR;
			};

			v2f vert(appdata v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = $uvExpr;
				o.color = v.color;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				$sampleExpr
				return c;
			}
			ENDCG
		}
	}
}
"@
        Set-Content -Path $f.FullName -Value ($header + $body) -Encoding UTF8
        $rebuilt++
        continue
    }

    # Category 3: 3D Surface Shader (Standard PBR, compatible with DX11 + Metal iOS)
    $isTransparent = ($lower -match 'alpha|fade|transparent|glass|water|ripple|slime|blend|ghost|vortex|fog|lightshaft|shadow_cast') -and ($lower -notmatch 'cutout|clothes_blend')
    $isCutout = ($lower -match 'cutout|foliage|grass|leaf|leaves')
    $isDoubleSided = ($lower -match '2_sided|doublesided|cloth|foliage|grass|tent|water')

    $tags = if ($isTransparent) { 'Tags { "Queue"="Transparent" "RenderType"="Transparent" }' }
            elseif ($isCutout)  { 'Tags { "Queue"="AlphaTest" "RenderType"="TransparentCutout" }' }
            else                { 'Tags { "RenderType"="Opaque" }' }

    $pragma = if ($isTransparent) { '#pragma surface surf Standard fullforwardshadows alpha:fade' }
              else                { '#pragma surface surf Standard fullforwardshadows' }

    $cullLine = if ($isDoubleSided) { "Cull Off" } else { "Cull Back" }

    $decls = New-Object System.Collections.Generic.List[string]
    $inputs = New-Object System.Collections.Generic.List[string]
    $surfLines = New-Object System.Collections.Generic.List[string]

    if ($albedoTex) {
        $decls.Add("sampler2D $albedoTex;")
        $uvA = "uv$albedoTex"
        $inputs.Add("float2 $uvA;")
        $surfLines.Add("fixed4 c = tex2D($albedoTex, IN.$uvA);")
    } else {
        $inputs.Add("float4 color : COLOR;")
        $surfLines.Add("fixed4 c = IN.color;")
    }

    if ($tintCol) {
        $decls.Add("fixed4 $tintCol;")
        $surfLines.Add("c *= $tintCol;")
    }

    if ($isCutout) {
        $surfLines.Add("clip(c.a - 0.5);")
    }

    $surfLines.Add("o.Albedo = c.rgb;")
    $surfLines.Add("o.Alpha = c.a;")

    if ($normalTex -and $normalTex -ne $albedoTex) {
        $decls.Add("sampler2D $normalTex;")
        $uvN = "uv$normalTex"
        $inputs.Add("float2 $uvN;")
        $surfLines.Add("o.Normal = UnpackNormal(tex2D($normalTex, IN.$uvN));")
    }

    if ($rmeaTex -and $rmeaTex -ne $albedoTex -and $rmeaTex -ne $normalTex) {
        $decls.Add("sampler2D $rmeaTex;")
        $uvR = "uv$rmeaTex"
        $inputs.Add("float2 $uvR;")
        $surfLines.Add("fixed4 rmea = tex2D($rmeaTex, IN.$uvR);")
        $surfLines.Add("o.Smoothness = saturate(1.0 - rmea.r);")
        $surfLines.Add("o.Metallic = rmea.g;")
        $surfLines.Add("o.Occlusion = rmea.a;")
    } else {
        if ($metalFlt) {
            $decls.Add("half $metalFlt;")
            $surfLines.Add("o.Metallic = saturate($metalFlt);")
        } else {
            $surfLines.Add("o.Metallic = 0.05;")
        }
        if ($roughFlt) {
            $decls.Add("half $roughFlt;")
            $surfLines.Add("o.Smoothness = saturate(1.0 - $roughFlt);")
        } elseif ($glossFlt) {
            $decls.Add("half $glossFlt;")
            $surfLines.Add("o.Smoothness = saturate($glossFlt);")
        } else {
            $surfLines.Add("o.Smoothness = 0.35;")
        }
    }

    $emissParts = New-Object System.Collections.Generic.List[string]
    if ($emissTex -and $emissTex -ne $albedoTex -and $emissTex -ne $normalTex -and $emissTex -ne $rmeaTex) {
        $decls.Add("sampler2D $emissTex;")
        $uvE = "uv$emissTex"
        $inputs.Add("float2 $uvE;")
        if ($emissCol) {
            $decls.Add("fixed4 $emissCol;")
            $emissParts.Add("tex2D($emissTex, IN.$uvE).rgb * $emissCol.rgb")
        } else {
            $emissParts.Add("tex2D($emissTex, IN.$uvE).rgb")
        }
    } elseif ($emissCol) {
        $decls.Add("fixed4 $emissCol;")
        $emissParts.Add("($emissCol.rgb * 0.25)")
    }

    if ($hlCol) {
        $decls.Add("fixed4 $hlCol;")
        if ($brightFlt) {
            $decls.Add("half $brightFlt;")
            $emissParts.Add("($hlCol.rgb * saturate($brightFlt))")
        } else {
            $emissParts.Add("($hlCol.rgb * $hlCol.a * 0.35)")
        }
    }

    if ($emissParts.Count -gt 0) {
        $surfLines.Add("o.Emission = " + ($emissParts -join " + ") + ";")
    }

    $declsStr  = ($decls -join "`n		")
    $inputsStr = ($inputs -join "`n			")
    $surfStr   = ($surfLines -join "`n			")

    $body = @"
//OC2_AutoRebuilt_Surface
	SubShader {
		$tags
		LOD 200
		$cullLine

		CGPROGRAM
		$pragma
		#pragma target 3.0

		$declsStr

		struct Input {
			$inputsStr
		};

		void surf(Input IN, inout SurfaceOutputStandard o) {
			$surfStr
		}
		ENDCG
	}
	FallBack "Diffuse"
}
"@

    Set-Content -Path $f.FullName -Value ($header + $body) -Encoding UTF8
    $rebuilt++
}

Write-Output "Shader rebuild complete! Rebuilt: $rebuilt | Skipped: $skipped"
