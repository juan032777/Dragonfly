// A Heartglow: a glowing glass ball with a smooth dark heart beating inside, and eight turning rays. One look for the whole game (P, Dec 24; claude/heartglow-look.md).
// The movies draw it in plain light over the finished picture (_Lin 1); everywhere else it stands in the level like any other thing.
Shader "FlexNyx/Heartglow"
{
    Properties { _Heart ("Shape of the heart", 2D) = "black" {} _Kind ("Which", Float) = 0 _Lt ("Light", Color) = (0.86,1,0.78,1) _Md ("Main", Color) = (0.44,0.93,0.36,1) _Dk ("Heart colour", Color) = (0.09,0.42,0.13,1) _Alive ("Alive", Float) = 1 _Rays ("Rays", Float) = 1 _Beat ("Beat (-1 = by the clock)", Float) = -1 _Lin ("Movie", Float) = 0 _Size ("Size", Float) = 1 _Pull ("Towards the camera", Float) = 0 _ZT ("Hidden by things in front", Float) = 4 _Tol ("Room", Float) = 0 }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+20" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" } Cull Off ZWrite Off ZTest [_ZT] Blend One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_Heart); SAMPLER(sampler_Heart); TEXTURE2D(_Pic); float _Kind, _Alive, _Rays, _Beat, _Lin, _Size, _Tol, _Clock, _Pull; float4 _Lt, _Md, _Dk, _MvEye, _MvFwd;
            struct A { float4 p : POSITION; }; struct V { float4 p : SV_POSITION; float2 u : TEXCOORD0; float z : TEXCOORD1; float t : TEXCOORD2; float b : TEXCOORD3; };
            #define FAR 4.7
            float Beat(float t) { float u = frac(t / 1.5), a = (u - 0.10) / 0.055, b = (u - 0.27) / 0.06; return min(1, exp(-a * a) + 0.65 * exp(-b * b)); }
            V vert(A i)
            {
                V o; float3 c = float3(UNITY_MATRIX_M[0].w, UNITY_MATRIX_M[1].w, UNITY_MATRIX_M[2].w), r = UNITY_MATRIX_V[0].xyz, u = UNITY_MATRIX_V[1].xyz; float s = length(float3(UNITY_MATRIX_M[0].x, UNITY_MATRIX_M[1].x, UNITY_MATRIX_M[2].x)) * _Size;
                float ext = _Alive > 0.02 ? (_Rays > 0.02 ? FAR : 4.2) : 1.05; float3 w = c + (r * i.p.x + u * i.p.y) * s * ext * 2 + normalize(_WorldSpaceCameraPos - c) * _Pull; o.p = mul(UNITY_MATRIX_VP, float4(w, 1)); o.u = i.p.xy * 2 * ext; o.z = dot(c - _MvEye.xyz, _MvFwd.xyz) - s * 1.35 - _Tol; o.t = _Lin > 0.5 ? _Clock : _Time.y + _Kind * 0.31; o.b = _Beat < -0.5 ? Beat(o.t) : _Beat; return o;
            }
            float h3(float3 p) { p = frac(p * 0.1031); p += dot(p, p.zyx + 31.32); return frac((p.x + p.y) * p.z); }
            float ns(float3 p) { float3 i = floor(p), f = p - i; f = f * f * (3 - 2 * f); float2 e = float2(0, 1); return lerp(lerp(lerp(h3(i), h3(i + e.yxx), f.x), lerp(h3(i + e.xyx), h3(i + e.yyx), f.x), f.y), lerp(lerp(h3(i + e.xxy), h3(i + e.yxy), f.x), lerp(h3(i + e.xyy), h3(i + 1), f.x), f.y), f.z); }
            float fb(float3 p) { return 0.62 * ns(p) + 0.38 * ns(p * 2.03); }
            float High(float2 p) { float k = SAMPLE_TEXTURE2D_LOD(_Heart, sampler_Heart, p / 1.6 + 0.5, 0).r * 2; return k >= 1 ? -1 : 0.5 * 0.57 * sqrt(1 - pow(max(k, 0.0001), 2.353)); }     // how far the heart comes forward here
            float4 frag(V i) : SV_Target
            {
                float hide = 1; if (_Lin > 0.5 && _Tol < 90) { hide = saturate((_Pic.Load(int3(i.p.xy, 0)).a - i.z) * 12 + 0.5); }
                float2 q = i.u; float d = length(q), b = i.b, t = i.t; float3 lt = _Lt.rgb, md = _Md.rgb, dk = _Dk.rgb; float3 g = 0; float px = max(fwidth(q.x), 1e-4);
                if (_Alive > 0.02)
                {
                    g = md * pow(saturate(1 - d / (4.2 + 0.5 * b)), 2.2) * (0.40 + 0.16 * b) + (md * 0.7 + lt * 0.3) * pow(saturate(1 - d / 2), 1.6) * (0.5 + 0.3 * b); g *= _Alive;
                    if (_Rays > 0.02 && d > 0.6)
                    {
                        float a = atan2(-q.y, q.x), r = 0; for (int k = 0; k < 2; k++) { float ph = k ? 0.39 : 0, sp = k ? -1 : 1, ln = k ? 2.3 + 0.35 * b : 3.3 + 0.25 * b, w0 = k ? 0.13 : 0.17, m = k ? 0.42 : 0.62; float th = (a - ph - t * sp * 0.1309) * 1.27324; float f = abs(th - round(th)) * 0.7854 * d, wd = w0 * saturate(1 - (d - 0.8) / (ln - 0.8)); r += pow(saturate(1 - f / (wd + 1e-4)), 1.1) * pow(saturate(1 - (d - 0.7) / (ln - 0.7)), 1.3) * m; }
                        g += (md * 0.65 + lt * 0.35) * (r * _Rays * _Alive);
                    }
                }
                g = min(g, 1.5); if (_Lin > 0.5) g = pow(max(g, 0), 1.9); float al = saturate((1 - d) / px + 0.5); float3 col = 0;
                if (al > 0)
                {
                    float2 pp = q * min(1, 0.999 / max(d, 1e-4)); float3 p = float3(pp, sqrt(max(0, 1 - dot(pp, pp)))), n = p, rd = normalize(float3(pp, -6)); float ndv = saturate(-dot(n, rd)), eta = 0.862, k = 1 - eta * eta * (1 - ndv * ndv); float3 r2 = normalize(rd * eta + n * (eta * ndv - sqrt(k))); float e1 = -2 * dot(p, r2);
                    float sw = 0.42 * sin(t * 1.0472), cs = cos(sw), sn = sin(sw), gr = 1 / (1 + 0.10 * b); float3 hp = float3(p.x * cs - p.z * sn, p.y, p.x * sn + p.z * cs) * gr, hr = float3(r2.x * cs - r2.z * sn, r2.y, r2.x * sn + r2.z * cs); float zz = 0.2, L = e1; bool hit = false; float3 at = hp;
                    [unroll] for (int j = 0; j < 5; j++) { at = hp + hr * ((zz - hp.z) / min(hr.z, -0.05)); float h = High(at.xy); hit = h > -0.5; zz = lerp(zz, max(h, 0), 0.8); }
                    float3 bn = float3(0, 0, 1); if (hit) { float e = 0.02; float2 f = float2(max(High(at.xy + float2(e, 0)), 0) - max(High(at.xy - float2(e, 0)), 0), max(High(at.xy + float2(0, e)), 0) - max(High(at.xy - float2(0, e)), 0)) / (2 * e); bn = normalize(float3(-f, 1)); bn = float3(bn.x * cs + bn.z * sn, bn.y, -bn.x * sn + bn.z * cs); L = length(at - hp) / gr; }
                    float3 sum = 0; const int K = 7; for (int z = 0; z < K; z++)
                    {
                        float3 x = p + r2 * (L * (z + 0.5) / K); float r = length(x), gl = exp(-r * r * 3.4), w; 
                        if (_Kind < 0.5) { float a = atan2(x.z, x.x) + x.y * 2.2 - t * 0.7; w = smoothstep(0.55, 0.95, 0.5 + 0.5 * sin(a * 3 + 3 * fb(x * 2))); }
                        else if (_Kind < 1.5) w = smoothstep(0.42, 0.72, fb(float3(x.x * 2.6, x.y * 1.7 - t * 1.5, x.z * 2.6)) - 0.22 * x.y);
                        else if (_Kind < 2.5) { float su = 0.16 * sin(x.x * 4 + t * 2) + 0.05 * sin(x.z * 7 - t * 3); w = x.y < su - 0.05 ? 0.32 + 0.75 * smoothstep(0.5, 0.62, ns(float3(x.x * 4, x.y * 4 + t * 0.8, x.z * 4))) : 0.05; if (abs(x.y - su + 0.05) < 0.06) w = 1.5; }
                        else if (_Kind < 3.5) w = smoothstep(0.55, 0.95, 0.5 + 0.5 * sin(atan2(x.z, x.x) * 2 + length(x.xz) * 5 + x.y * 7 - t * 2.2));
                        else { w = smoothstep(0.45, 0.75, fb(float3(x.x * 2.2 + t * 0.15, x.y * 2.2, x.z * 2.2))) * 0.8; float3 c6 = x * 7, f6 = floor(c6); if (h3(f6 + 2.3) > 0.93) { float3 fr = c6 - f6 - 0.5; w += 7 * exp(-dot(fr, fr) * 30); } }
                        float wt = L / K; w *= smoothstep(1.02, 0.75, r); sum += (md * 0.35 + lt * 0.75) * (w * wt * 0.5) + (lt * 0.7 + 0.5) * (gl * wt * (0.34 + 0.26 * b));
                    }
                    float3 sun = normalize(float3(-0.72, 0.86, 0.42)); col = (md * (0.60 + 0.20 * n.y) + dk * 0.30) * 0.86 + sum + (lt * 0.6 + 0.4) * (smoothstep(0.95, 0.35, length(pp - float2(-0.33, 0.40))) * 0.22);
                    if (hit) { float df = saturate(dot(bn, sun)), nr = saturate(-dot(bn, r2)), sp = pow(saturate(dot(bn, normalize(sun - r2))), 26); float3 h2 = p + r2 * L; float core = exp(-dot(h2.xy + float2(0, 0.02), h2.xy + float2(0, 0.02)) * 7); float ed = pow(1 - nr, 3); float3 hc = dk * (0.60 + 0.55 * df) + md * (0.16 * smoothstep(0.2, 1, bn.y) + 0.5 * ed) + (md * 0.8 + lt * 0.2) * (core * (0.04 + 0.34 * b)) + (lt * 0.6 + 0.4) * (sp * 0.55); col = hc + sum * 0.16; }
                    col += (lt * 0.75 + 0.25) * (pow(1 - ndv, 2.6) * 0.7) + lt * (smoothstep(0.62, 0.95, saturate(dot(n, normalize(float3(0.7, -0.5, 0.3))))) * 0.28);
                    float nh = dot(n, normalize(sun - rd)), n2 = dot(n, normalize(normalize(float3(-1.05, 0.42, 0.42)) - rd)); col += smoothstep(0.984, 0.994, nh) * 0.8 + smoothstep(0.997, 0.9985, n2) * 0.7 + smoothstep(0.80, 1, nh) * 0.10; float rim = smoothstep(0.20, 0.06, ndv); col = lerp(col, dk * 0.9, rim * 0.72);
                    col = saturate(col); float3 dead = dot(col, float3(0.3, 0.55, 0.15)) * float3(0.42, 0.44, 0.52); col = lerp(dead, col, _Alive); if (_Lin > 0.5) col = pow(col, 2.2) * (1.02 + 0.22 * b * _Alive);
                }
                return float4((g * (1 - al) + col * al) * hide, al * hide);
            }
            ENDHLSL
        }
    }
}
