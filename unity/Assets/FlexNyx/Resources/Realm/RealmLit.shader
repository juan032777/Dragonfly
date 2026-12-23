// Trees, landmarks and everything else that uses the shared palette. Works drawn one by one or many at a time.
Shader "FlexNyx/RealmLit"
{
    Properties
    {
        _BaseMap ("Palette", 2D) = "white" {}
        _GlowMap ("Glow", 2D) = "black" {}
        _Tint ("Tint", Color) = (1,1,1,1)
        _Glow ("Glow strength", Float) = 1
        _Sway ("Sway in the wind", Float) = 0
        _Bob ("Float up and down", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Cull Off      // leaves, grass and wings are single sheets
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #include "RealmCommon.hlsl"
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap); TEXTURE2D(_GlowMap); SAMPLER(sampler_GlowMap);
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST, _Tint; float _Glow, _Sway, _Bob;
            CBUFFER_END
            float4 _RealmOut;   // the moth ship: lights on the side walls go out up to this z (x = z, y = middle of the hold, w = on)
            struct A { float4 p : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; half3 light : TEXCOORD1; half3 fog : TEXCOORD2; };
            V vert(A i)
            {
                V o; UNITY_SETUP_INSTANCE_ID(i);
                float3 w = TransformObjectToWorld(i.p.xyz); float3 at = float3(UNITY_MATRIX_M._m03, UNITY_MATRIX_M._m13, UNITY_MATRIX_M._m23);
                float up = max(0, w.y - at.y);
                float2 s = float2(sin(_Time.y * 1.3 + at.x * 0.21 + w.y * 0.25), cos(_Time.y * 1.1 + at.z * 0.19 + w.y * 0.2));
                w.xz += s * min(up * 0.022, 0.35) * _Sway;
                w.y += sin(_Time.y * 2.1 + at.x * 1.7 + at.z) * 0.22 * _Bob;
                o.p = TransformWorldToHClip(w); o.uv = i.uv; float3 n = normalize(TransformObjectToWorldNormal(i.n)); o.light = RealmLight((half3)n) + RealmLamps(w, n); o.fog = half3(ComputeFogFactor(o.p.z), RealmFaded(w.xz), _RealmOut.w > 0 && w.z < _RealmOut.x && abs(w.x - _RealmOut.y) > 15.8 ? 0.22 : 1);
                return o;
            }
            half4 frag(V i) : SV_Target
            {
                half3 c = RealmPale(SAMPLE_TEXTURE2D_LOD(_BaseMap, sampler_BaseMap, i.uv, 0).rgb * (half3)_Tint.rgb, i.fog.y) * i.light + SAMPLE_TEXTURE2D_LOD(_GlowMap, sampler_GlowMap, i.uv, 0).rgb * (half)_Glow; c *= i.fog.z;
                return half4(MixFog(c, i.fog.x), 1);
            }
            ENDHLSL
        }
    }
}
