using Gameplay;
using TileTrioL3;
using UI.Base;
using UI.Core;
using UI.State;
using UnityEngine;

namespace UI.Screen_Root
{
    public class GameplayScreen : UIScreen
    {
        [Tooltip("Placeholder until real gameplay exists: open Result after this many seconds. 0 = off.")]
        [SerializeField] private float autoFinishAfter = 6f;

        [Header("Gameplay world (scene object GameplayWorld: background + lane tiles)")]
        [Tooltip("Tile skins. Each lane keeps the skin of the tile placed in the scene unless the player chose one (TileSkinSelection).")]
        [SerializeField] private TileSkinConfig skinConfig;
        [Tooltip("UI rects marking where each tile sits (left lane, right lane).")]
        [SerializeField] private RectTransform[] tileAnchors;
        [Tooltip("Tile body width relative to its anchor rect width.")]
        [SerializeField] private float tileWidthScale = 1.1f;

        // Tile body width in world units at scale 1 (288 px at 100 PPU).
        private const float TileBodyWidth = 2.88f;

        private GameplayWorld _world;
        private float _time;
        private bool _finished;

        /// <summary>Lane tiles (index 0 = left lane). Gameplay calls Tap / BeginHold / EndHold on them.</summary>
        public TrioTilePlayer[] Tiles => World != null ? World.tiles : null;

        private GameplayWorld World
        {
            get
            {
                if (_world == null) _world = FindObjectOfType<GameplayWorld>(true);
                return _world;
            }
        }

        public override void Open()
        {
            base.Open();
            _time = 0f;
            _finished = false;
            ShowWorld(true);
        }

        public override void Close()
        {
            ShowWorld(false);
            base.Close();
        }

        private void ShowWorld(bool visible)
        {
            var world = World;
            if (world == null)
            {
                if (visible) Debug.LogError("GameplayWorld not found in the scene.", this);
                return;
            }
            if (visible)
            {
                ApplySkins(world);
                world.gameObject.SetActive(true);
                FitToCamera(world.background);
                PlaceTiles(world);
            }
            else
            {
                world.gameObject.SetActive(false);
            }
        }

        // Skin id for a lane: the player's choice, else the tile placed in the scene, else the config default.
        private string SkinIdForLane(int lane, TrioTilePlayer current)
        {
            var id = TileSkinSelection.Get(lane);
            if (string.IsNullOrEmpty(id) && current != null && current.data != null) id = current.data.skin;
            var entry = skinConfig.Resolve(id);
            return entry != null ? entry.id : null;
        }

        // Replaces lane tiles whose skin differs from the wanted one.
        private void ApplySkins(GameplayWorld world)
        {
            if (skinConfig == null || world.tiles == null) return;
            var changed = false;
            for (var i = 0; i < world.tiles.Length; i++)
            {
                var current = world.tiles[i];
                var id = SkinIdForLane(i, current);
                if (id == null || (current != null && current.data != null && current.data.skin == id)) continue;
                var entry = skinConfig.Find(id);
                var prefab = Resources.Load<TrioTilePlayer>(entry.resourcePath);
                if (prefab == null)
                {
                    Debug.LogError($"Tile skin '{id}' not found in Resources ({entry.resourcePath}).", this);
                    continue;
                }
                var tile = Instantiate(prefab, world.transform);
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
                world.tiles[i] = tile;
                changed = true;
            }
            // Release textures of skins no longer on screen.
            if (changed) Resources.UnloadUnusedAssets();
        }

        private void PlaceTiles(GameplayWorld world)
        {
            if (tileAnchors == null || world.tiles == null) return;
            Canvas.ForceUpdateCanvases();
            for (var i = 0; i < world.tiles.Length && i < tileAnchors.Length; i++)
                if (world.tiles[i] != null && tileAnchors[i] != null)
                    PlaceTile(world.tiles[i].transform, tileAnchors[i]);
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

        private void PlaceTile(Transform tile, RectTransform anchor)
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
