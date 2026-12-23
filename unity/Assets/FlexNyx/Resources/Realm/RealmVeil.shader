// Thin glowing skin: the siren's fins and veils. Clear in the middle, brighter toward the edge, seen from both sides.
Shader "FlexNyx/RealmVeil"
{
    Properties { _Color ("Colour", Color) = (0.35,0.85,0.95,1) }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+8" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "RealmCommon.hlsl"
            float4 _Color;
            struct A { float4 p : POSITION; float3 n : NORMAL; };
            struct V { float4 p : SV_POSITION; half3 n : TEXCOORD0; half3 v : TEXCOORD1; };
            V vert(A i) { V o; float3 w = TransformObjectToWorld(i.p.xyz); o.p = TransformWorldToHClip(w); o.n = (half3)TransformObjectToWorldNormal(i.n); o.v = (half3)normalize(_WorldSpaceCameraPos - w); return o; }
            half4 frag(V i) : SV_Target { half rim = 1.0h - abs(dot(normalize(i.n), normalize(i.v))); return half4((half3)_Color.rgb * (0.62h + 0.6h * rim), 0.34h + 0.42h * rim); }
            ENDHLSL
        }
    }
}
