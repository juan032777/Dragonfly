// A soft white cloud you can stand on: lit from above, bluish below.
Shader "FlexNyx/RealmPuff"
{
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "RealmCommon.hlsl"
            struct A { float4 p : POSITION; float3 n : NORMAL; };
            struct V { float4 p : SV_POSITION; half3 n : TEXCOORD0; half fog : TEXCOORD1; };
            V vert(A i) { V o; o.p = TransformObjectToHClip(i.p.xyz); o.n = (half3)TransformObjectToWorldNormal(i.n); o.fog = ComputeFogFactor(o.p.z); return o; }
            half4 frag(V i) : SV_Target { half3 n = normalize(i.n); half3 c = lerp(half3(0.52, 0.60, 0.80), half3(1.0, 0.99, 0.95), smoothstep(-0.6h, 0.7h, n.y)) * (RealmLight(n) * 0.8h + 0.32h); return half4(MixFog(c, i.fog), 1); }
            ENDHLSL
        }
    }
}
