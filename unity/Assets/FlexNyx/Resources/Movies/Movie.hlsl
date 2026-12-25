// The story movies' own light: one key light with a shadow, two soft lights, sky and ground light, lamps, haze. The numbers come from the films (Tools/art/preview/movies).
// The movie camera paints plain light into a picture with room above white; MoviePost turns it into what you see. Alpha = how far away it is.
#ifndef FN_MOVIE
#define FN_MOVIE
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
float4 _MvL[6], _MvAmb[2], _MvLampP[10], _MvLampC[10], _MvHaze, _MvHazeD, _MvEye, _MvFwd; float _MvLamps, _MvShadow;
float4 _Dec, _Decb; float _Skin; float4x4 _Bones[26]; TEXTURE2D(_Pal); float4x4 _EggI; float4 _EggD, _EggC; float _EggW;
struct MA { float4 p : POSITION; float4 n : NORMAL; float4 c : COLOR; float4 u : TEXCOORD0; float4 w : TEXCOORD1; float4 i : TEXCOORD2; };
void Place(MA v, out float3 p, out float3 n)
{
    if (_Skin > 0.5)
    {
        float4 q = float4(v.p.xyz * _Dec.w + _Dec.xyz, 1); int4 b = (int4)round(v.i * 255.0);
        float4x4 m = _Bones[b.x] * v.w.x + _Bones[b.y] * v.w.y + _Bones[b.z] * v.w.z + _Bones[b.w] * v.w.w; p = mul(m, q).xyz; n = mul((float3x3)m, v.n.xyz);
    }
    else { p = TransformObjectToWorld(v.p.xyz); n = mul((float3x3)UNITY_MATRIX_M, v.n.xyz); }
}
TEXTURE2D_SHADOW(_MvShade); float4x4 _MvShS, _MvShV; float4 _MvShI;      // the movie's own shadow picture, as big as in the films (MovieShade.cs)
half Key(float3 w, float3 n)
{
    if (_MvShadow < 0.5) return 1; float3 q = w + n * 0.05 + _MvL[0].xyz * 0.04; float3 s = mul(_MvShS, float4(q, 1)).xyz; if (any(abs(s.xy - 0.5) > 0.495) || s.z <= 0 || s.z >= 1) return 1; float t = _MvShI.x * 1.6; half k = 0;
    k += SAMPLE_TEXTURE2D_SHADOW(_MvShade, sampler_LinearClampCompare, s + float3(-t, -t * 0.4, 0)); k += SAMPLE_TEXTURE2D_SHADOW(_MvShade, sampler_LinearClampCompare, s + float3(t * 0.4, -t, 0));
    k += SAMPLE_TEXTURE2D_SHADOW(_MvShade, sampler_LinearClampCompare, s + float3(t, t * 0.4, 0)); k += SAMPLE_TEXTURE2D_SHADOW(_MvShade, sampler_LinearClampCompare, s + float3(-t * 0.4, t, 0)); return k * 0.25;
}
// c = colour, e = its own light, shine
float3 MovieLit(float3 w, float3 n, float3 c, float3 e, float shine, float ao)
{
    float3 v = normalize(w - _MvEye.xyz); n = normalize(n); if (dot(n, v) > 0) n = -n; half s = Key(w, n);
    float hm = 0.5 + 0.5 * n.y; float3 li = lerp(_MvAmb[1].rgb, _MvAmb[0].rgb, hm) * ao, sp = 0;
    [unroll] for (int j = 0; j < 3; j++)
    {
        float3 d = _MvL[j * 2].xyz, q = _MvL[j * 2 + 1].rgb; float k = j == 0 ? s : 1; li += saturate(dot(n, d)) * q * (j == 0 ? s : 0.35 + 0.65 * ao);
        float h = saturate(dot(n, normalize(d - v))); h *= h; h *= h; h *= h; h *= h; h *= h; sp += h * k * q;
    }
    for (int i = 0; i < 10; i++)
    {
        if (i >= (int)_MvLamps) break; float3 d = _MvLampP[i].xyz - w; float d2 = dot(d, d), r = _MvLampP[i].w, u = saturate(1 - d2 * r);
        li += _MvLampC[i].rgb * (u * u / (1 + 6 * d2 * r) * saturate(dot(d, n) / sqrt(d2 + 1e-6) * 0.8 + 0.2) * (0.4 + 0.6 * ao));
    }
    return min(c * li + e + sp * shine, 3);
}
float4 Hazed(float3 c, float3 w) { float z = dot(w - _MvEye.xyz, _MvFwd.xyz); float q = (1 - exp(-min(z, 400) / _MvHazeD.x)) * _MvHaze.a; return float4(c * (1 - q) + _MvHaze.rgb * q, z); }
#endif
