// A painted view in the story movies: the year outside Flex's window, the Fire Realm behind the giant doors.
Shader "FlexNyx/Movie Picture"
{
    Properties { _BaseMap ("Picture", 2D) = "black" {} }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+10" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" } Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap); float4 _A, _B; float _Mix, _Mul; float4 _MvEye, _MvFwd;
            struct A { float4 p : POSITION; float2 u : TEXCOORD0; }; struct V { float4 p : SV_POSITION; float2 u : TEXCOORD0; float z : TEXCOORD1; };
            V vert(A i) { V o; float3 w = TransformObjectToWorld(i.p.xyz); o.p = TransformWorldToHClip(w); o.u = i.u; o.z = dot(w - _MvEye.xyz, _MvFwd.xyz); return o; }
            float4 frag(V i) : SV_Target { float4 a = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.u * _A.xy + _A.zw), b = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.u * _B.xy + _B.zw); float3 c = pow(max(lerp(a.rgb, b.rgb, _Mix), 0), 2.2) * _Mul; return float4(c, i.z); }
            ENDHLSL
        }
    }
}
