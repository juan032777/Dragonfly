// The pieces of the white shell flying off: every corner knows its piece; the piece turns and flies by the clock.
Shader "FlexNyx/Movie Shards"
{
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" } Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #include "Movie.hlsl"
            float4 _PcC[120], _PcV[120]; float _U;
            struct AA { float4 p : POSITION; float4 n : NORMAL; }; struct V { float4 p : SV_POSITION; float3 w : TEXCOORD0; float3 n : TEXCOORD1; nointerpolation float k : TEXCOORD2; };
            float3 Turn(float3 v, float3 a, float s, float c) { return v * c + cross(a, v) * s + a * dot(a, v) * (1 - c); }
            V vert(AA v)
            {
                V o; int i = (int)round(v.p.w); float3 c0 = _PcC[i].xyz, sv = _PcV[i].xyz, d = normalize(c0 - float3(-0.1, 0.2, 0) + 1e-5), vel = d * (4.2 + 2.2 * abs(sv.x)) + sv * 0.9; float dr = (1 - exp(-_U * 1.5)) / 1.5, a = _PcC[i].w * dr * 1.3, k = 1 - smoothstep(0.75, 1.35, _U); float3 ax = normalize(sv + 1e-5); float s = sin(a), c = cos(a);
                o.w = Turn(v.p.xyz, ax, s, c) * k + c0 + vel * dr - float3(0, 2.6 * _U * _U, 0); o.n = Turn(v.n.xyz, ax, s, c); o.k = round(v.n.w * 127 / 40); o.p = mul(UNITY_MATRIX_VP, float4(o.w, 1)); return o;
            }
            float4 frag(V i) : SV_Target
            {
                float q = 0.12 + exp(-_U * 3.5); float3 c = float3(0.80, 0.83, 0.92), e = float3(0.055, 0.06, 0.085); if (i.k > 1.5) { q += 0.30; c = float3(0.7, 0.42, 0.12); e = float3(1, 0.55, 0.10) * q; } else if (i.k > 0.5) { c = float3(0.80, 0.74, 0.74); e = float3(0.05 + 0.20 * q, 0.045 + 0.10 * q, 0.05 + 0.02 * q); }
                return Hazed(MovieLit(i.w, i.n, c, e, 0.33, 1), i.w);
            }
            ENDHLSL
        }
    }
}
