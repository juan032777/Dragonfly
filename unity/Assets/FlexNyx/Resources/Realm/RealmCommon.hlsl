// Shared by the realm's shaders: one sun, sky and ground light, fog. Set from RealmLight.cs, so day and night only change a few colours.
#ifndef REALM_COMMON
#define REALM_COMMON
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
float4 _RealmSun, _RealmSunDir, _RealmSkyLight, _RealmGroundLight, _RealmHorizon, _RealmZenith;
half3 RealmLight(half3 n)
{
    half s = saturate(dot(n, (half3)_RealmSunDir.xyz) * 0.8h + 0.2h);
    return lerp((half3)_RealmGroundLight.rgb, (half3)_RealmSkyLight.rgb, n.y * 0.5h + 0.5h) + (half3)_RealmSun.rgb * s;
}
#endif
