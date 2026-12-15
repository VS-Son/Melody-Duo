using Gameplay;
using TileTrioL3;
using UI.Base;
using UI.Core;
using UI.State;
using UnityEngine;
using UnityEngine.Rendering;

namespace UI.Screen_Root
{
    public class GameplayScreen : UIScreen
    {
        [Tooltip("Placeholder until real gameplay exists: open Result after this many seconds. 0 = off.")]
        [SerializeField] private float autoFinishAfter = 6f;

        [Header("Gameplay tiles (world space, outside the canvas)")]
        [Tooltip("Tile skins; the player's choice is TileSkinSelection.SelectedId.")]
        [SerializeField] private TileSkinConfig skinConfig;
        [Tooltip("Optional skin id per lane (same order as tileAnchors). Empty = player's selected skin.")]
        [SerializeField] private string[] laneSkinOverrides;
        [Tooltip("UI rects marking where each tile sits (left lane, right lane).")]
        [SerializeField] private RectTransform[] tileAnchors;
        [Tooltip("Tile body width relative to its anchor rect width.")]
        [SerializeField] private float tileWidthScale = 1.1f;
        [Tooltip("Sorting order of the tiles; must be above the world background.")]
        [SerializeField] private int tileSortingOrder = 10;
        [Tooltip("Play the built-in demo sequence on the tiles (no input needed).")]
        [SerializeField] private bool previewTiles;

        [Header("World background (behind the tiles; the overlay canvas would hide them)")]
        [SerializeField] private Sprite backgroundSprite;
        [SerializeField] private int backgroundSortingOrder = -100;

        // Tile body width in world units at scale 1 (288 px at 100 PPU).
        private const float TileBodyWidth = 2.88f;

        private TrioTilePlayer[] _tiles;
        private string[] _tileSkinIds;
        private SpriteRenderer _background;
        private float _time;
        private bool _finished;

        /// <summary>Spawned tiles, one per anchor (index 0 = left lane). Gameplay calls Tap / BeginHold / EndHold on them.</summary>
        public TrioTilePlayer[] Tiles => _tiles;

        public override void Open()
        {
            base.Open();
            _time = 0f;
            _finished = false;
            ShowTiles(true);
        }

        public override void Close()
        {
            ShowTiles(false);
            base.Close();
        }

        private void OnDestroy()
        {
            if (_background != null) Destroy(_background.gameObject);
            if (_tiles == null) return;
            foreach (var tile in _tiles)
                if (tile != null) Destroy(tile.gameObject);
        }

        /// <summary>Skin id a lane should use: lane override, else the player's choice, else the config default.</summary>
        private string SkinIdForLane(int lane)
        {
            var id = laneSkinOverrides != null && lane < laneSkinOverrides.Length ? laneSkinOverrides[lane] : null;
            if (string.IsNullOrEmpty(id)) id = TileSkinSelection.SelectedId;
            var entry = skinConfig.Resolve(id);
            return entry != null ? entry.id : null;
        }

        private void ShowTiles(bool visible)
        {
            ShowBackground(visible);
            if (skinConfig == null || tileAnchors == null) return;
            if (visible) SpawnTiles();
            if (_tiles == null) return;
            if (visible) Canvas.ForceUpdateCanvases();
            for (var i = 0; i < _tiles.Length; i++)
            {
                if (_tiles[i] == null) continue;
                if (visible) PlaceTile(_tiles[i].transform, tileAnchors[i]);
                _tiles[i].gameObject.SetActive(visible);
            }
        }

        private void ShowBackground(bool visible)
        {
            if (backgroundSprite == null) return;
            if (visible && _background == null)
            {
                // Scene root, not a child of the canvas.
                _background = new GameObject("GameplayBackground").AddComponent<SpriteRenderer>();
                _background.sprite = backgroundSprite;
                _background.sortingOrder = backgroundSortingOrder;
            }
            if (_background == null) return;
            if (visible) FitToCamera(_background);
            _background.gameObject.SetActive(visible);
        }

        // Envelope fit: cover the whole camera view, centered, keeping the sprite's aspect.
        private static void FitToCamera(SpriteRenderer sr)
        {
            var cam = Camera.main;
            if (cam == null || !cam.orthographic) return;
            var viewH = cam.orthographicSize * 2f;
            var viewW = viewH * cam.aspect;
            var size = sr.sprite.bounds.size;
            var scale = Mathf.Max(viewW / size.x, viewH / size.y);
            var p = cam.transform.position;
            sr.transform.position = new Vector3(p.x, p.y, 1f);
            sr.transform.localScale = new Vector3(scale, scale, 1f);
        }

        // Spawns missing tiles and respawns lanes whose skin changed since the last open.
        private void SpawnTiles()
        {
            if (_tiles == null || _tiles.Length != tileAnchors.Length)
            {
                _tiles = new TrioTilePlayer[tileAnchors.Length];
                _tileSkinIds = new string[tileAnchors.Length];
            }
            var skinChanged = false;
            for (var i = 0; i < tileAnchors.Length; i++)
            {
                if (tileAnchors[i] == null) continue;
                var id = SkinIdForLane(i);
                if (_tiles[i] != null && _tileSkinIds[i] == id) continue;
                if (_tiles[i] != null)
                {
                    Destroy(_tiles[i].gameObject);
                    _tiles[i] = null;
                    skinChanged = true;
                }
                var entry = skinConfig.Find(id);
                var prefab = entry != null ? Resources.Load<TrioTilePlayer>(entry.resourcePath) : null;
                if (prefab == null)
                {
                    Debug.LogError($"Tile skin '{id}' not found in Resources ({entry?.resourcePath}).", this);
                    continue;
                }
                // Scene root, not a child of the canvas.
                var tile = Instantiate(prefab);
                tile.name = $"Tile_{i}_{id}";
                tile.previewSequence = previewTiles;
                var group = tile.GetComponent<SortingGroup>();
                if (group != null) group.sortingOrder = tileSortingOrder;
                _tiles[i] = tile;
                _tileSkinIds[i] = id;
            }
            // Release textures of skins no longer on screen.
            if (skinChanged) Resources.UnloadUnusedAssets();
        }

        private void PlaceTile(Transform tile, RectTransform anchor)
        {
            var cam = Camera.main;
            if (cam == null) return;
            var corners = new Vector3[4];
            anchor.GetWorldCorners(corners);
            var canvas = anchor.GetComponentInParent<Canvas>();
            if (canvas != null && canvas.rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay)
            {
                // Overlay canvas: corners are screen pixels; project them onto the gameplay plane (z = 0).
                var depth = -cam.transform.position.z;
                for (var i = 0; i < corners.Length; i++)
                    corners[i] = cam.ScreenToWorldPoint(new Vector3(corners[i].x, corners[i].y, depth));
            }
            var center = (corners[0] + corners[2]) * 0.5f;
            var width = Vector3.Distance(corners[0], corners[3]);
            var scale = width * tileWidthScale / TileBodyWidth;
            tile.position = center;
            tile.rotation = Quaternion.identity;
            tile.localScale = new Vector3(scale, scale, 1f);
        }

        private void Update()
        {
            if (_finished || autoFinishAfter <= 0f) return;
            _time += Time.deltaTime;
            if (_time >= autoFinishAfter) Finish();
        }

        /// <summary>Call when the song ends.</summary>
        public void Finish()
        {
            if (_finished) return;
            _finished = true;
            UIStateMachine.ChangeState(UIScreenType.ResultScreen);
        }
    }
}
