// The night sky of the transformation: clouds that rush past, and at the burst they are thrown open into a glowing ring (Tools/art/preview/infinite_fx.c, clouds).
Shader "FlexNyx/Movie Storm Sky"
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
            TEXTURE2D(_Cloud); SAMPLER(sampler_Cloud); float4 _MvF, _MvR, _MvU, _S0 /*open, time, since the burst, shot*/, _S1 /*middle x, y, ring, lightning*/, _S2 /*drift: x0, y0, x1, y1*/;
            struct A { float4 p : POSITION; }; struct V { float4 p : SV_POSITION; float2 u : TEXCOORD0; };
            V vert(A i) { V o; o.p = float4(i.p.xy, UNITY_RAW_FAR_CLIP_VALUE, 1); o.u = i.p.xy; if (_ProjectionParams.x < 0) o.p.y = -o.p.y; return o; }
            float2 T(float2 p) { return SAMPLE_TEXTURE2D_LOD(_Cloud, sampler_Cloud, p / 8.0, 0).rg; }
            float H(float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(p.x * p.y); }
            float3 L(float3 c) { return pow(c, 2.2); }
            float D(float2 p, float R, float2 of, float sc, float lo, out float ed)
            {
                float2 q = p - _S1.xy; float r = length(q) + 1e-5, cut = 0; ed = 0; if (R > 0) { float an = T(p * 3.1 + float2(40, 7)).x, Rr = R * (0.70 + 0.60 * an), r0 = r - R * 0.55 * exp(-r * 0.8); cut = 1 - smoothstep(Rr * 0.80, Rr * 1.12, r); if (cut >= 1) return 0; float z = (r - Rr * 1.1) / (0.07 + 0.12 * R); ed = exp(-z * z); p = _S1.xy + q / r * r0; }
                float w = T(p * sc * float2(0.9, 1.3) + of + float2(31, 5)).y - 0.5; float2 k = p * sc * float2(1, 1.55) + of + w * float2(0.9, 0.5); float n = T(k).x * 0.94 + T(k * 9.3 + 3.1).x * 0.06; return smoothstep(lo, lo + 0.24, n + ed * 0.13 - cut * 0.6);
            }
            float4 frag(V i) : SV_Target
            {
                float2 s = i.u * float2(_MvR.w, _MvU.w), p = float2(s.x, -s.y) * _MvF.w + float2(0.5, 0.625); float y = saturate(p.y / 1.25), g = _S0.x, t = _S0.y;
                float3 top = lerp(L(float3(0.039, 0.059, 0.173)), L(float3(0.102, 0.071, 0.220)), g), mid = lerp(L(float3(0.137, 0.165, 0.384)), L(float3(0.282, 0.157, 0.431)), g), lo = lerp(L(float3(0.361, 0.384, 0.659)), L(float3(0.784, 0.376, 0.424)), g); float3 a = lerp(lerp(top, mid, saturate(y * 1.7)), lo, saturate((y - 0.5) / 0.5)); float R = _S1.z;
                if (g > 0)
                {
                    float2 q = p - _S1.xy; float d = length(q), k = exp(-pow(d / (0.12 + R * 0.75), 2)) * g, an = atan2(q.y, q.x), r1 = 0.5 + 0.5 * sin(an * 9 + t * 0.35), r2 = 0.5 + 0.5 * sin(an * 5 - t * 0.22 + 1), ry = (r1 * r1 * 0.6 + r2 * r2 * r2 * 0.6) * exp(-d * 2.3) * g; a = a * (1 - 0.35 * k) + k * L(float3(0.478, 0.184, 0.541)) * 0.30 + ry * L(float3(1, 0.69, 0.25)) * 0.20;
                    float2 c = p * 11, id = floor(c); float h = H(id + 7); if (h < 0.7) { float2 o = float2(H(id + 3), H(id + 11)) * 0.7 + 0.15; float b = H(id + 19), ds = length(c - id - o) / 11, rs = 0.0008 + 0.0012 * b * b; a += smoothstep(rs + 0.001, rs - 0.0004, ds) * float3(1, 0.82, 0.63) * g * (0.35 + 0.5 * b) * (0.7 + 0.3 * sin(t * 5 + b * 40)); }
                }
                for (int n = 0; n < 2; n++)
                {
                    float2 of = n == 0 ? _S2.xy : _S2.zw; float sc = n == 0 ? 1.9 : 2.9, low = (n == 0 ? 0.47 : 0.53) - (g > 0 ? 0.03 : 0), op = n == 0 ? 0.75 : 0.92, Rn = R * (1 + 0.18 * n), e, e2; float d = D(p, Rn, of, sc, low, e); if (d <= 0) continue; float2 l = g > 0 ? normalize(_S1.xy - p + 1e-5) * 0.030 : float2(0.0134, -0.0268); float d2 = D(p + l, Rn, of, sc, low, e2), v = saturate(0.45 + (d - d2) * 1.5 + (1 - d) * 0.25);
                    float3 dk = n == 0 ? lerp(L(float3(0.11, 0.137, 0.314)), L(float3(0.251, 0.141, 0.369)), g) : lerp(L(float3(0.165, 0.188, 0.408)), L(float3(0.353, 0.173, 0.384)), g), lt = n == 0 ? lerp(L(float3(0.498, 0.541, 0.816)), L(float3(0.816, 0.439, 0.541)), g) : lerp(L(float3(0.663, 0.698, 0.918)), L(float3(1, 0.698, 0.478)), g);
                    float3 c = dk * (1 - v) + lt * v * (g <= 0 ? 0.78 : 0.92) + e * d * v * g * L(float3(1, 0.753, 0.314)) * (0.55 + 1.5 * exp(-_S0.z * 2)); float w = d * op * (g <= 0 ? clamp((y - 0.02) * 1.6, 0.45, 1) : 1); a = lerp(a, c, w);
                }
                a += _S1.w * L(float3(0.784, 0.831, 1)) * (1 - y * 0.6); return float4(a, 10000);
            }
            ENDHLSL
        }
    }
}
