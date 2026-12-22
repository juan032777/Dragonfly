// The light the Greys come down in, and the soft light posts over things to find. uv.y 0 = bottom, 1 = top. It breathes slowly; it never flashes.
Shader "FlexNyx/RealmBeam"
{
    Properties { _Color ("Colour", Color) = (0.5,1,0.7,1) _Noise ("Noise", 2D) = "gray" {} _Power ("Power", Float) = 1 }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+20" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend One One
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "RealmCommon.hlsl"
            TEXTURE2D(_Noise); SAMPLER(sampler_Noise); float4 _Color; float _Power;
            struct A { float4 p : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; };
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; half3 n : TEXCOORD1; half3 v : TEXCOORD2; };
            V vert(A i) { V o; float3 w = TransformObjectToWorld(i.p.xyz); o.p = TransformWorldToHClip(w); o.uv = i.uv; o.n = (half3)TransformObjectToWorldNormal(i.n); o.v = (half3)(_WorldSpaceCameraPos - w); return o; }
            half4 frag(V i) : SV_Target
            {
                half2 a = normalize(i.n.xz + 1e-4h), b = normalize(i.v.xz + 1e-4h); half face = abs(dot(a, b)); half s = SAMPLE_TEXTURE2D(_Noise, sampler_Noise, float2(i.uv.x * 2.0, i.uv.y * 1.5 + _Time.y * 0.22)).r;
                half k = face * face * (0.35h + 0.75h * s) * smoothstep(1.0h, 0.55h, i.uv.y) * (0.75h + 0.6h * smoothstep(0.12h, 0.0h, i.uv.y));
                return half4((half3)_Color.rgb * k * (half)_Power, 1);
            }
            ENDHLSL
        }
    }
}
