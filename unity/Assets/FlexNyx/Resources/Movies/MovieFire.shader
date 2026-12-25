// The crisp flames of the story movies: a beam (engines, the falling ship) and a ball of fire (the blast).
Shader "FlexNyx/Movie Fire"
{
    Properties { _ZT ("Depth test", Float) = 8 _Gam ("Game colours", Float) = 0 _DepOn_ ("Own depth", Float) = 1 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" }
        Pass
        {
            Cull Off ZWrite Off ZTest [_ZT] Blend One OneMinusSrcAlpha ColorMask RGB
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_Pic); float _Gam, _DepOn_; float4 _MvEye, _MvFwd, _O /*start, length*/, _Dr /*way, near size*/, _P /*far size, time, strength, 1 = ball*/, _Q /*age, seed*/;
            struct A { float4 p : POSITION; float2 u : TEXCOORD0; }; struct V { float4 p : SV_POSITION; float3 w : TEXCOORD0; float2 u : TEXCOORD1; };
            V vert(A i) { V o; o.w = i.p.xyz; o.p = mul(UNITY_MATRIX_VP, float4(i.p.xyz, 1)); o.u = i.u; return o; }
            float H(float2 p) { p = frac(p * float2(123.34, 456.21) * 0.1); p += dot(p, p + 45.32); return frac(p.x * p.y); }
            float N(float2 p) { float2 i = floor(p), f = p - i; f = f * f * f * (f * (f * 6 - 15) + 10); return lerp(lerp(H(i), H(i + float2(1, 0)), f.x), lerp(H(i + float2(0, 1)), H(i + 1), f.x), f.y); }
            float4 frag(V i) : SV_Target
            {
                float v, z = 0, dep = 1e5; if (_DepOn_ > 0.5) dep = _Pic.Load(int3(i.p.xy, 0)).a;
                if (_P.w > 0.5)
                {
                    float2 d = i.u * 1.5; float r = length(d); if (r > 1.5) discard; float2 a = d / max(r, 1e-4); float t = _P.y; float n = N(float2(a.x * 3.2 + _Q.y, a.y * 3.2 + r * 1.1 - t * 3 + 9)) * 0.55 + N(float2(a.x * 7 + _Q.y + 4, a.y * 7 + r * 2 - t * 5 + 3)) * 0.45;
                    v = 1 - r - (n - 0.42) * 0.95 * (0.25 + r); v -= _Q.x * (0.35 + N(float2(d.x * 3 + _Q.y + 50, d.y * 3 - t)));
                }
                else
                {
                    float3 e = _MvEye.xyz, w = e - _O.xyz, d = _Dr.xyz, q = i.w - e; q /= dot(q, _MvFwd.xyz); float vv = dot(q, q), vd = dot(q, d), vw = dot(q, w), wd = dot(w, d), D = vv - vd * vd; float k = (vd * wd - vw) / (D + 1e-6); if (k < 0.1) k = 0.1; float s = clamp(wd + k * vd, 0, _O.w); k = (s * vd - vw) / vv; if (k < 0.1) discard;
                    float3 p = w + q * k - d * s; float r = length(p), rr = (_Dr.w + (_P.x - _Dr.w) * (1 - exp(-s * 1.1))) * 1.45; if (r > rr * 1.25 || dep < k - 0.25) discard;
                    float sg = dot(p, cross(q, d)) > 0 ? 1 : -1, u = sg * r / rr, t = _P.y; float n = N(float2(s * 1.05 - t * 17, u * 2.3 + 20)) * 0.6 + N(float2(s * 2.3 - t * 30, u * 4.6 + 40)) * 0.4; float g = 1 - r / rr; v = g - (n - 0.32) * 0.62 * (1 - g * 0.75) + 0.02;
                }
                float A0 = saturate(v / 0.045), A1 = saturate((v - 0.2) / 0.07), A2 = saturate((v - 0.42) / 0.1), A3 = saturate((v - 0.68) / 0.12);
                float3 c = lerp(float3(1, 0.084, 0.0024) * 0.9, float3(1, 0.323, 0.006), A1); c = lerp(c, float3(1, 0.631, 0.072) * 1.12, A2); c = lerp(c, float3(1, 0.922, 0.644) * 1.4, A3); A0 *= _P.z; if (_Gam > 0.5) c = pow(saturate(c), 1 / 2.2); return float4(c * A0, A0);
            }
            ENDHLSL
        }
    }
}
