using System.IO;
using System.Reflection;
using MelodyDuo.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace MelodyDuo.EditorTools
{
    /// <summary>
    /// Renders every screen under Canvas/UI Screens (with its UI Common bar) at several phone/tablet resolutions with simulated safe areas,
    /// writing PNGs to Temp/UIPreview/ (project folder). Used to check scaling and notch handling.
    /// </summary>
    public static class UIDevicePreview
    {
        public const string OutDir = "Temp/UIPreview";

        private struct Device
        {
            public string Name; public int W, H; public int SafeTop, SafeBottom;
            public Device(string n, int w, int h, int top, int bottom) { Name = n; W = w; H = h; SafeTop = top; SafeBottom = bottom; }
        }

        // Typical portrait devices (pixel sizes, safe-area insets in pixels).
        private static readonly Device[] Devices =
        {
            new Device("16x9_1080x1920", 1080, 1920, 0, 0),
            new Device("18x9_1080x2160", 1080, 2160, 80, 0),
            new Device("19.5x9_1170x2532", 1170, 2532, 141, 102),
            new Device("20x9_1080x2400", 1080, 2400, 110, 48),
            new Device("4x3_1536x2048", 1536, 2048, 0, 40),
        };

        private static readonly MethodInfo HandleMethod =
            typeof(CanvasScaler).GetMethod("Handle", BindingFlags.Instance | BindingFlags.NonPublic);

        [MenuItem("Melody Duo/UI/Capture Device Previews", priority = 30)]
        public static void CaptureAll()
        {
            var canvas = Object.FindObjectOfType<Canvas>();
            if (canvas == null) { Debug.LogError("[UIPreview] No Canvas in scene."); return; }
            var screens = canvas.transform.Find(UIBuilder.ScreensNode);
            if (screens == null) { Debug.LogError($"[UIPreview] Canvas/{UIBuilder.ScreensNode} not found."); return; }
            var common = canvas.GetComponentInChildren<CommonUI>(true);

            Directory.CreateDirectory(OutDir);
            var oldMode = canvas.renderMode;
            var oldCam = canvas.worldCamera;
            var activeStates = new bool[screens.childCount];
            for (int i = 0; i < screens.childCount; i++) activeStates[i] = screens.GetChild(i).gameObject.activeSelf;

            var camGo = new GameObject("__UIPreviewCamera") { hideFlags = HideFlags.HideAndDontSave };
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            cam.enabled = false;
            camGo.transform.position = new Vector3(0, 0, -100);

            try
            {
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = cam;
                canvas.planeDistance = 50;

                var scaler = canvas.GetComponent<CanvasScaler>();
                var matcher = canvas.GetComponent<CanvasAspectMatcher>();

                for (int s = 0; s < screens.childCount; s++)
                {
                    for (int i = 0; i < screens.childCount; i++) screens.GetChild(i).gameObject.SetActive(i == s);
                    var screen = screens.GetChild(s);
                    if (common != null) common.Apply(screen.GetComponent<ScreenView>());

                    foreach (var d in Devices)
                    {
                        var rt = new RenderTexture(d.W, d.H, 24, RenderTextureFormat.ARGB32);
                        cam.targetTexture = rt;
                        SafeAreaFitter.SimulatedNormalized = new Rect(0, (float)d.SafeBottom / d.H, 1,
                            (float)(d.H - d.SafeTop - d.SafeBottom) / d.H);

                        Canvas.ForceUpdateCanvases();
                        if (matcher != null) matcher.Apply();
                        HandleMethod?.Invoke(scaler, null);
                        foreach (var f in canvas.GetComponentsInChildren<SafeAreaFitter>(true)) f.Refresh();
                        foreach (var f in screen.GetComponentsInChildren<AspectRatioFitter>(true)) f.SendMessage("UpdateRect", SendMessageOptions.DontRequireReceiver);
                        LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)screen);
                        if (common != null) LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)common.transform);
                        Canvas.ForceUpdateCanvases();

                        cam.Render();
                        var prev = RenderTexture.active;
                        RenderTexture.active = rt;
                        var tex = new Texture2D(d.W, d.H, TextureFormat.RGB24, false);
                        tex.ReadPixels(new Rect(0, 0, d.W, d.H), 0, 0);
                        tex.Apply();
                        RenderTexture.active = prev;

                        DrawSafeAreaGuides(tex, d);
                        File.WriteAllBytes($"{OutDir}/{screen.name}__{d.Name}.png", tex.EncodeToPNG());
                        Object.DestroyImmediate(tex);
                        cam.targetTexture = null;
                        rt.Release();
                        Object.DestroyImmediate(rt);
                    }
                }
                Debug.Log($"[UIPreview] Captured {screens.childCount} screens x {Devices.Length} devices to {Path.GetFullPath(OutDir)}");
            }
            finally
            {
                SafeAreaFitter.SimulatedNormalized = null;
                canvas.renderMode = oldMode;
                canvas.worldCamera = oldCam;
                for (int i = 0; i < screens.childCount; i++)
                {
                    screens.GetChild(i).gameObject.SetActive(activeStates[i]);
                    if (activeStates[i] && common != null) common.Apply(screens.GetChild(i).GetComponent<ScreenView>());
                }
                Object.DestroyImmediate(camGo);
                Canvas.ForceUpdateCanvases();
                foreach (var f in Object.FindObjectsOfType<SafeAreaFitter>(true)) f.Refresh();
            }
        }

        /// <summary>Red lines at the simulated notch/home-indicator insets so overlaps are visible.</summary>
        private static void DrawSafeAreaGuides(Texture2D tex, Device d)
        {
            if (d.SafeTop > 0) HLine(tex, d.H - d.SafeTop);
            if (d.SafeBottom > 0) HLine(tex, d.SafeBottom);
            tex.Apply();
        }

        private static void HLine(Texture2D tex, int y)
        {
            for (int t = 0; t < 4; t++)
                for (int x = 0; x < tex.width; x++)
                    if (y + t >= 0 && y + t < tex.height) tex.SetPixel(x, y + t, Color.red);
        }
    }
}
