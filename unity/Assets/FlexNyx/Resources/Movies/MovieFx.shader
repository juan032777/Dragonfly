// Sparks, light trails, shines, music notes, smoke and streaks of the story movies. Drawn over the finished picture, hidden by what stands in front.
Shader "FlexNyx/Movie Effects"
{
    Properties { _ZT ("Depth test", Float) = 8 _Gam ("Game colours", Float) = 0 }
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
            TEXTURE2D(_Pic); float4 _MvEye, _MvFwd; float _MvT, _DepOn, _Gam;
            struct A { float4 p : POSITION; float4 c : COLOR; float4 a : TEXCOORD0; float4 b : TEXCOORD1; };      // a = place in film pixels (x, y), two sizes; b = colour of the core, kind + room before it counts as hidden
            struct V { float4 p : SV_POSITION; float4 c : TEXCOORD0; float4 a : TEXCOORD1; float4 b : TEXCOORD2; float2 z : TEXCOORD3; nointerpolation float k : TEXCOORD4; };
            V vert(A i) { V o; o.p = mul(UNITY_MATRIX_VP, float4(i.p.xyz, 1)); o.c = i.c; o.a = i.a; o.b = i.b; o.z = float2(dot(i.p.xyz - _MvEye.xyz, _MvFwd.xyz), frac(i.p.w) * 100); o.k = floor(i.p.w + 0.0001); return o; }
            float Erf(float x) { float s = sign(x); x = abs(x); float t = 1 + x * (0.278393 + x * (0.230389 + x * (0.000972 + x * 0.078108))); t *= t; t *= t; return s * (1 - 1 / t); }
            float4 frag(V i) : SV_Target
            {
                float hide = 1; if (_DepOn > 0.5) { float d = _Pic.Load(int3(i.p.xy, 0)).a; hide = saturate((d - i.z.x + i.z.y) * 8 + 0.5); if (hide <= 0) discard; }
                float3 g = 0; float al = 0; int k = (int)i.k; float2 p = i.a.xy;
                if (k == 0)
                {   // spark: a dot of r pixels and three soft halos
                    float r = i.a.z, d = length(p), r2 = r * r, d2 = d * d; g = i.b.rgb * (0.9 * saturate(r - d + 0.5) * i.c.a);
                    float h = 0; float3 s = float3(3, 10, 26), w = float3(1.2, 0.8, 0.35); for (int j = 0; j < 3; j++) { float v = s[j] * s[j]; h += w[j] * (1 - exp(-r2 / (2 * v))) * exp(-d2 / (2 * v + r2 * 0.5)); } g += i.c.rgb * (h * i.c.a);
                }
                else if (k == 1)
                {   // trail: x along (length in z), y across (width in w)
                    float L = i.a.z, w0 = i.a.w * 0.5; float in_ = saturate(p.x + 0.5) * saturate(L - p.x + 0.5) * saturate(w0 - abs(p.y) + 0.5); g = i.b.rgb * (in_ * i.c.a);
                    float h = 0; float3 s = float3(3, 9, 24), w = float3(1.2, 0.8, 0.4); for (int j = 0; j < 3; j++) { float q = 1 / (1.41421 * s[j]); h += w[j] * 0.25 * (Erf((L - p.x) * q) + Erf(p.x * q)) * (Erf((p.y + w0) * q) - Erf((p.y - w0) * q)); } g += i.c.rgb * (h * i.c.a);
                }
                else if (k == 2) g = i.c.rgb * (max(0, exp(-dot(p, p)) - 0.006) * i.c.a);                                                     // soft light
                else if (k == 3)
                {   // music note, r pixels big in z
                    float r = i.a.z; float2 q = p / r; float2 e = q - float2(-0.12, 0.42); e = float2(e.x * 0.9397 - e.y * 0.342, e.x * 0.342 + e.y * 0.9397); float d = (length(e / float2(0.24, 0.18)) - 1) * 0.2;
                    d = min(d, max(abs(q.x - 0.09) - 0.0375, abs(q.y + 0.12) - 0.5)); float2 a = float2(0.09, -0.62), b = float2(0.30, -0.40), f = float2(0.38, -0.16); float2 u = q - a, v = b - a; d = min(d, length(u - v * saturate(dot(u, v) / dot(v, v))) - 0.055); u = q - b; v = f - b; d = min(d, length(u - v * saturate(dot(u, v) / dot(v, v))) - 0.055);
                    float m = saturate(0.5 - d * r) * i.c.a; g = (i.c.rgb * 0.5 + 0.55) * m; al = 0.6 * m; float x = max(d, 0) * r; g += i.c.rgb * (i.c.a * min(1, r / 34) * (0.34 * exp(-x * x / 24) + 0.20 * exp(-x * x / 200) + 0.07 * exp(-x * x / 900)));
                }
                else if (k == 4) { al = i.c.a * exp(-dot(p, p) * 1.6); g = i.c.rgb * al; }                                     // smoke
                else if (k == 5) g = i.c.rgb * (saturate(i.a.w * 0.5 - abs(p.y) + 0.5) * saturate(p.x + 0.5) * saturate(i.a.z - p.x + 0.5) * i.c.a);   // plain streak
                else if (k == 6) { float u = p.y, wd = 1 - 0.55 * saturate(u); g = i.c.rgb * (pow(saturate(1.25 - abs(p.x) / wd), 1.3) * smoothstep(-0.05, 0.02, u) * i.c.a); }      // the light from the ship
                else if (k == 7) { float q = (length(p) - i.a.z) / i.a.w; g = i.c.rgb * (exp(-q * q) * i.c.a); }             // ring that flies out
                else if (k == 8) { float R = i.a.z, d = length(p); al = saturate((R - d) / 8) * (0.36 + 0.10 * sin(p.y * 0.22 + _MvT * 4 + sin(p.x * 0.05 + _MvT * 2) * 2)); g = i.c.rgb * al * 0.9; }   // seen through water
                else if (k == 11)
                {   // sharp star with four points, r in z
                    float r = i.a.z; float2 q = abs(p) / r; if (q.x < q.y) q = q.yx; float d = dot(q - float2(1, 0), float2(0.1289, 0.9917)); float2 e = q - float2(1, 0), f = float2(-0.885, 0.115); float m = saturate(0.5 - d * r) * i.c.a, x = d > 0 ? length(e - f * saturate(dot(e, f) / 0.7965)) * r : 0; g = i.b.rgb * m; al = 0.7 * m; float ed = saturate(1 - length(p) / (r + min(48, r * 1.4))); ed *= ed * (3 - 2 * ed); if (_Gam > 0.5) ed *= 0.4; g += i.c.rgb * (i.c.a * ed * (0.5 * exp(-x * x / 18) + 0.32 * exp(-x * x / 160) + 0.10 * exp(-x * x / 900)));
                }
                else if (k == 9) g = i.c.rgb * (saturate(1.15 - abs(p.x)) * smoothstep(1, 0.75, abs(p.x)) * i.c.a);           // the pulling beam
                else { float d = abs(length(p) - i.a.z); g = i.c.rgb * (saturate(i.a.w * 0.5 - d + 0.5) * i.c.a); al = 0; }      // thin circle
                if (_Gam > 0.5) g = pow(max(g - 0.03, 0), 0.7) * 0.85; return float4(g * hide, al * hide);
            }
            ENDHLSL
        }
    }
}
