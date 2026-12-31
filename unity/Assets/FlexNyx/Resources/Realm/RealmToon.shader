// Flex and Nyx in the cartoon look: two flat tones with a hard edge between them, a small hard highlight, their own glow. See Toon.cs.
Shader "FlexNyx/RealmToon"
{
    Properties { _BaseColor ("Colour", Color) = (1,1,1,1) [HDR] _EmissionColor ("Glow", Color) = (0,0,0,1) _Cut ("Where the shade starts", Float) = 0.12 _Shine ("Highlight", Float) = 1 }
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
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor, _EmissionColor; float _Cut, _Shine;
            CBUFFER_END
            struct A { float4 p : POSITION; float3 n : NORMAL; };
            struct V { float4 p : SV_POSITION; half3 n : TEXCOORD0; half3 v : TEXCOORD1; half3 lamp : TEXCOORD2; half fog : TEXCOORD3; };
            V vert(A i) { V o; float3 w = TransformObjectToWorld(i.p.xyz), n = normalize(TransformObjectToWorldNormal(i.n)); o.p = TransformWorldToHClip(w); o.n = (half3)n; o.v = (half3)normalize(_WorldSpaceCameraPos - w); o.lamp = RealmLamps(w, n); o.fog = ComputeFogFactor(o.p.z); return o; }
            half4 frag(V i) : SV_Target
            {
                half3 n = normalize(i.n), v = normalize(i.v), sun = (half3)_RealmSunDir.xyz; half lit = smoothstep((half)_Cut - 0.02h, (half)_Cut + 0.02h, dot(n, sun));
                half3 soft = lerp((half3)_RealmGroundLight.rgb, (half3)_RealmSkyLight.rgb, 0.68h); half3 l = soft * lerp(half3(0.96, 0.92, 1.10), half3(1, 1, 1), lit) + (half3)_RealmSun.rgb * (0.78h * lit) + i.lamp; l = max(l, half3(0.98, 0.95, 1.06) * (1.0h - 0.75h * (half)_RealmNight.x));      // seen from behind he stands in the shade most of the time: his colours have to show there too
                half rim = smoothstep(0.62h, 0.68h, 1.0h - saturate(dot(n, v))) * smoothstep(-0.15h, 0.15h, n.y + 0.35h * dot(n, sun)); half3 c = (half3)_BaseColor.rgb; half hi = smoothstep(0.955h, 0.965h, dot(n, normalize(v + sun))) * lit * (half)_Shine; c = c * l + (c * 0.7h + 0.05h) * hi * (half3)_RealmSun.rgb + (c * 0.8h + 0.05h) * rim * (half)_Shine * (half3)_RealmSkyLight.rgb + (half3)_EmissionColor.rgb;
                return half4(MixFog(c, i.fog), 1);
            }
            ENDHLSL
        }
    }
}
