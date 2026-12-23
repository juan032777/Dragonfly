// The cargo ship's shield: clear in the middle, bright at the rim, with a slow pattern of cells moving over it.
Shader "FlexNyx/RealmBubble"
{
    Properties { _Color ("Colour", Color) = (0.4,1,0.6,1) _Noise ("Noise", 2D) = "gray" {} _Power ("Power", Float) = 1 }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+15" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "RealmCommon.hlsl"
            TEXTURE2D(_Noise); SAMPLER(sampler_Noise); float4 _Color; float _Power;
            struct A { float4 p : POSITION; float3 n : NORMAL; };
            struct V { float4 p : SV_POSITION; float3 o : TEXCOORD0; half3 n : TEXCOORD1; float3 v : TEXCOORD2; };
            V vert(A i) { V o; float3 w = TransformObjectToWorld(i.p.xyz); o.p = TransformWorldToHClip(w); o.o = i.p.xyz; o.n = (half3)normalize(i.p.xyz); o.v = _WorldSpaceCameraPos - w; return o; }
            half4 frag(V i) : SV_Target
            {
                half rim = 1.0h - abs(dot(normalize((half3)TransformObjectToWorldNormal(i.n)), (half3)normalize(i.v))); half edge = rim * rim * rim;
                float2 q = float2(atan2(i.o.x, i.o.z) * 0.95, i.o.y * 5.0); half s = SAMPLE_TEXTURE2D(_Noise, sampler_Noise, q * 0.35 + _Time.y * float2(0.02, 0.05)).r; half lines_ = smoothstep(0.045h, 0.0h, abs(s - 0.5h)); half bands = smoothstep(0.93h, 1.0h, sin(i.o.y * 26.0 - _Time.y * 1.1));
                half k = saturate((edge * 0.95h + lines_ * 0.30h + bands * 0.10h + 0.05h) * (half)_Power); return half4((half3)_Color.rgb * k, k * 0.55h);
            }
            ENDHLSL
        }
    }
}
