using TileTrioL3;
using UnityEngine;

namespace Gameplay
{
    /// <summary>
    /// Scene root for gameplay objects drawn outside the overlay canvas (background, lane tiles).
    /// Screens that show it (Action Phase, Gameplay) call Show on Open and Hide on Close.
    /// In Edit mode it builds a temporary, unsaved preview of the tiles so they can be seen in the Scene view.
    /// </summary>
    [ExecuteAlways]
    public class GameplayWorld : MonoBehaviour
    {
        [Tooltip("Full-screen gameplay background, behind the tiles.")]
        public SpriteRenderer background;
        [Tooltip("One tile per lane (index 0 = left). Skins are swapped at runtime from TileSkinConfig.")]
        public TrioTilePlayer[] tiles;
        [Tooltip("Tile scale on every screen that shows the world (Action Phase, Gameplay), so the tiles keep one size.")]
        public float tileScale = 0.35f;
        [Tooltip("Dragged tiles keep this far (world units) from the screen edge and from the centre line.")]
        public float laneMargin = 0.1f;

        // Tile body width in world units at scale 1 (288 px at 100 PPU).
        private const float TileBodyWidth = 2.88f;
        private readonly float[] _grab = new float[2];

        /// <summary>Skin id for a lane: the player's choice, else the tile placed in the scene, else the config default.</summary>
        public string SkinIdForLane(int lane, TileSkinConfig config)
        {
            var id = TileSkinSelection.Get(lane);
            var current = tiles != null && lane < tiles.Length ? tiles[lane] : null;
            if (string.IsNullOrEmpty(id) && current != null && current.data != null) id = current.data.skin;
            var entry = config.Resolve(id);
            return entry != null ? entry.id : null;
        }

        private void Awake()
        {
            // Hidden until a screen shows it.
            if (Application.isPlaying) gameObject.SetActive(false);
        }

        /// <summary>
        /// Show the background and the lane tiles, with the skins the player chose, each tile centred on its anchor at Tile Scale.
        /// keepX: leave each tile where the player dragged it sideways (only its height follows the anchor).
        /// </summary>
        public void Show(TileSkinConfig config, RectTransform[] anchors, bool keepX = false)
        {
            ApplySkins(config);
            gameObject.SetActive(true);
            FitToCamera(background);
            if (anchors == null || tiles == null) return;
            Canvas.ForceUpdateCanvases();
            for (var i = 0; i < tiles.Length && i < anchors.Length; i++)
                if (tiles[i] != null && anchors[i] != null)
                    PlaceTile(tiles[i].transform, anchors[i], tileScale, keepX);
        }

        public void Hide() => gameObject.SetActive(false);

        /// <summary>A finger starts dragging a lane's tile. The tile keeps its offset from the finger instead of jumping under it.</summary>
        public void BeginDrag(int lane, float screenX)
        {
            var tile = Tile(lane);
            if (tile != null) _grab[lane] = tile.position.x - ScreenToWorldX(screenX);
        }

        /// <summary>Move a lane's tile with the finger, inside its half of the screen.</summary>
        public void Drag(int lane, float screenX)
        {
            var tile = Tile(lane);
            if (tile == null || !LaneRange(lane, out var min, out var max)) return;
            var p = tile.position;
            p.x = Mathf.Clamp(ScreenToWorldX(screenX) + _grab[lane], min, max);
            tile.position = p;
        }

        /// <summary>
        /// Where a lane's tile centre can be dragged (world x): its half of the screen, minus the margins.
        /// Notes use it too, so every note column is reachable.
        /// </summary>
        public bool LaneRange(int lane, out float min, out float max)
        {
            min = max = 0f;
            var tile = Tile(lane);
            var cam = Camera.main;
            if (tile == null || cam == null) return false;
            var halfView = cam.orthographicSize * cam.aspect;
            var halfTile = TileBodyWidth * tile.localScale.x * 0.5f;
            var centre = cam.transform.position.x;
            // Lane 0 = left half, lane 1 = right half.
            min = lane == 0 ? centre - halfView + laneMargin + halfTile : centre + laneMargin + halfTile;
            max = lane == 0 ? centre - laneMargin - halfTile : centre + halfView - laneMargin - halfTile;
            return true;
        }

