// The title screen's place (Tools/art/title_set.py): colours on the corners, light or shade with a hard edge, grass that sways, sparks that drift and twinkle.
Shader "FlexNyx/TitleSet"
{
    Properties { [Enum(UnityEngine.Rendering.BlendMode)] _Src ("Source", Float) = 1 [Enum(UnityEngine.Rendering.BlendMode)] _Dst ("Behind", Float) = 0 _Depth ("Writes depth", Float) = 1 [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Hidden side", Float) = 2 }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend [_Src] [_Dst]
            ZWrite [_Depth]
            Cull [_Cull]
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "RealmCommon.hlsl"
            struct A { float4 p : POSITION; float4 n : NORMAL; half4 c : COLOR; float2 u : TEXCOORD0; };
            struct V { float4 p : SV_POSITION; half4 c : COLOR; half4 n : TEXCOORD0; };
            V vert(A i)
            {
                V o; float3 w;
                if (i.u.x < -0.5) { float t = _Time.y, b = i.u.y; float3 q = i.p.xyz + float3(0.35 * sin(t * 0.31 + b), 0.45 * sin(t * 0.23 + b * 1.7), 0); w = TransformObjectToWorld(q + float3(i.n.xy, 0) * 0.11 * (0.55 + 0.45 * sin(t * (1.1 + 0.6 * frac(b)) + b * 3.0))); }
                else { w = TransformObjectToWorld(i.p.xyz); w.x += i.u.x * (sin(_Time.y * 1.3 + i.u.y) + 0.4 * sin(_Time.y * 2.9 + i.u.y * 1.7)); }
                o.p = TransformWorldToHClip(w); o.n = half4(TransformObjectToWorldDir(i.n.xyz, false), i.n.w);
                #ifdef UNITY_COLORSPACE_GAMMA
                o.c = i.c;
                #else
                o.c = half4(SRGBToLinear(i.c.rgb), i.c.a);
                #endif
                return o;
            }
            half4 frag(V i) : SV_Target
            {
                half s = smoothstep(0.02h, 0.07h, dot(normalize(i.n.xyz + half3(0, 0, 0.0001)), half3(-0.409, 0.584, -0.701))); half3 c = i.c.rgb * lerp(half3(0.48, 0.41, 0.72), half3(1, 1, 1), max(s, 1.0h - step(0.5h, i.n.w))); return half4(c, i.c.a);
            }
            ENDHLSL
        }
    }
}
