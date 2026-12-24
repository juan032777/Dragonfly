// The title screen's dusk: colours, moon and stars of the approved picture (Tools/art/opening/title.jpg).
Shader "FlexNyx/TitleSky"
{
    Properties { _Noise ("Noise", 2D) = "gray" {} _Moon ("Moon, direction and size", Vector) = (0,0.5,1,0.2) }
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
            TEXTURE2D(_Noise); SAMPLER(sampler_Noise); float4 _Moon;
            struct A { float4 p : POSITION; };
            struct V { float4 p : SV_POSITION; float3 d : TEXCOORD0; };
            V vert(A i) { V o; float3 w = TransformObjectToWorld(i.p.xyz); o.d = w - _WorldSpaceCameraPos; o.p = TransformWorldToHClip(w); return o; }
            half4 frag(V i) : SV_Target
            {
                float3 d = normalize(i.d); half v = (half)(0.5 - 0.667 * tan(clamp(asin(clamp(d.y, -1.0, 1.0)) - 0.225, -1.2, 1.2)));
                half3 c = lerp(half3(0.055, 0.060, 0.19), half3(0.15, 0.125, 0.38), smoothstep(-0.2h, 0.22h, v)); c = lerp(c, half3(0.42, 0.24, 0.56), smoothstep(0.18h, 0.44h, v)); c = lerp(c, half3(0.86, 0.47, 0.42), smoothstep(0.42h, 0.61h, v)); c = lerp(c, half3(1.0, 0.75, 0.46), smoothstep(0.59h, 0.73h, v));
                float3 m = normalize(_Moon.xyz), mx = normalize(cross(float3(0, 1, 0), m)), my = cross(m, mx); float2 q = float2(dot(d, mx), dot(d, my)) / _Moon.w; float r = dot(d, m) > 0.0 ? length(q) : 9.0;
                float3 g = d * 58.0, id = floor(g); float3 h = frac(sin(float3(dot(id, float3(127.1, 311.7, 74.7)), dot(id, float3(269.5, 183.3, 246.1)), dot(id, float3(113.5, 271.9, 124.6)))) * 43758.5453);
                half star = (half)(saturate(1.0 - length(frac(g) - 0.25 - 0.5 * h) / (0.05 + 0.09 * h.y * h.y)) * step(0.80, frac(h.x * 7.0 + h.y * 3.0)) * (0.7 + 0.3 * sin(_Time.y * (0.6 + h.y) + h.x * 40.0)));
                c += half3(1.0, 0.95, 0.9) * star * smoothstep(0.56h, 0.30h, v) * (half)smoothstep(1.05, 1.2, r);
                half n = SAMPLE_TEXTURE2D_LOD(_Noise, sampler_Noise, q * 0.11 + 0.37, 0).r; half3 face = half3(1.0, 0.90, 0.70) * (0.92h + 0.22h * n);
                c += half3(0.95, 0.70, 0.45) * (half)(0.42 * exp(-max(0.0, r - 0.9) * 1.9)); c = lerp(c, face, (half)smoothstep(1.012, 0.988, r));
                return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
