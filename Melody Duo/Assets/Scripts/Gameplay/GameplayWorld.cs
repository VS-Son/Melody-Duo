using TileTrioL3;
using UnityEngine;

namespace Gameplay
{
    /// <summary>
    /// Scene root for gameplay objects drawn outside the overlay canvas (background, lane tiles).
    /// GameplayScreen shows it on Open, hides it on Close, places the tiles and swaps their skins.
    /// In Edit mode it builds a temporary, unsaved preview of the tiles so they can be seen in the Scene view.
    /// </summary>
    [ExecuteAlways]
    public class GameplayWorld : MonoBehaviour
    {
        [Tooltip("Full-screen gameplay background, behind the tiles.")]
        public SpriteRenderer background;
        [Tooltip("One tile per lane (index 0 = left). Skins are swapped at runtime from TileSkinConfig.")]
        public TrioTilePlayer[] tiles;

        private void Awake()
        {
            // Hidden until the Gameplay screen opens it.
            if (Application.isPlaying) gameObject.SetActive(false);
        }

#if UNITY_EDITOR
        private const string VisualName = "Visual";
        private static readonly System.Reflection.BindingFlags Private =
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;

        private void OnEnable()
        {
            if (!Application.isPlaying) BuildPreview();
        }

        private void OnDisable()
        {
            if (!Application.isPlaying) ClearPreview();
        }

        [ContextMenu("Rebuild Tile Preview")]
        private void BuildPreview()
        {
            ClearPreview();
            if (tiles == null) return;
            foreach (var tile in tiles)
            {
                if (tile == null || tile.data == null) continue;
                // TrioTilePlayer builds its renderers in Awake, which does not run in Edit mode.
                typeof(TrioTilePlayer).GetMethod("Awake", Private)?.Invoke(tile, null);
                var visual = tile.transform.Find(VisualName);
                if (visual == null) continue;
                foreach (var t in visual.GetComponentsInChildren<Transform>(true))
                    t.gameObject.hideFlags = HideFlags.DontSave | HideFlags.NotEditable;
            }
        }

        private void ClearPreview()
        {
            if (tiles == null) return;
            foreach (var tile in tiles)
            {
                if (tile == null) continue;
                Transform visual;
                while ((visual = tile.transform.Find(VisualName)) != null)
                    DestroyImmediate(visual.gameObject);
                typeof(TrioTilePlayer).GetField("ready", Private)?.SetValue(tile, false);
            }
        }
#endif
    }
}
