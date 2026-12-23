// Blue sky, soft clouds and a sun, on a big ball round the camera.
Shader "FlexNyx/RealmSky"
{
    Properties { _Noise ("Noise", 2D) = "gray" {} _Clouds ("Clouds", Float) = 1 }
    SubShader
    {
        Tags { "RenderType"="Background" "RenderPipeline"="UniversalPipeline" "Queue"="Background" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "RealmCommon.hlsl"
            TEXTURE2D(_Noise); SAMPLER(sampler_Noise);
            CBUFFER_START(UnityPerMaterial)
                float4 _Noise_ST; float _Clouds;
            CBUFFER_END
            struct A { float4 p : POSITION; };
            struct V { float4 p : SV_POSITION; float3 d : TEXCOORD0; };
            V vert(A i) { V o; float3 w = TransformObjectToWorld(i.p.xyz); o.d = w - _WorldSpaceCameraPos; o.p = TransformWorldToHClip(w); return o; }
            half4 frag(V i) : SV_Target
            {
                float3 d = normalize(i.d); half up = saturate(d.y);
                half3 c = lerp((half3)_RealmHorizon.rgb, (half3)_RealmZenith.rgb, pow(up, 0.55h));
                float2 q = d.xz / (d.y + 0.16) * 0.085 + _Time.y * 0.0009;
                half n = SAMPLE_TEXTURE2D_LOD(_Noise, sampler_Noise, q, 0).r * 0.7h + SAMPLE_TEXTURE2D_LOD(_Noise, sampler_Noise, q * 3.1 + 0.3, 0).r * 0.3h;
                half k = smoothstep(0.53h, 0.63h, n) * smoothstep(0.02h, 0.16h, up) * (half)_Clouds; c = lerp(c, lerp((half3)_RealmHorizon.rgb, half3(1, 1, 1), 0.75h * (half)_RealmNight.z), k * 0.85h);
                // Stars: one here and there in a fine grid on the ball, each with its own size and twinkle. Clouds cover them.
                if (_RealmNight.y > 0.01)
                {
                    float3 g = d * 62.0, id = floor(g); float3 h = frac(sin(float3(dot(id, float3(127.1, 311.7, 74.7)), dot(id, float3(269.5, 183.3, 246.1)), dot(id, float3(113.5, 271.9, 124.6)))) * 43758.5453);
                    float far_ = length(frac(g) - 0.25 - 0.5 * h); half on = step(0.84, frac(h.x * 7.0 + h.y * 3.0)); half tw = 0.65h + 0.35h * sin(_Time.y * (1.0 + 2.0 * h.y) + h.x * 40.0);
                    c += half3(1.1, 1.2, 1.35) * (saturate(1.0 - far_ / (0.13 + 0.15 * h.y * h.y)) * saturate(on) * tw * (half)_RealmNight.y * (1.0h - k * 0.9h) * smoothstep(0.0h, 0.12h, up));
                    half band = smoothstep(0.42h, 0.0h, abs(dot((half3)d, half3(0.62, 0.35, 0.70)))) ; c += half3(0.10, 0.12, 0.24) * (band * (0.35h + n) * (half)_RealmNight.y * up);
                }
                float3 q3 = _RealmDisc.xyz; float s = dot(d, q3); half sun = 1.0h - (half)_RealmNight.w; half show = smoothstep(-0.04, 0.05, q3.y);
                c += (half3)_RealmSun.rgb * (sun * show * (half)(smoothstep(0.9975, 0.9985, s) * 1.2 + pow(saturate(s), 60.0) * 0.18));
                // The moon: big, soft, with a few grey seas and a halo.
                if (_RealmNight.w > 0.5)
                {
                    float3 mx = normalize(cross(float3(0, 1, 0), q3)), my = cross(q3, mx); float2 m = float2(dot(d, mx), dot(d, my)) / 0.062; float r = length(m); half disc = smoothstep(1.0, 0.94, r) * step(0.0, s);
                    half sea = smoothstep(0.42, 0.62, SAMPLE_TEXTURE2D_LOD(_Noise, sampler_Noise, m * 0.17 + 0.31, 0).r); c = lerp(c, lerp(half3(1.0, 0.97, 0.86), half3(0.78, 0.80, 0.84), sea * 0.75h) * 1.08h, disc * show); c += half3(0.42, 0.55, 0.9) * ((half)(exp(-max(0.0, r - 1.0) * 1.1) * 0.34 * step(0.0, s)) * (1.0h - disc) * show);
                }
                return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
