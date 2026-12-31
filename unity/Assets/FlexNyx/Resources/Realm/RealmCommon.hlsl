// Shared by the realm's shaders: one sun, sky and ground light, fog. Set from RealmLight.cs, so day and night only change a few colours.
#ifndef REALM_COMMON
#define REALM_COMMON
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
float4 _RealmSun, _RealmSunDir, _RealmSkyLight, _RealmGroundLight, _RealmHorizon, _RealmZenith;
float4 _RealmDisc, _RealmNight;      // where the sun or moon stands in the sky; x = how dark, y = stars, z = how white the clouds are, w = 1 when it is the moon
float4 _RealmStorm;                  // x = how much storm, y = the light of a lightning bolt, z = rainbow
float _Toon;                         // 1 = the cartoon look (Toon.cs): light or shade, nothing in between
half3 RealmSoft(half3 n)
{
    half s = saturate(dot(n, (half3)_RealmSunDir.xyz) * 0.8h + 0.2h);
    return lerp((half3)_RealmGroundLight.rgb, (half3)_RealmSkyLight.rgb, n.y * 0.5h + 0.5h) + (half3)_RealmSun.rgb * s;
}
half3 RealmLight(half3 n)
{
    if (_Toon < 0.5) return RealmSoft(n);
    half s = smoothstep(0.30h, 0.36h, saturate(dot(n, (half3)_RealmSunDir.xyz) * 0.8h + 0.2h));
    return lerp((half3)_RealmGroundLight.rgb, (half3)_RealmSkyLight.rgb, n.y * 0.2h + 0.66h) * lerp(half3(0.88, 0.84, 1.04), half3(1, 1, 1), s) + (half3)_RealmSun.rgb * (0.80h * s);
}
// Inside places: up to six lamps (xyz, 1 / reach) light things corner by corner. Set from RealmInside.cs.
float4 _RealmLamp[6], _RealmLampColor[6]; float _RealmLamps;
half3 RealmLamps(float3 w, float3 n)
{
    half3 s = 0; if (_RealmLamps < 0.5) return s;
    for (int i = 0; i < 6; i++) { if (i >= (int)_RealmLamps) break; float3 d = _RealmLamp[i].xyz - w; float l = length(d); half k = saturate(1.0 - l * _RealmLamp[i].w); s += (half3)_RealmLampColor[i].rgb * (k * k * (half)(0.4 + 0.6 * saturate(dot(n, d / max(l, 0.01))))); }
    return s;
}
// The forest is a little grey while its moths are gone. x = how much, y = how far the colour has come back, zw = from where.
float4 _RealmFade;
half RealmFaded(float2 xz) { return _RealmFade.x < 0.001 ? 0 : (half)(_RealmFade.x * smoothstep(_RealmFade.y, _RealmFade.y + 60.0, distance(xz, _RealmFade.zw))); }
half3 RealmPale(half3 c, half k) { half g = dot(c, half3(0.33, 0.52, 0.15)); return lerp(c, half3(g * 1.03h, g, g * 0.98h), k); }
#endif
