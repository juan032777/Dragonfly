// Glowing gold cracks over a rock (a second skin on the same shape). Only Infinite Nyx can break it.
Shader "FlexNyx/Gold Crack"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" } Blend One One ZWrite Off Offset -1, -1 Cull Back
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float4 _InfA; float _Beat;
            #include "MovieShell.hlsl"
            struct V { float4 p : SV_POSITION; float3 w : TEXCOORD0; };
            V vert(float4 p : POSITION) { V o; o.w = TransformObjectToWorld(p.xyz); o.p = TransformWorldToHClip(o.w); return o; }
            float4 frag(V i) : SV_Target
            {
                float3 r = i.w; float3 q = r + float3(Ns(r.y * 2, r.z * 2, r.x * 2), Ns(r.z * 2, r.x * 2, r.y * 2), Ns(r.x * 2 + 2, r.y * 2, r.z * 2)) * 0.10; float e = Cell(q, 0.85), far = length(_WorldSpaceCameraPos - i.w), wd = 0.022 + far * 0.0008; float a = 1 - saturate((e - wd) / (0.02 + far * 0.0008)), h = exp(-e / 0.11); float k = 0.75 + 0.25 * sin(_Time.y * 3 + r.y); return float4((float3(1, 0.88, 0.45) * a + float3(1, 0.55, 0.12) * h * 0.55) * k, 0);
            }
            ENDHLSL
        }
    }
}
