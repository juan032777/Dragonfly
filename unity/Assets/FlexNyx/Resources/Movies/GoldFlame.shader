// The sharp flame round Infinite Nyx, as in the film (Tools/art/preview/infinite_fx.c): her outline is drawn small, a flame climbs from it, and the crisp edges are cut when it is shown.
Shader "FlexNyx/Gold Flame"
{
    Properties { _ZT ("Depth test", Float) = 4 }
    HLSLINCLUDE
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
    float4x4 _GfVP; TEXTURE2D(_GfMask); TEXTURE2D(_GfVal); SAMPLER(sampler_LinearClamp_); float4 _GfRect /*size in her metres, height of the flame, lean*/, _GfT /*time, strength, 1 = game colours*/, _GfC, _GfR, _GfU;
    struct A { float4 p : POSITION; float2 u : TEXCOORD0; }; struct V { float4 p : SV_POSITION; float2 u : TEXCOORD0; };
    float H(float2 p) { p = frac(p * float2(12.334, 45.621)); p += dot(p, p + 45.32); return frac(p.x * p.y); }
    float N(float2 p) { float2 i = floor(p), f = p - i; f = f * f * f * (f * (f * 6 - 15) + 10); return lerp(lerp(H(i), H(i + float2(1, 0)), f.x), lerp(H(i + float2(0, 1)), H(i + 1), f.x), f.y); }
    V full(A i) { V o; o.p = float4(i.p.xy, 0.5, 1); o.u = i.p.xy * 0.5 + 0.5;
    #if UNITY_UV_STARTS_AT_TOP
        o.u.y = 1 - o.u.y;
    #endif
        return o; }
    ENDHLSL
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {   // her outline
            Name "Outline" Tags { "LightMode"="GoldOutline" } Cull Off ZWrite Off ZTest Always
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            float4 vert(float4 p : POSITION) : SV_POSITION { return mul(_GfVP, float4(TransformObjectToWorld(p.xyz), 1)); }
            half4 frag() : SV_Target { return 1; }
            ENDHLSL
        }
        Pass
        {   // how high the flame is at each place
            Name "Climb" Tags { "LightMode"="GoldClimb" } Cull Off ZWrite Off ZTest Always
            HLSLPROGRAM
            #pragma vertex full
            #pragma fragment frag
            #pragma target 3.0
            float4 frag(V i) : SV_Target
            {
                float2 z = _GfRect.xy, p = (i.u - 0.5) * z; float L = _GfRect.z, t = _GfT.x, best = 0; const float ux = 0.067; float y = -p.y, wob = (N(float2(p.x / ux * 0.55 + 3 + 200, y / (ux * 3) + t * 5.5 + 200)) - 0.5) * 0.55 - _GfRect.w;
                [loop] for (int k = 0; k < 30; k++) { float d = k / 29.0 * L; float2 q = float2(p.x + wob * d, p.y - d) / z + 0.5; if (q.y < 0) break; if (SAMPLE_TEXTURE2D_LOD(_GfMask, sampler_LinearClamp_, q, 0).r > 0.3) { best = 1 - d / L; break; } }
                if (best <= 0) return 0; float2 s = float2(p.x / ux + 300, y / ux + 300); float n = N(float2(s.x, s.y / 5.5 + t * 7)) * 0.62 + N(float2(s.x * 2.1 + 9, s.y / 4.2 + t * 10 + 5)) * 0.38, big = N(float2(s.x / 3.2 + t * 0.8, t * 2.6));
                float v = best - (1 - best * 0.55) * n * 0.969 - (big - 0.5) * 0.42 + 0.10; return float4(saturate(v * 0.7 + 0.3), 0, 0, 1);
            }
            ENDHLSL
        }
        Pass
        {   // shown behind her, in the world
            Name "Show" Tags { "LightMode"="UniversalForward" } Cull Off ZWrite Off ZTest [_ZT] Blend One OneMinusSrcAlpha ColorMask RGB
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            V vert(A i) { V o; o.u = i.p.xy + 0.5; o.p = mul(UNITY_MATRIX_VP, float4(_GfC.xyz + _GfR.xyz * i.p.x + _GfU.xyz * i.p.y, 1)); return o; }
            float4 frag(V i) : SV_Target
            {
                float v = (SAMPLE_TEXTURE2D_LOD(_GfVal, sampler_LinearClamp_, i.u, 0).r - 0.3) / 0.7; float g = SAMPLE_TEXTURE2D_LOD(_GfMask, sampler_LinearClamp_, i.u, 0).r; float A0 = smoothstep(0, 0.05, v), A1 = smoothstep(0.27, 0.36, v), A2 = smoothstep(0.60, 0.76, v);
                float3 c = lerp(float3(1, 0.102, 0.0024) * 0.85, float3(1, 0.337, 0.007) * 0.95, A1); c = lerp(c, float3(1, 0.624, 0.069) * 1.05, A2); float a = A0 * (0.80 + 0.15 * A1) * saturate(_GfT.y); if (_GfT.z > 0.5) c = pow(saturate(c), 1 / 2.2); return float4(c * a, a);
            }
            ENDHLSL
        }
    }
}
