// The game's name in front of everything, with a light that runs over it now and then.
Shader "FlexNyx/TitleLetters"
{
    Properties { _MainTex ("Letters", 2D) = "white" {} _Shine ("Where the light is", Float) = -1 _Alpha ("Alpha", Float) = 1 }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+400" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest Always
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "RealmCommon.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex); float _Shine, _Alpha;
            struct A { float4 p : POSITION; float2 uv : TEXCOORD0; };
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; };
            V vert(A i) { V o; o.p = TransformWorldToHClip(TransformObjectToWorld(i.p.xyz)); o.uv = i.uv; return o; }
            half4 frag(V i) : SV_Target
            {
                half4 t = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv); half k = (half)saturate(1.0 - abs(i.uv.x + i.uv.y * 0.35 - _Shine) / 0.10); k = k * k * (3.0h - 2.0h * k);
                return half4(t.rgb + (t.rgb * 0.5h + 0.25h) * k, t.a * (half)_Alpha);
            }
            ENDHLSL
        }
    }
}
