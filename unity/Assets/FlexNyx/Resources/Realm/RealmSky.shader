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
                half k = smoothstep(0.53h, 0.63h, n) * smoothstep(0.02h, 0.16h, up) * (half)_Clouds; c = lerp(c, lerp((half3)_RealmHorizon.rgb, half3(1, 1, 1), 0.75h), k * 0.85h);
                half s = dot((half3)d, (half3)_RealmSunDir.xyz); c += (half3)_RealmSun.rgb * (smoothstep(0.9975h, 0.9985h, s) * 1.2h + pow(saturate(s), 60.0h) * 0.18h);
                return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
