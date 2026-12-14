Shader "FICCT/SenalSalidaURP" {
Properties { _Estado ("Estado", Float) = 0 }
SubShader { Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
Pass { HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
CBUFFER_START(UnityPerMaterial)
float _Estado;
CBUFFER_END
struct Attributes { float4 positionOS : POSITION; };
struct Varyings { float4 positionCS : SV_POSITION; };
Varyings vert(Attributes v) { Varyings o; o.positionCS = TransformObjectToHClip(v.positionOS.xyz); return o; }
half4 frag(Varyings i) : SV_Target { half blink = _Estado > 0.5 && _Estado < 1.5 ? (0.65 + 0.35 * sin(_Time.y * 5)) : 1; return _Estado > 1.5 ? half4(1,0.02,0.01,1) : half4(0.02,blink,0.08,1); }
ENDHLSL } } }