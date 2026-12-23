// Falling water: white and pale blue streaks sliding down a ribbon. uv.x across, uv.y metres down, colour.a fades the ends.
Shader "FlexNyx/RealmFall"
{
    Properties { _Noise ("Noise", 2D) = "gray" {} _Glow ("Shines by itself", Float) = 0 }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-40" }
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
            TEXTURE2D(_Noise); SAMPLER(sampler_Noise); float _Glow;
            struct A { float4 p : POSITION; float2 uv : TEXCOORD0; half4 c : COLOR; };
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; half2 k : TEXCOORD1; };
            V vert(A i) { V o; o.p = TransformObjectToHClip(i.p.xyz); o.uv = i.uv; o.k = half2(ComputeFogFactor(o.p.z), i.c.a); return o; }
            half4 frag(V i) : SV_Target
            {
                half s = SAMPLE_TEXTURE2D(_Noise, sampler_Noise, float2(i.uv.x * 0.9, i.uv.y * 0.022 - _Time.y * 0.34)).r + SAMPLE_TEXTURE2D(_Noise, sampler_Noise, float2(i.uv.x * 2.3 + 0.4, i.uv.y * 0.04 - _Time.y * 0.55)).r;
                half edge = smoothstep(0.0h, 0.16h, i.uv.x) * smoothstep(1.0h, 0.84h, i.uv.x);
                half3 c = lerp(half3(0.55, 0.84, 0.95), half3(1, 1, 1), smoothstep(0.75h, 1.25h, s)) * (0.45h + 0.55h * (half3)_RealmSkyLight.rgb + 0.25h * (half3)_RealmSun.rgb);
                c += (half)_Glow * lerp(half3(0.04, 0.34, 0.46), half3(0.30, 0.62, 0.66), smoothstep(0.8h, 1.3h, s));
                return half4(MixFog(c, i.k.x), saturate(edge * (0.62h + 0.45h * s) * i.k.y));
            }
            ENDHLSL
        }
    }
}
