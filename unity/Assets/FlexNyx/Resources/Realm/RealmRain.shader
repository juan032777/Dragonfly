// Rain: thin streaks in a box that goes along with the camera. Each streak knows its own place in the box (in the normal); falling and wrapping round happen here.
Shader "FlexNyx/RealmRain"
{
    Properties { _Power ("Power", Float) = 1 }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+30" }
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
            CBUFFER_START(UnityPerMaterial)
                float _Power;
            CBUFFER_END
            struct A { float4 p : POSITION; float3 seed : NORMAL; };
            struct V { float4 p : SV_POSITION; half a : TEXCOORD0; half x : TEXCOORD1; };
            V vert(A i)
            {
                V o; const float3 box = float3(38, 26, 38); float3 fall = float3(3.4, -25.0 - 7.0 * i.seed.x, 1.6), eye = _WorldSpaceCameraPos;
                float3 at = i.seed * box + fall * _Time.y; at = eye + (frac((at - eye) / box) - 0.5) * box;
                float3 along = normalize(fall), side = normalize(cross(along, at - eye)); float d = distance(at, eye);
                float3 w = at - along * (i.p.y * (0.75 + 0.5 * i.seed.z)) + side * (i.p.x * (0.010 + 0.0011 * d));
                o.p = TransformWorldToHClip(w); o.a = (half)(saturate((d - 1.6) * 0.5) * saturate((19.0 - d) / 7.0) * (0.10 + 0.32 * i.p.y) * step(i.seed.y * 0.96, _Power)); o.x = 0; return o;
            }
            half4 frag(V i) : SV_Target { return half4((half3)_RealmSkyLight.rgb * 0.9h + half3(0.34, 0.38, 0.42), i.a); }
            ENDHLSL
        }
    }
}
