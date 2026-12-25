// Nyx turning into a white statue, and the golden cracks: cells on her resting shape (Tools/art/preview/render_shell.c, in Blender's axes).
float Ns(float x, float y, float z) { return sin(x * 1.7 + sin(y * 2.3 + z)) * 0.5 + sin(y * 3.1 + sin(z * 1.9 + x * 1.3)) * 0.3 + sin(z * 4.3 + x * 3.7) * 0.2; }
float3 Rnd3(float3 p) { p = frac(p * float3(0.1031, 0.1030, 0.0973)); p += dot(p, p.yxz + 33.33); return frac((p.xxy + p.yxx) * p.zyx); }
float Cell(float3 p, float s)
{
    float3 q = p * s, b = floor(q), a = 0, c2 = 0; float d1 = 1e9, d2 = 1e9;
    for (int i = -1; i < 2; i++) for (int j = -1; j < 2; j++) for (int k = -1; k < 2; k++) { float3 g = b + float3(i, j, k), c = g + Rnd3(g + 60), v = c - q; float d = dot(v, v); if (d < d1) { d2 = d1; c2 = a; d1 = d; a = c; } else if (d < d2) { d2 = d; c2 = c; } }
    return (d2 - d1) / (2 * (length(a - c2) + 1e-4)) / s;
}
void Shell(float3 r, inout float3 c, inout float3 e, inout float sh)
{
    float fr = _InfA.x - (r.x + Ns(r.x * 3, r.y * 3, r.z * 3) * 0.16 - 0.22 * abs(r.y)); if (fr > 0)
    {
        c = float3(0.80, 0.83, 0.92); e = float3(0.055, 0.06, 0.085); sh = 0.35; if (_InfA.y > 0)
        {
            float d = sqrt((r.x - 0.45) * (r.x - 0.45) + r.y * r.y * 0.55 + (r.z - 0.1) * (r.z - 0.1)) + Ns(r.x * 7, r.y * 7, r.z * 7) * 0.12, g = saturate((_InfA.y - d) * 5), wd = _InfA.z * g;
            if (wd > 0) { float3 q = r + float3(Ns(r.y * 9, r.z * 9, r.x * 9), Ns(r.z * 9, r.x * 9, r.y * 9), Ns(r.x * 9 + 2, r.y * 9, r.z * 9)) * 0.035; float ed = Cell(q, 3), a = 1 - saturate((ed - wd) / (0.006 + wd * 0.5)), hl = exp(-ed / (0.035 + wd * 2)) * g; c *= 1 - a; e += _InfA.w * float3(a * 1.6 + hl * 0.34, a * 1.15 + hl * 0.20, a * 0.42 + hl * 0.035); }
        }
    }
    if (_InfA.x < 4) e += exp(-abs(fr) / 0.035) * float3(1.5, 1.6, 1.9);
}
