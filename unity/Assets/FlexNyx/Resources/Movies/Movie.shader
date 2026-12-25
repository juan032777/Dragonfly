// Everything solid in the story movies: the sets (colour in every corner) and the characters (a small picture of flat colours, bones on the graphics chip).
Shader "FlexNyx/Movie"
{
    Properties { _Pal ("Colours", 2D) = "white" {} _InfOn ("Shell", Float) = 0 _Skip ("Hidden parts", Float) = 0 }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" } Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #include "Movie.hlsl"
            float4 _Warm, _InfA /*white front, reach of the cracks, width, light*/; float _InfOn, _Skip, _Eyes;
            #include "MovieShell.hlsl"
            struct V { float4 p : SV_POSITION; float3 w : TEXCOORD0; float3 n : TEXCOORD1; float4 c : TEXCOORD2; float4 e : TEXCOORD3; float4 r : TEXCOORD4; };
            V vert(MA v)
            {
                V o; Place(v, o.w, o.n); o.p = TransformWorldToHClip(o.w); o.r = 0;
                if (_Skin > 0.5) { int k = (int)round(v.u.x * 255.0); o.c = _Pal.Load(int3(k, 0, 0)); o.e = float4(_Pal.Load(int3(k, 1, 0)).rgb, o.c.a); o.c.a = 1; o.r = float4(v.p.xyz * _Dec.w + _Dec.xyz, (((int)_Eyes >> k) & 1) ? 0 : 1); if (_Skip > 0.5 && k >= (int)_Skip) o.p = float4(0, 0, -2, 0); }
                else { float3 h = pow(abs(v.c.rgb), 2.2); o.c = float4(h * v.u.z, v.c.a); o.e = float4(h * v.u.y * 4 + _Warm.rgb * v.u.w, v.u.x); }
                return o;
            }
            float4 frag(V i) : SV_Target
            {
                if (_EggW > 0) { float3 q = mul(_EggI, float4(i.w, 1)).xyz - _EggC.xyz; float3 t = q / float3(0.60, 0.82, 0.60); float al = dot(q, _EggD.xyz); clip(max(0.93 - length(t), min(al - 0.42, _EggW - length(q - al * _EggD.xyz)))); }
                float3 c = i.c.rgb, e = i.e.rgb; float sh = i.e.a; if (_InfOn > 0.5 && i.r.w > 0.5) Shell(float3(-i.r.x, -i.r.z, i.r.y), c, e, sh); return Hazed(MovieLit(i.w, i.n, c, e, sh, i.c.a), i.w);
            }
            ENDHLSL
        }
        Pass
        {
            Tags { "LightMode"="MovieShade" } Cull Off ColorMask 0 ZWrite On ZTest LEqual
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #include "Movie.hlsl"
            float4 vert(MA v) : SV_POSITION { float3 w, n; Place(v, w, n); return mul(_MvShV, float4(w, 1)); }
            half4 frag() : SV_Target { return 0; }
            ENDHLSL
        }
        Pass
        {
            Tags { "LightMode"="GoldOutline" } Cull Off ZWrite Off ZTest Always
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #include "Movie.hlsl"
            float4x4 _GfVP;
            float4 vert(MA v) : SV_POSITION { float3 w, n; Place(v, w, n); return mul(_GfVP, float4(w, 1)); }
            half4 frag() : SV_Target { return 1; }
            ENDHLSL
        }
    }
}
