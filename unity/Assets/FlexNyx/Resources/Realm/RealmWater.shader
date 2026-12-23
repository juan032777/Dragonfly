// Lake, bog and sea: clear at the shore, deep teal further out, moving ripples, sun glints and a foam line.
Shader "FlexNyx/RealmWater"
{
    Properties { _Depth ("Depth", 2D) = "white" {} _Noise ("Noise", 2D) = "gray" {} _Pond ("Even depth for ponds", Float) = 0 _PondGlow ("Shines by itself", Float) = 0 }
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
            TEXTURE2D(_Depth); SAMPLER(sampler_Depth); TEXTURE2D(_Noise); SAMPLER(sampler_Noise);
            float _Pond, _PondGlow;
            struct A { float4 p : POSITION; };
            struct V { float4 p : SV_POSITION; float3 w : TEXCOORD0; half fog : TEXCOORD1; };
            V vert(A i) { V o; o.w = TransformObjectToWorld(i.p.xyz); o.p = TransformWorldToHClip(o.w); o.fog = ComputeFogFactor(o.p.z); return o; }
            half4 frag(V i) : SV_Target
            {
                float2 uv = i.w.xz / 1430.0 + 0.5; half inside = step(abs(uv.x - 0.5), 0.499) * step(abs(uv.y - 0.5), 0.499);
                half d = lerp(1.0h, SAMPLE_TEXTURE2D_LOD(_Depth, sampler_Depth, uv, 0).r, inside); d = _Pond > 0 ? (half)_Pond : d; float t = _Time.y;
                half a = SAMPLE_TEXTURE2D(_Noise, sampler_Noise, i.w.xz * 0.035 + t * float2(0.011, 0.007)).r, b = SAMPLE_TEXTURE2D(_Noise, sampler_Noise, i.w.xz * 0.05 - t * float2(0.009, 0.013)).r;
                float3 toCam = _WorldSpaceCameraPos - i.w; float far_ = length(toCam); half3 v = (half3)(toCam / far_);
                half calm = saturate(1.0 - far_ / 420.0); half3 n = normalize(half3((a - 0.5h) * 0.16h * calm, 1, (b - 0.5h) * 0.16h * calm));
                half3 c = lerp(half3(0.36, 0.80, 0.72), half3(0.10, 0.50, 0.53), smoothstep(0.02h, 0.45h, d)); c = lerp(c, half3(0.045, 0.30, 0.38), smoothstep(0.4h, 1.0h, d));
                c *= 0.9h + 0.2h * (a + b); c += 0.10h * smoothstep(0.60h, 0.72h, max(a, b)) * calm; c *= (half3)_RealmSkyLight.rgb * 0.75h + (half3)_RealmSun.rgb * 0.45h;
                half fres = pow(1.0h - saturate(dot(n, v)), 4.0h); c = lerp(c, (half3)_RealmHorizon.rgb, fres * 0.55h);
                half3 h = normalize(v + (half3)_RealmSunDir.xyz); c += (half3)_RealmSun.rgb * (1.0h + 1.4h * (half)_RealmNight.x) * smoothstep(0.985h, 0.999h, dot(n, h)) * 0.7h * calm;
                c += (half)_PondGlow * half3(0.03, 0.24, 0.32) * (0.7h + 0.8h * a);
                half wave = sin(d * 95.0h - t * 1.6 + a * 7.0h) * 0.5h + 0.5h; half foam = smoothstep(0.075h, 0.0h, d) * (0.45h + 0.55h * wave) + smoothstep(0.16h, 0.06h, d) * smoothstep(0.86h, 1.0h, wave) * 0.55h;
                c = lerp(c, half3(1, 1, 1), saturate(foam) * 0.8h);
                half alpha = saturate(lerp(0.42h, 0.94h, smoothstep(0.0h, 0.75h, d)) + fres * 0.3h + foam * 0.4h);
                return half4(MixFog(c, i.fog), alpha);
            }
            ENDHLSL
        }
    }
}
