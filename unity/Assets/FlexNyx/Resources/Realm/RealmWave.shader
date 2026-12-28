// Level 2's giant wave: one small picture of flat colours like RealmSuit, seen from both sides, and pale lines of water that slide up the wall and over the roof.
Shader "FlexNyx/RealmWave"
{
    Properties { _BaseMap ("Colours", 2D) = "white" {} _Flash ("Flash", Float) = 0 _Lift ("Extra soft light", Float) = 0 _Shine ("Shine", Float) = 1 _Axis ("Height and depth of the tunnel's middle, how fast, 0 = tunnel or 1 / height for the wave from outside", Vector) = (0,0,1,0) }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "RealmCommon.hlsl"
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap); float _Flash, _Lift, _Shine; float4 _Axis;
            struct A { float4 p : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; };
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; half3 n : TEXCOORD1; half3 v : TEXCOORD2; half fog : TEXCOORD3; float3 w : TEXCOORD4; };
            V vert(A i) { V o; float3 w = TransformObjectToWorld(i.p.xyz); o.p = TransformWorldToHClip(w); o.uv = i.uv; o.w = w; o.n = (half3)TransformObjectToWorldNormal(i.n); o.v = (half3)normalize(_WorldSpaceCameraPos - w); o.fog = ComputeFogFactor(o.p.z); return o; }
            float Hash(float x) { return frac(sin(x * 12.9898) * 43758.5453); }
            half4 frag(V i, half face : VFACE) : SV_Target
            {
                half3 n = normalize(i.n) * (face > 0 ? 1.0h : -1.0h), v = normalize(i.v); half3 c = SAMPLE_TEXTURE2D_LOD(_BaseMap, sampler_BaseMap, float2(i.uv.x, 0.25), 0).rgb, g = SAMPLE_TEXTURE2D_LOD(_BaseMap, sampler_BaseMap, float2(i.uv.x, 0.75), 0).rgb;
                half3 l = RealmLight(n) + (half)saturate(_RealmLamps) * 0.35h + (half)_Lift * half3(1.0, 0.93, 0.84) * (0.75h + 0.25h * n.y); half shine = pow(saturate(dot(n, normalize(v + (half3)_RealmSunDir.xyz))), 36.0h); half rim = pow(1.0h - saturate(dot(n, v)), 3.0h);
                c = c * l + shine * 0.45h * (half)_Shine * (half3)_RealmSun.rgb + rim * 0.22h * (half3)_RealmSkyLight.rgb + g * 1.25h; 
                // up = how far along the curve: round the middle of the tunnel, or simply the height for the wave seen from the beach.
                float up = _Axis.w > 0 ? (i.w.y - _Axis.x) * _Axis.w * 3.0 : atan2(i.w.y - _Axis.x, i.w.z - _Axis.y) + 1.5708, wide = _Axis.w > 0 ? 0.16 : 0.9, across = i.w.x * wide + up * 0.35, cell = floor(across), h = Hash(cell);
                float run = frac(up * 0.30 + h - _Time.y * _Axis.z * (0.35 + 0.3 * h)); half line_ = (half)(smoothstep(0.5, 0.36, abs(frac(across) - 0.5) * (2.2 + 3.0 * h)) * smoothstep(0.0, 0.25, run) * smoothstep(0.62, 0.3, run)) * (half)step(0.35, Hash(cell + 7.0)) * (half)smoothstep(0.05, 0.5, up);
                half band = (half)(0.5 + 0.5 * sin(up * 5.0 - _Time.y * _Axis.z * 4.0 + sin(i.w.x * 0.3) * 1.5)); c *= 0.94h + 0.14h * band; c += line_ * half3(0.34, 0.46, 0.46);
                c = lerp(c, half3(1, 1, 1), (half)_Flash);
                return half4(MixFog(c, i.fog), 1);
            }
            ENDHLSL
        }
    }
}
