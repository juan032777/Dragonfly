// Nyx's stained-glass wings: each pane keeps its own colour in every level, whatever the light, with a soft shine at the edges.
Shader "FlexNyx/Nyx Wing"
{
    Properties { _BaseColor ("Glass colour", Color) = (1,1,1,0.7) }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
            CBUFFER_END
            struct A { float4 pos : POSITION; float3 n : NORMAL; };
            struct V { float4 cs : SV_POSITION; half3 n : TEXCOORD0; float3 ws : TEXCOORD1; half fog : TEXCOORD2; };
            V vert (A i)
            {
                V o; o.ws = TransformObjectToWorld(i.pos.xyz); o.cs = TransformWorldToHClip(o.ws); o.n = TransformObjectToWorldNormal(i.n); o.fog = ComputeFogFactor(o.cs.z); return o;
            }
            half4 frag (V i) : SV_Target
            {
                half3 n = normalize(i.n), v = normalize(GetWorldSpaceViewDir(i.ws)); half edge = 1 - saturate(abs(dot(n, v)));
                half3 c = _BaseColor.rgb * (0.92 + 0.16 * abs(n.y)) + edge * edge * edge * 0.10;
                return half4(MixFog(c, i.fog), saturate(_BaseColor.a + edge * 0.12));
            }
            ENDHLSL
        }
    }
}
