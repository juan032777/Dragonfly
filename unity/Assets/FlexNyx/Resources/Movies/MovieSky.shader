// The sky of the story movies: three colours, clouds that drift, a moon (or a low sun) and stars.
Shader "FlexNyx/Movie Sky"
{
    Properties { _Cloud ("Clouds", 2D) = "gray" {} }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Background" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" } Cull Off ZWrite Off ZTest Always
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_Cloud); SAMPLER(sampler_Cloud);
            float4 _SkTop, _SkMid, _SkLo, _SkMoon, _SkMoonC, _SkC0, _SkC1, _SkA /*clk, stars, oy, ox*/, _SkB /*cov, low, t, k*/, _MvF, _MvR, _MvU; float _SkOn;
            struct A { float4 p : POSITION; float2 u : TEXCOORD0; }; struct V { float4 p : SV_POSITION; float2 u : TEXCOORD0; };
            V vert(A i) { V o; o.p = float4(i.p.xy, UNITY_RAW_FAR_CLIP_VALUE, 1); o.u = i.p.xy; if (_ProjectionParams.x < 0) o.p.y = -o.p.y; return o; }
            float T(float2 p) { return SAMPLE_TEXTURE2D_LOD(_Cloud, sampler_Cloud, p / 8.0, 0).r; }
            float D(float2 p, float sc, float lo, float2 of) { float w = SAMPLE_TEXTURE2D_LOD(_Cloud, sampler_Cloud, (float2(p.x * sc * 0.9, p.y * sc * 1.3) + of + float2(31, 5)) / 8.0, 0).g - 0.5; float2 q = float2(p.x * sc, p.y * sc * 1.55) + of + w * float2(0.9, 0.5); float n = T(q) * 0.94 + T(q * 9.3 + 3.1) * 0.06; return smoothstep(lo, lo + 0.24, n); }
            float H(float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(p.x * p.y); }
            float4 frag(V i) : SV_Target
            {
                float2 s = i.u * float2(_MvR.w, _MvU.w); float3 v = _MvF.xyz + _MvR.xyz * s.x + _MvU.xyz * s.y; float3 c; float dz = v.y / sqrt(1 + dot(s, s));
                if (_SkOn > 1.5) { float y = saturate(0.35 - i.u.y * 0.5); c = lerp(_SkTop.rgb, _SkMid.rgb, y); return float4(c * _SkB.w, 10000); }
                float a = saturate(dz * 1.6 + 0.35); c = a > 0.5 ? lerp(_SkMid.rgb, _SkTop.rgb, (a - 0.5) * 2) : lerp(_SkLo.rgb, _SkMid.rgb, a * 2);
                float3 n = normalize(v); if (_SkA.y > 1 && n.y > -0.06)
                {
                    float2 g = float2(atan2(n.x, n.z), asin(n.y)); float2 q = g * float2(9 * cos(g.y) + 0.01, 9); float row = floor(q.y); q.x = g.x * 9 * cos((row + 0.5) / 9); float2 id = float2(floor(q.x), row); float h = H(id + 7);
                    if (h < _SkA.y / 270) { float2 o = float2(H(id + 3), H(id + 11)) * 0.8 + 0.1; float k = H(id + 19), d = length(q - id - o) / 9, r = (0.8 + 1.3 * k * k) * 0.00125; c += smoothstep(r + 0.0012, r - 0.0004, d) * (0.35 + 0.6 * k) * (0.75 + 0.25 * sin(_SkB.z * 5 + k * 40)); }
                }
                if (_SkMoon.w > 0) { float d = length(n - _SkMoon.xyz), R = _SkMoon.w; c += exp(-d * d / (R * R * 6.76)) * _SkMoonC.rgb * 0.4; c = lerp(c, _SkMoonC.rgb * 1.15, saturate((R - d) / 0.0016)); }
                if (_SkA.x > 0)
                {
                    float2 p = float2(s.x, -s.y) * _MvF.w + float2(0.5, 0.625); float sh = abs(_MvF.y) < 0.95 ? atan2(_MvF.x, _MvF.z) * 2.2 : 0; // the same place on the film's picture
                    for (int k = 0; k < 2; k++)
                    {
                        float2 of = float2(_SkB.z * (0.03 + 0.03 * k) + k * 13 + _SkA.w * (1 + 0.4 * k) + sh, k * 7 + (_SkA.z - _MvF.y * 1.1) * (1 + 0.5 * k)); float sc = k == 0 ? 1.7 : 2.6, lo = _SkB.x + 0.05 * k - 0.03; float d = D(p, sc, lo, of), d2 = D(p + float2(-0.012, -0.024), sc, lo, of);
                        float l = saturate(0.45 + (d - d2) * 1.5 + (1 - d) * 0.25), m = d * _SkA.x * saturate(0.9 - dz * _SkB.y); c = lerp(c, lerp(_SkC0.rgb, _SkC1.rgb, l), m);
                    }
                }
                return float4(c * _SkB.w, 10000);
            }
            ENDHLSL
        }
    }
}
