// The dark line of the cartoon look: the back of the thing, a little bigger. As wide on the screen near and far, but thinner and thinner from 9 m on, never wider than 1 cm, and gone at 45 m. See Toon.cs.
Shader "FlexNyx/RealmInk"
{
    Properties { _Wide ("Width (part of the screen's height)", Float) = 0.0008 _ByNormal ("Things: along the normal, and the normal says which side is the back", Float) = 0 [Enum(UnityEngine.Rendering.CullMode)] _Side ("Leaves out", Float) = 1 _Ink ("Colour", Color) = (0.035,0.025,0.075,1) }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+1" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Cull [_Side]
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "RealmCommon.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _Ink; float _Wide, _ByNormal, _Side;
            CBUFFER_END
            struct A { float4 p : POSITION; float3 n : NORMAL; float4 t : TANGENT; };
            struct V { float4 p : SV_POSITION; half2 fog : TEXCOORD0; };
            V vert(A i)
            {
                V o; float3 w = TransformObjectToWorld(i.p.xyz), n = normalize(TransformObjectToWorldNormal(_ByNormal > 0.5 ? i.n : i.t.xyz)); float4 c = TransformWorldToHClip(w); float d = c.w;
                float wide = min(_Wide * 2.0 * d / abs(UNITY_MATRIX_P._m11), 0.012) * saturate(9.0 / max(d, 0.1)) * saturate((45.0 - d) / 15.0); if (d < 0.3) wide = 0; o.p = TransformWorldToHClip(w + n * wide); o.fog = half2(ComputeFogFactor(o.p.z), _ByNormal > 0.5 ? dot(n, _WorldSpaceCameraPos - w) : -1);
                // the whole thing or nothing: a single corner moved away would pull a long black spike across the picture
                if (distance(float3(UNITY_MATRIX_M._m03, UNITY_MATRIX_M._m13, UNITY_MATRIX_M._m23), _WorldSpaceCameraPos) > 60.0) o.p = float4(2, 2, 2, 1); return o;
            }
            half4 frag(V i) : SV_Target { clip(-i.fog.y); return half4(MixFog((half3)_Ink.rgb, i.fog.x), 1); }
            ENDHLSL
        }
    }
}
