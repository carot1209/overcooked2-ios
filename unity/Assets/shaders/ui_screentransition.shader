Shader "UI/Screen Transition" {
	Properties {
		_FillColour ("Fill Colour", Vector) = (1,1,1,1)
		_MaskTexture ("Mask Texture", 2D) = "white" {}
		_Fade ("Fade", Float) = 0
		_Cutoff ("Cutoff", Float) = 0.4
		_MaxScale ("_MaxScale", Float) = 50
	}
	//OC2_CustomFixed
	SubShader {
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
		Cull Off
		Lighting Off
		ZWrite Off
		Blend SrcAlpha OneMinusSrcAlpha

		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			fixed4 _FillColour;
			sampler2D _MaskTexture;
			float4 _MaskTexture_ST;
			float _Fade;
			float _Cutoff;
			float _MaxScale;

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
				o.uv = TRANSFORM_TEX(v.uv, _MaskTexture);
				o.color = v.color;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				float f = saturate(_Fade);
				if (f <= 0.001) return fixed4(0, 0, 0, 0);
				if (f >= 0.999) return _FillColour * i.color;
				float scale = lerp(max(_MaxScale, 1.0), 0.001, f);
				float2 uv = (i.uv - 0.5) / scale + 0.5;
				if (uv.x < 0.0 || uv.x > 1.0 || uv.y < 0.0 || uv.y > 1.0) {
					return _FillColour * i.color;
				}
				fixed4 m = tex2D(_MaskTexture, uv);
				float maskAlpha = step(_Cutoff, m.a);
				fixed4 col = _FillColour * i.color;
				col.a *= maskAlpha;
				return col;
			}
			ENDCG
		}
	}
}
