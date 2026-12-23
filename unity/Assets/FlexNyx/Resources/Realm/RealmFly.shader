// Fireflies: small soft lights that wander about their own spot and blink. All the moving is done here, so hundreds cost almost nothing.
Shader "FlexNyx/RealmFly"
{
    Properties { _Color ("Colour", Color) = (1,0.86,0.36,1) _Size ("Size", Float) = 0.34 }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+5" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend One One
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "RealmCommon.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _Color; float _Size;
            CBUFFER_END
            struct A { float4 p : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct V { float4 p : SV_POSITION; float2 q : TEXCOORD0; half k : TEXCOORD1; };
            V vert(A i)
            {
                V o; UNITY_SETUP_INSTANCE_ID(i); float3 at = float3(UNITY_MATRIX_M._m03, UNITY_MATRIX_M._m13, UNITY_MATRIX_M._m23); float s = UNITY_MATRIX_M._m00, h = frac(sin(dot(at.xz, float2(12.9898, 78.233))) * 43758.5453), t = _Time.y;
                at += float3(sin(t * (0.7 + h) + h * 40.0), 0.55 * sin(t * (1.1 + h * 0.7) + h * 90.0), cos(t * (0.6 + h * 0.8) + h * 60.0)) * 0.55 * min(1.0, s);
                float d = distance(at, _WorldSpaceCameraPos), size = _Size * s * (1.0 + d * 0.018); half blink = saturate(0.55 + 0.75 * sin(t * (1.3 + h * 1.4) + h * 70.0)); o.k = (0.25h + 0.75h * blink) * (half)saturate((d - 1.2) * 0.8) * (half)saturate((110.0 - d) / 40.0);
                float3 r = UNITY_MATRIX_V[0].xyz, u = UNITY_MATRIX_V[1].xyz; o.q = i.p.xy * 2.0; o.p = TransformWorldToHClip(at + (r * i.p.x + u * i.p.y) * size * 2.6); return o;
            }
            half4 frag(V i) : SV_Target
            {
                half r = (half)length(i.q); half core = smoothstep(0.30h, 0.16h, r), halo = saturate(1.0h - r); halo *= halo * halo; return half4(((half3)_Color.rgb * (halo * 0.75h) + half3(1.5, 1.35, 0.95) * core) * i.k, 1);
            }
            ENDHLSL
        }
    }
}
