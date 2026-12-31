// The land: one big painted picture (with the shade already in it) plus fine grain up close.
Shader "FlexNyx/RealmGround"
{
    Properties { _BaseMap ("Ground picture", 2D) = "white" {} _Noise ("Noise", 2D) = "gray" {} }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+10" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "RealmCommon.hlsl"
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap); TEXTURE2D(_Noise); SAMPLER(sampler_Noise);
            struct A { float4 p : POSITION; float3 n : NORMAL; };
            struct V { float4 p : SV_POSITION; float3 w : TEXCOORD0; half3 light : TEXCOORD1; half3 fog : TEXCOORD2; };
            V vert(A i)
            {
                V o; o.w = TransformObjectToWorld(i.p.xyz); o.p = TransformWorldToHClip(o.w); o.light = RealmSoft((half3)TransformObjectToWorldNormal(i.n));
                o.fog = half3(ComputeFogFactor(o.p.z), saturate(1.0 - distance(o.w, _WorldSpaceCameraPos) / 130.0), RealmFaded(o.w.xz)); return o;
            }
            half4 frag(V i) : SV_Target
            {
                half3 c = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.w.xz / 1430.0 + 0.5).rgb;
                half g = SAMPLE_TEXTURE2D(_Noise, sampler_Noise, i.w.xz * 0.08).r + SAMPLE_TEXTURE2D(_Noise, sampler_Noise, i.w.xz * 0.35).r - 1.0h;
                g = _Toon > 0.5 ? (smoothstep(0.06h, 0.10h, g) - smoothstep(0.06h, 0.10h, -g)) * 0.22h : g; c *= 1.0h + g * 0.24h * i.fog.y; c = RealmPale(c, i.fog.z);
                return half4(MixFog(c * (i.light + (_RealmLamps > 0.5 ? RealmLamps(i.w, float3(0, 1, 0)) : 0)), i.fog.x), 1);
            }
            ENDHLSL
        }
    }
}