        /// <summary>World x of a lane's tile centre (0 when the lane has no tile).</summary>
        public float TileX(int lane)
        {
            var tile = Tile(lane);
            return tile != null ? tile.position.x : 0f;
        }

        /// <summary>World width of a lane's tile body, without its effects (0 when the lane has no tile).</summary>
        public float TileWidth(int lane)
        {
            var tile = Tile(lane);
            return tile != null ? TileBodyWidth * tile.localScale.x : 0f;
        }

        /// <summary>World y of a lane's tile centre (0 when the lane has no tile).</summary>
        public float TileY(int lane)
        {
            var tile = Tile(lane);
            return tile != null ? tile.position.y : 0f;
        }

        private Transform Tile(int lane) =>
            tiles != null && lane >= 0 && lane < tiles.Length && lane < _grab.Length && tiles[lane] != null ? tiles[lane].transform : null;

        private static float ScreenToWorldX(float screenX)
        {
            var cam = Camera.main;
            return cam != null ? cam.ScreenToWorldPoint(new Vector3(screenX, 0f, -cam.transform.position.z)).x : 0f;
        }

        // Replaces lane tiles whose skin differs from the wanted one.
        private void ApplySkins(TileSkinConfig config)
        {
            if (config == null || tiles == null) return;
            var changed = false;
            for (var i = 0; i < tiles.Length; i++)
            {
                var current = tiles[i];
                var id = SkinIdForLane(i, config);
                if (id == null || (current != null && current.data != null && current.data.skin == id)) continue;
                var entry = config.Find(id);
                // No gameplay tile for this skin yet: keep the current one.
                if (string.IsNullOrEmpty(entry.resourcePath)) continue;
                var prefab = Resources.Load<TrioTilePlayer>(entry.resourcePath);
                if (prefab == null)
                {
                    Debug.LogError($"Tile skin '{id}' not found in Resources ({entry.resourcePath}).", this);
                    continue;
                }
                var tile = Instantiate(prefab, transform);
                if (current != null)
                {
                    tile.name = current.name;
                    tile.transform.SetSiblingIndex(current.transform.GetSiblingIndex());
                    Destroy(current.gameObject);
                }
                else
                {
                    tile.name = "Tile_" + i;
                }
                tiles[i] = tile;
                changed = true;
            }
            // Release textures of skins no longer on screen.
            if (changed) Resources.UnloadUnusedAssets();
        }

        // Envelope fit: cover the whole camera view, centered, keeping the sprite's aspect.
        private static void FitToCamera(SpriteRenderer sr)
        {
            var cam = Camera.main;
            if (sr == null || sr.sprite == null || cam == null || !cam.orthographic) return;
            var viewH = cam.orthographicSize * 2f;
            var viewW = viewH * cam.aspect;
            var size = sr.sprite.bounds.size;
            var scale = Mathf.Max(viewW / size.x, viewH / size.y);
            var p = cam.transform.position;
            sr.transform.position = new Vector3(p.x, p.y, 1f);
            sr.transform.localScale = new Vector3(scale, scale, 1f);
        }

        private static void PlaceTile(Transform tile, RectTransform anchor, float scale, bool keepX)
        {
            var cam = Camera.main;
            if (cam == null) return;
            var corners = new Vector3[4];
            anchor.GetWorldCorners(corners);
            // Canvas_UI is Screen Space - Overlay: corners are screen pixels; project them onto the gameplay plane (z = 0).
            var depth = -cam.transform.position.z;
            for (var i = 0; i < corners.Length; i++)
                corners[i] = cam.ScreenToWorldPoint(new Vector3(corners[i].x, corners[i].y, depth));
            var center = (corners[0] + corners[2]) * 0.5f;
            if (keepX) center.x = tile.position.x;
            tile.position = center;
            tile.rotation = Quaternion.identity;
            tile.localScale = new Vector3(scale, scale, 1f);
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
