// Level 2's sea: clear over the sand, small waves that roll in and run up the beach, foam where they end. The mesh (RealmBeachLook.cs) brings the height of the sand under every point in uv.x.
Shader "FlexNyx/RealmShore"
{
    Properties { _Noise ("Noise", 2D) = "gray" {} _Tide ("How far the waves run up", Float) = 0.17 _Speed ("How often they come", Float) = 0.62 _Swell ("How high they roll", Float) = 0.55 }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-50" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "RealmCommon.hlsl"
            TEXTURE2D(_Noise); SAMPLER(sampler_Noise); float _Tide, _Speed, _Swell;
            struct A { float4 p : POSITION; float2 uv : TEXCOORD0; };
            struct V { float4 p : SV_POSITION; float3 w : TEXCOORD0; float3 d : TEXCOORD1; half fog : TEXCOORD2; };
            // x = height of the water here, y = how much of it is the crest of a wave
            float2 Sea(float g, float along)
            {
                float t = _Time.y * _Speed * 6.2832, ph = g * 2.2 - t + sin(along * 0.05) * 0.8; float s = saturate(sin(ph) * 0.5 + 0.5); s *= s; s *= s;
                float in_ = smoothstep(-4.2, -2.2, g) * smoothstep(-0.05, -0.75, g); return float2(_Tide * sin(t + 0.6) + s * in_ * _Swell, s * in_);
            }
            V vert(A i) { V o; o.w = TransformObjectToWorld(i.p.xyz); float2 s = Sea(i.uv.x, o.w.z); o.w.y += s.x; o.p = TransformWorldToHClip(o.w); o.d = float3(s.x - i.uv.x, s.y, i.uv.x); o.fog = ComputeFogFactor(o.p.z); return o; }
            half4 frag(V i) : SV_Target
            {
                half d = (half)min(i.d.x, 12.0); clip(d + 0.03h); float t = _Time.y; float3 toCam = _WorldSpaceCameraPos - i.w; float far_ = length(toCam); half3 v = (half3)(toCam / far_);
                half a = SAMPLE_TEXTURE2D(_Noise, sampler_Noise, i.w.xz * 0.035 + t * float2(0.011, 0.007)).r, b = SAMPLE_TEXTURE2D(_Noise, sampler_Noise, i.w.xz * 0.05 - t * float2(0.009, 0.013)).r, e = SAMPLE_TEXTURE2D(_Noise, sampler_Noise, i.w.xz * 0.16 + t * float2(0.02, 0.0)).r;
                half calm = saturate(1.0 - far_ / 420.0); half3 n = normalize(half3((a - 0.5h) * 0.18h * calm, 1, (b - 0.5h) * 0.18h * calm));
                half3 c = lerp(half3(0.62, 1.10, 0.98), half3(0.12, 0.84, 0.88), smoothstep(0.1h, 2.2h, d)); c = lerp(c, half3(0.04, 0.48, 0.70), smoothstep(2.0h, 8.0h, d));
                c *= 0.92h + 0.16h * (a + b); c += 0.10h * smoothstep(0.60h, 0.72h, max(a, b)) * calm; c *= (half3)_RealmSkyLight.rgb * 0.75h + (half3)_RealmSun.rgb * 0.45h;
                half fres = pow(1.0h - saturate(dot(n, v)), 4.0h); c = lerp(c, (half3)_RealmHorizon.rgb, fres * 0.45h);
                half3 h = normalize(v + (half3)_RealmSunDir.xyz); c += (half3)_RealmSun.rgb * smoothstep(0.985h, 0.999h, dot(n, h)) * 0.8h * calm;
                half edge = smoothstep(0.26h, 0.05h, d + (e - 0.5h) * 0.16h), lace = smoothstep(0.55h, 0.35h, d) * smoothstep(0.56h, 0.64h, e) * 0.6h, crest = smoothstep(0.42h, 0.80h, (half)i.d.y + (e - 0.5h) * 0.5h);
                half foam = saturate(edge + lace + crest); c = lerp(c, half3(1, 1, 1) * ((half3)_RealmSkyLight.rgb * 0.9h + (half3)_RealmSun.rgb * 0.6h + 0.16h), foam * 0.92h);
                half alpha = saturate(lerp(0.38h, 1.0h, smoothstep(0.0h, 2.4h, d)) + fres * 0.3h + foam * 0.65h);
                return half4(MixFog(c, i.fog), alpha);
            }
            ENDHLSL
        }
    }
}
