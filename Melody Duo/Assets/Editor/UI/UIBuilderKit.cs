using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace MelodyDuo.EditorTools
{
    /// <summary>Small helpers shared by the UI builders. Everything is created in the UI layer.</summary>
    public static class UIBuilderKit
    {
        public const string ArtRoot = "Assets/Art/UI/";
        public const string FontRoot = "Assets/Fonts/Fredoka/";
        public const string BoldFont = FontRoot + "Fredoka-Bold SDF.asset";
        public const string SemiBoldFont = FontRoot + "Fredoka-SemiBold SDF.asset";
        public const string OutlineMaterial = FontRoot + "Fredoka-Bold SDF Outline.mat";

        public static readonly Color DarkText = Hex("#2B1366");
        public static readonly Color OutlineColor = Hex("#3A1680");
        public static readonly Color MissingSprite = new Color(1f, 0f, 1f, 0.35f);

        public static Color Hex(string hex) => ColorUtility.TryParseHtmlString(hex, out var c) ? c : Color.magenta;

        public static GameObject Node(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = LayerMask.NameToLayer("UI");
            if (parent != null) go.transform.SetParent(parent, false);
            return go;
        }

        public static RectTransform Rt(GameObject go) => (RectTransform)go.transform;

        /// <summary>Anchor to a single point (anchor == pivot unless given).</summary>
        public static RectTransform Place(GameObject go, Vector2 anchor, Vector2 pos, Vector2 size, Vector2? pivot = null)
        {
            var rt = Rt(go);
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = pivot ?? anchor;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }

        /// <summary>Stretch inside parent with insets (left, right, top, bottom).</summary>
        public static RectTransform Stretch(GameObject go, float l = 0, float r = 0, float t = 0, float b = 0)
        {
            var rt = Rt(go);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = new Vector2(l, b);
            rt.offsetMax = new Vector2(-r, -t);
            return rt;
        }

        /// <summary>Horizontal stretch band anchored to top (y&lt;0 goes down) or bottom.</summary>
        public static RectTransform Band(GameObject go, bool top, float y, float height, float l = 0, float r = 0)
        {
            var rt = Rt(go);
            float a = top ? 1f : 0f;
            rt.anchorMin = new Vector2(0, a);
            rt.anchorMax = new Vector2(1, a);
            rt.pivot = new Vector2(0.5f, a);
            rt.anchoredPosition = new Vector2((l - r) * 0.5f, y);
            rt.sizeDelta = new Vector2(-(l + r), height);
            return rt;
        }

        public static Sprite LoadSprite(string relative)
        {
            return string.IsNullOrEmpty(relative) ? null : AssetDatabase.LoadAssetAtPath<Sprite>(ArtRoot + relative);
        }

        /// <summary>Adds an Image. Uses Sliced automatically when the sprite has 9-slice borders.</summary>
        public static Image Img(GameObject go, string spriteRelative, Color? tint = null, bool raycast = false, bool preserveAspect = true)
        {
            var img = go.GetComponent<Image>() ?? go.AddComponent<Image>();
            var sprite = LoadSprite(spriteRelative);
            img.raycastTarget = raycast;
            if (sprite == null)
            {
                img.sprite = null;
                img.color = MissingSprite;
                if (!string.IsNullOrEmpty(spriteRelative))
                    Debug.LogWarning($"[UIBuilder] Missing sprite: {ArtRoot}{spriteRelative} (placeholder used)");
                return img;
            }
            img.sprite = sprite;
            img.color = tint ?? Color.white;
            bool sliced = sprite.border != Vector4.zero;
            img.type = sliced ? Image.Type.Sliced : Image.Type.Simple;
            img.preserveAspect = !sliced && preserveAspect;
            return img;
        }

        public static TextMeshProUGUI Text(GameObject go, string text, float size, Color color,
            bool outline = false, bool bold = true, TextAlignmentOptions align = TextAlignmentOptions.Center)
        {
            var tmp = go.GetComponent<TextMeshProUGUI>() ?? go.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = size;
            tmp.color = color;
            tmp.alignment = align;
            tmp.enableWordWrapping = false;
            tmp.overflowMode = TextOverflowModes.Overflow;
            tmp.raycastTarget = false;
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(bold ? BoldFont : SemiBoldFont);
            if (font != null) tmp.font = font;
            if (outline && bold)
            {
                var mat = AssetDatabase.LoadAssetAtPath<Material>(OutlineMaterial);
                if (mat != null) tmp.fontSharedMaterial = mat;
            }
            return tmp;
        }

        public static LayoutElement Fixed(GameObject go, float w, float h)
        {
            var le = go.GetComponent<LayoutElement>() ?? go.AddComponent<LayoutElement>();
            le.minWidth = le.preferredWidth = w;
            le.minHeight = le.preferredHeight = h;
            return le;
        }

        public static GameObject Instance(string prefabPath, Transform parent, string name)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null) throw new System.Exception($"[UIBuilder] Prefab not found: {prefabPath}");
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            go.name = name;
            return go;
        }

        public static void SavePrefab(GameObject root, string path)
        {
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
            PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
        }
    }
}
