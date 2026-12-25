using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace FlexNyx.Gameplay.Movies
{
    /// <summary>The shadow of the key light, made like in the films: a square picture round the middle of the scene, as wide as the film says.</summary>
    public partial class MoviePlayer
    {
        readonly List<Renderer> casters = new List<Renderer>(); RenderTexture shade; CommandBuffer shadeCb; Vector3 shadeAt, shadeFrom = Vector3.up; float shadeSize = 8f;
        void Shade(ScriptableRenderContext ctx, Camera c)
        {
            if (c != cam) return; const int N = 1536; if (shade == null) { shade = new RenderTexture(N, N, 24, RenderTextureFormat.Shadowmap) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp }; shade.Create(); shadeCb = new CommandBuffer { name = "Movie shadow" }; }
            float e = Mathf.Max(1f, shadeSize), far = 90f; var rot = Quaternion.LookRotation(-shadeFrom, Mathf.Abs(shadeFrom.y) > 0.98f ? Vector3.forward : Vector3.up); var view = Matrix4x4.Scale(new Vector3(1f, 1f, -1f)) * Matrix4x4.TRS(shadeAt + shadeFrom * (far * 0.5f), rot, Vector3.one).inverse; var p = Matrix4x4.Ortho(-e, e, -e, e, 0f, far);
            var flat = GL.GetGPUProjectionMatrix(p, false) * view; var bias = Matrix4x4.identity; bias.m00 = bias.m11 = 0.5f; bias.m03 = bias.m13 = 0.5f; var gl = SystemInfo.graphicsDeviceType == GraphicsDeviceType.OpenGLES3 || SystemInfo.graphicsDeviceType == GraphicsDeviceType.OpenGLCore; if (gl) { bias.m22 = 0.5f; bias.m23 = 0.5f; }
            shadeCb.Clear(); shadeCb.SetGlobalMatrix("_MvShV", GL.GetGPUProjectionMatrix(p, true) * view); shadeCb.SetGlobalMatrix("_MvShS", bias * flat); shadeCb.SetGlobalVector("_MvShI", new Vector4(1f / N, 0f, 0f, 0f)); shadeCb.SetRenderTarget(shade); shadeCb.ClearRenderTarget(true, false, Color.clear); shadeCb.SetGlobalDepthBias(1f, 1.5f); var box = new Bounds(shadeAt, Vector3.one * (e * 3.2f));
            foreach (var r in casters) if (r != null && r.gameObject.activeInHierarchy && r.bounds.Intersects(box)) shadeCb.DrawRenderer(r, r.sharedMaterial, 0, 1); shadeCb.SetGlobalDepthBias(0f, 0f); shadeCb.SetGlobalTexture("_MvShade", shade); shadeCb.SetGlobalFloat("_MvShadow", 1f); ctx.ExecuteCommandBuffer(shadeCb);
        }
    }
}
