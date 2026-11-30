using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace MelodyDuo.EditorTools
{
    /// <summary>
    /// Every PNG under Assets/Art/UI is imported as a single uncompressed-quality UI sprite.
    /// 9-slice borders come from Assets/Art/UI/ui_sprite_borders.json:
    ///   { "items": [ { "path": "Common/btn_pill_yellow.png", "l": 80, "r": 80, "t": 70, "b": 70 } ] }
    /// </summary>
    public sealed class UISpriteImporter : AssetPostprocessor
    {
        public const string Root = "Assets/Art/UI/";
        public const string BordersFile = Root + "ui_sprite_borders.json";

        [Serializable] private class BorderItem { public string path; public int l, r, t, b; }
        [Serializable] private class BorderList { public List<BorderItem> items = new List<BorderItem>(); }

        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(Root, StringComparison.Ordinal)) return;
            if (!assetPath.EndsWith(".png", StringComparison.OrdinalIgnoreCase)) return;

            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.filterMode = FilterMode.Bilinear;
            importer.spritePixelsPerUnit = 100f;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.npotScale = TextureImporterNPOTScale.None;

            // Full-screen backgrounds may be large; everything else stays at source size.
            importer.maxTextureSize = 2048;

            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect; // required for clean 9-slice
            settings.spriteAlignment = (int)SpriteAlignment.Center;
            importer.SetTextureSettings(settings);

            string rel = assetPath.Substring(Root.Length);
            importer.spriteBorder = LookupBorder(rel);
        }

        private static Vector4 LookupBorder(string relativePath)
        {
            if (!File.Exists(BordersFile)) return Vector4.zero;
            var list = JsonUtility.FromJson<BorderList>(File.ReadAllText(BordersFile));
            if (list?.items == null) return Vector4.zero;
            foreach (var item in list.items)
            {
                if (string.Equals(item.path, relativePath, StringComparison.OrdinalIgnoreCase))
                    return new Vector4(item.l, item.b, item.r, item.t); // Unity order: left, bottom, right, top
            }
            return Vector4.zero;
        }

        [MenuItem("Melody Duo/UI/Reimport UI Sprites")]
        private static void ReimportAll()
        {
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { Root.TrimEnd('/') }))
                AssetDatabase.ImportAsset(AssetDatabase.GUIDToAssetPath(guid), ImportAssetOptions.ForceUpdate);
        }
    }
}
