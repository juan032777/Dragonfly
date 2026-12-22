// Clear helmets: only the shine and the edge show.
Shader "FlexNyx/RealmGlass"
{
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+10" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "RealmCommon.hlsl"
            struct A { float4 p : POSITION; float3 n : NORMAL; };
            struct V { float4 p : SV_POSITION; half3 n : TEXCOORD0; half3 v : TEXCOORD1; };
            V vert(A i) { V o; float3 w = TransformObjectToWorld(i.p.xyz); o.p = TransformWorldToHClip(w); o.n = (half3)TransformObjectToWorldNormal(i.n); o.v = (half3)normalize(_WorldSpaceCameraPos - w); return o; }
            half4 frag(V i) : SV_Target
            {
                half3 n = normalize(i.n), v = normalize(i.v); half rim = pow(1.0h - saturate(dot(n, v)), 2.5h), shine = pow(saturate(dot(n, normalize(v + (half3)_RealmSunDir.xyz))), 60.0h);
                return half4(half3(0.78, 0.92, 1) + shine, saturate(0.06h + rim * 0.55h + shine * 0.8h));
            }
            ENDHLSL
        }
    }
}
