// Turns the movie camera's plain light into the picture: soft where it is out of focus, a glow round bright things, darker corners, the films' own curve.
Shader "FlexNyx/Movie Post"
{
    HLSLINCLUDE
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
    TEXTURE2D(_A); TEXTURE2D(_B); TEXTURE2D(_C); TEXTURE2D(_D2); SAMPLER(sampler_LinearClamp_); float4 _Step, _Lens /*1/focus, strength, , */, _Post /*brightness, corners, fade, time*/, _Flash, _Shut /*v, a, b, grade*/, _Wake /*x, y, R, on*/, _WakeC; float2 _Film;
    #define SMP(t, u) SAMPLE_TEXTURE2D_LOD(t, sampler_LinearClamp_, u, 0)
    struct V { float4 p : SV_POSITION; float2 u : TEXCOORD0; };
    struct A { float4 p : POSITION; };
    V vert(A i) { V o; o.p = float4(i.p.xy, 0.5, 1); o.u = i.p.xy * 0.5 + 0.5;
    #if UNITY_UV_STARTS_AT_TOP
        o.u.y = 1 - o.u.y;
    #endif
        return o; }
    float4 Down(V i) : SV_Target { float2 s = _Step.xy; float4 a = SMP(_A, i.u + float2(-s.x, -s.y)) + SMP(_A, i.u + float2(s.x, -s.y)) + SMP(_A, i.u + float2(-s.x, s.y)) + SMP(_A, i.u + s); return float4(min(a.rgb * 0.25, 8), a.a * 0.25); }
    float4 Blur(V i) : SV_Target { float2 s = _Step.xy; float3 c = SMP(_A, i.u).rgb * 0.2270; c += (SMP(_A, i.u + s * 1.3846).rgb + SMP(_A, i.u - s * 1.3846).rgb) * 0.3162; c += (SMP(_A, i.u + s * 3.2308).rgb + SMP(_A, i.u - s * 3.2308).rgb) * 0.0703; return float4(c, SMP(_A, i.u).a); }
    float4 Bright(V i) : SV_Target { float3 c = SMP(_A, i.u).rgb; c = min(c, 2.2) * saturate((max(c.r, max(c.g, c.b)) - 0.92) / 0.5); return float4(c, 1); }
    float4 Focus(V i) : SV_Target
    {
        float4 a = SMP(_A, i.u); if (_Lens.y <= 0) return a; float z = a.a; float co = min(z > 5000 ? _Lens.x : abs(1 / max(z, 0.3) - _Lens.x), 9) * _Lens.y; float k1 = saturate(co / 1.8), k2 = saturate((co - 1.8) / 3.2);
        float3 c = lerp(a.rgb, SMP(_B, i.u).rgb, k1); c = lerp(c, SMP(_C, i.u).rgb, k2); return float4(c, a.a);
    }
    float4 Final(V i) : SV_Target
    {
        float3 f = SMP(_A, i.u).rgb; float2 q = (i.u - 0.5) * _Film; float d = length(i.u - 0.5); f += _Flash.rgb;
        if (_Shut.w > 0) { float l = dot(f, float3(0.3, 0.55, 0.15)); f = f * (1 - _Shut.w) + l * float3(0.86, 0.95, 1.12) * _Shut.w; }
        if (_Wake.w > 0) { float r = length((q - _Wake.xy) * float2(864, 1080)), k = _Wake.w > 1.5 ? saturate((r - _Wake.z) / 150) : saturate((r - 90) / 200); float l = dot(f, float3(0.3, 0.55, 0.15)); float e = (r - _Wake.z - 60) / 70; f = lerp(f, f * 0.18 + l * float3(0.78, 0.9, 1.12) * 0.697, k) + (_Wake.w > 1.5 ? _WakeC.rgb * exp(-e * e) : 0); }
        if (_Shut.x > 0) f *= 1 - _Shut.x * saturate(_Shut.y + d * _Shut.z);
        f += SMP(_B, i.u).rgb * 0.22 + SMP(_C, i.u).rgb * 0.18 + SMP(_D2, i.u).rgb * 0.15; f *= 1 - _Post.y * saturate(d - 0.35) * 1.8; f *= _Post.z * _Post.x;
        f = max(f, 0); f = lerp(f, 0.8 + 0.2 * tanh((f - 0.8) / 0.45), step(0.8, f)); f = pow(saturate(f), 1 / 2.2); f += (frac(sin(dot(i.p.xy + _Post.w, float2(12.9898, 78.233))) * 43758.5) - 0.5) / 255; return float4(f, 1);
    }
    ENDHLSL
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" } Cull Off ZWrite Off ZTest Always
        Pass { HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment Down
            ENDHLSL }
        Pass { HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment Blur
            ENDHLSL }
        Pass { HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment Bright
            ENDHLSL }
        Pass { HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment Focus
            ENDHLSL }
        Pass { HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment Final
            ENDHLSL }
    }
}
