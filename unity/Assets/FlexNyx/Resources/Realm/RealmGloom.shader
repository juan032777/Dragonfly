// Level 2's cave: one small picture of flat colours like RealmSuit, lit corner by corner by the nearest lamps (mushrooms that sing, the light he carries).
Shader "FlexNyx/RealmGloom"
{
    Properties { _BaseMap ("Colours", 2D) = "white" {} _Flash ("Flash", Float) = 0 _Lift ("Extra soft light", Float) = 0 _Shine ("Shine", Float) = 1 _Tint ("Tint", Color) = (1,1,1,1) }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "RealmCommon.hlsl"
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap); float _Flash, _Lift, _Shine; float4 _Tint;
            struct A { float4 p : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; };
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; half3 n : TEXCOORD1; half3 v : TEXCOORD2; half fog : TEXCOORD3; half3 lamp : TEXCOORD4; };
            V vert(A i) { V o; float3 w = TransformObjectToWorld(i.p.xyz); o.p = TransformWorldToHClip(w); o.uv = i.uv; o.n = (half3)TransformObjectToWorldNormal(i.n); o.v = (half3)normalize(_WorldSpaceCameraPos - w); o.fog = ComputeFogFactor(o.p.z); o.lamp = RealmLamps(w, (float3)o.n); return o; }
            half4 frag(V i) : SV_Target
            {
                half3 n = normalize(i.n), v = normalize(i.v); half3 c = SAMPLE_TEXTURE2D_LOD(_BaseMap, sampler_BaseMap, float2(i.uv.x, 0.25), 0).rgb, g = SAMPLE_TEXTURE2D_LOD(_BaseMap, sampler_BaseMap, float2(i.uv.x, 0.75), 0).rgb;
                half3 l = RealmLight(n) + i.lamp + (half)_Lift * half3(1.0, 0.93, 0.84) * (0.75h + 0.25h * n.y); half shine = pow(saturate(dot(n, normalize(v + (half3)_RealmSunDir.xyz))), 36.0h); half rim = pow(1.0h - saturate(dot(n, v)), 3.0h);
                c = c * (half3)_Tint.rgb * l + shine * 0.45h * (half)_Shine * (half3)_RealmSun.rgb + rim * 0.22h * (half3)_RealmSkyLight.rgb + g * 1.25h; c = lerp(c, half3(1, 1, 1), (half)_Flash);
                return half4(MixFog(c, i.fog), 1);
            }
            ENDHLSL
        }
    }
}
