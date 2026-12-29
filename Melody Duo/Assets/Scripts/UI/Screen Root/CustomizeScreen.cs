using EnhancedUI.EnhancedScroller;
using Gameplay;
using UI.Base;
using UI.Core;
using UI.Popup_Root;
using UI.Widgets;
using UnityEngine;

namespace UI.Screen_Root
{
    /// <summary>
    /// Tile skins: lane preview on top, and on the Tile page one shelf per row of skins from TileSkinConfig.
    /// The shelf list is an EnhancedScroller: only the rows on screen exist, so adding skins to the config needs no prefab change.
    /// </summary>
    public class CustomizeScreen : UIScreen, IEnhancedScrollerDelegate
    {
        [SerializeField] private TileSkinConfig skinConfig;

        [Header("Lane preview (index 0 = left lane)")]
        [SerializeField] private TileIdleView[] laneTiles;
        [Tooltip("Glow and sparkles shown on the lane being edited.")]
        [SerializeField] private GameObject[] laneMarks;
        [SerializeField] private Color idleLaneColor = new Color(0.62f, 0.55f, 0.72f, 0.9f);
        [SerializeField] private float idleLaneScale = 0.9f;

        [Header("Pages (Tile, Note, Theme)")]
        [SerializeField] private GameObject[] pages;
        [Tooltip("Hidden on the Note page, which shows its own stage there (NoteSkinPage).")]
        [SerializeField] private GameObject lanePreview;

        [Header("Tile page list")]
        [SerializeField] private EnhancedScroller scroller;
        [SerializeField] private TileSkinRowView rowPrefab;
        [Tooltip("Row height without the spacing (EnhancedScroller.spacing adds it).")]
        [SerializeField] private float rowHeight = 322f;

        private readonly string[] _equipped = new string[2];
        private int _lane;
        private bool _listLoaded;

        private void Awake()
        {
            scroller.cellViewInstantiated += OnRowCreated;
        }

        private void OnEnable()
        {
            TileSkinProgress.Changed += Refresh;
            PlayerWallet.Changed += Refresh;
        }

        private void OnDisable()
        {
            TileSkinProgress.Changed -= Refresh;
            PlayerWallet.Changed -= Refresh;
        }

        public override void Open()
        {
            base.Open();
            var world = FindObjectOfType<GameplayWorld>(true);
            for (var i = 0; i < _equipped.Length; i++)
                _equipped[i] = world != null ? world.SkinIdForLane(i, skinConfig) : skinConfig.Resolve(TileSkinSelection.Get(i))?.id;
            // A skin already on a lane (the starting tiles) counts as owned, so it does not lock again after it is swapped out.
            foreach (var id in _equipped) TileSkinProgress.Unlock(skinConfig.Find(id));
            Refresh();
            LoadList();
        }

        // Close keeps the Idle frames: coming back from another menu screen continues the loops without reloading.
        // They are freed before gameplay by TileIdleView.ReleaseHidden (Action Phase / Gameplay Open).

        /// <summary>Choose the lane the skin buttons apply to.</summary>
        public void OnClickLane(int lane)
        {
            _lane = lane;
            Refresh();
        }

        /// <summary>Swap the skins of the two lanes.</summary>
        public void OnClickSwap()
        {
            var left = _equipped[0];
            Equip(0, _equipped[1]);
            Equip(1, left);
            Refresh();
        }

        private void OnClickSkin(TileSkinCell cell)
        {
            var entry = skinConfig.Find(cell.SkinId);
            if (entry == null || entry.id == _equipped[_lane]) return;
            if (!TileSkinProgress.IsUnlocked(entry))
            {
                switch (entry.unlock)
                {
                    case TileSkinUnlock.Coin:
                        // Ask, buy, then equip right away on the lane being edited.
                        var lane = _lane;
                        CoinPurchase.Ask(entry.displayName, entry.unlockValue, () =>
                        {
                            if (!TileSkinProgress.TryBuy(entry)) return;
                            Equip(lane, entry.id);
                            Refresh();
                        });
                        return;
                    case TileSkinUnlock.Ad:
                        // Placeholder until an ad SDK exists: unlock at once.
                        // TODO: show a rewarded ad and unlock + equip only in its reward callback.
                        TileSkinProgress.Unlock(entry);
                        break;
                    case TileSkinUnlock.Level:
                        // TODO: unlock (TileSkinProgress.Unlock) when the player reaches level entry.unlockValue.
                        cell.Deny();
                        return;
                    default:
                        return;
                }
            }
            Equip(_lane, entry.id);
            Refresh();
        }

        /// <summary>Open the upgrade popup of a skin; skins without levels have none.</summary>
        private void OnClickUpgrade(TileSkinCell cell)
        {
            var entry = skinConfig.Find(cell.SkinId);
            if (entry == null || entry.MaxLevel == 0) return;
            var popup = UIManager.OpenPopup(UIPopupType.TileUpgradePopup) as TileUpgradePopup;
            if (popup != null) popup.Show(entry);
        }

        public void OnTabSelected(int index)
        {
            // Lane preview off first: the Note page turns its stage on when it is enabled.
            if (lanePreview != null) lanePreview.SetActive(index != 1);
            for (var i = 0; i < pages.Length; i++) pages[i].SetActive(i == index);
            LoadList();
        }

        // IEnhancedScrollerDelegate

        public int GetNumberOfCells(EnhancedScroller s) =>
            (skinConfig.skins.Count + rowPrefab.CellCount - 1) / rowPrefab.CellCount;

        public float GetCellViewSize(EnhancedScroller s, int dataIndex) => rowHeight;

        public EnhancedScrollerCellView GetCellView(EnhancedScroller s, int dataIndex, int cellIndex)
        {
            var row = (TileSkinRowView)s.GetCellView(rowPrefab);
            row.Show(dataIndex, dataIndex == GetNumberOfCells(s) - 1);
            return row;
        }

        private void OnRowCreated(EnhancedScroller s, EnhancedScrollerCellView view)
        {
            var row = (TileSkinRowView)view;
            row.Binder = BindRow;
            row.SkinClicked += OnClickSkin;
            row.UpgradeClicked += OnClickUpgrade;
        }

        private void BindRow(TileSkinRowView row, int rowIndex)
        {
            for (var slot = 0; slot < row.CellCount; slot++)
            {
                var cell = row.Cell(slot);
                var i = rowIndex * row.CellCount + slot;
                var entry = i < skinConfig.skins.Count ? skinConfig.skins[i] : null;
                cell.gameObject.SetActive(entry != null);
                if (entry != null) cell.Show(entry, entry.id == _equipped[_lane], TileSkinProgress.IsUnlocked(entry));
            }
        }

        // Builds the rows the first time the Tile page is on screen (the scroller sets itself up in Awake).
        private void LoadList()
        {
            if (_listLoaded || !scroller.gameObject.activeInHierarchy) return;
            scroller.Delegate = this;
            scroller.ReloadData();
            _listLoaded = true;
        }

        private void Equip(int lane, string id)
        {
            _equipped[lane] = id;
            TileSkinSelection.Set(lane, id);
        }

        private void Refresh()
        {
            for (var i = 0; i < laneTiles.Length; i++)
            {
                var active = i == _lane;
                laneTiles[i].Show(skinConfig.Find(_equipped[i]));
                laneTiles[i].Image.color = active ? Color.white : idleLaneColor;
                laneTiles[i].transform.localScale = Vector3.one * (active ? 1f : idleLaneScale);
                laneMarks[i].SetActive(active);
            }
            if (_listLoaded) scroller.RefreshActiveCellViews();
        }
    }
}
