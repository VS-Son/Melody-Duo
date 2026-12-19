using Gameplay;
using UI.Base;
using UI.Core;
using UI.Popup_Root;
using UI.Widgets;
using UnityEngine;

namespace UI.Screen_Root
{
    public class CustomizeScreen : UIScreen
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
        [SerializeField] private TileSkinCell[] cells;

        private readonly string[] _equipped = new string[2];
        private int _lane;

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

        public void OnClickSkin(int index)
        {
            var entry = skinConfig.Find(cells[index].SkinId);
            if (entry == null || entry.id == _equipped[_lane]) return;
            if (!TileSkinProgress.IsUnlocked(entry))
            {
                switch (entry.unlock)
                {
                    case TileSkinUnlock.Coin:
                        // Buy, then equip right away on the lane being edited.
                        if (!TileSkinProgress.TryBuy(entry))
                        {
                            cells[index].Deny();
                            return;
                        }
                        break;
                    case TileSkinUnlock.Ad:
                        // Placeholder until an ad SDK exists: unlock at once.
                        // TODO: show a rewarded ad and unlock + equip only in its reward callback.
                        TileSkinProgress.Unlock(entry);
                        break;
                    case TileSkinUnlock.Level:
                        // TODO: unlock (TileSkinProgress.Unlock) when the player reaches level entry.unlockValue.
                        cells[index].Deny();
                        return;
                    default:
                        return;
                }
            }
            Equip(_lane, entry.id);
            Refresh();
        }

        /// <summary>Open the upgrade popup of a skin; skins without levels have none.</summary>
        public void OnClickUpgrade(int index)
        {
            var entry = skinConfig.Find(cells[index].SkinId);
            if (entry == null || entry.MaxLevel == 0) return;
            var popup = UIManager.OpenPopup(UIPopupType.TileUpgradePopup) as TileUpgradePopup;
            if (popup != null) popup.Show(entry);
        }

        public void OnTabSelected(int index)
        {
            for (var i = 0; i < pages.Length; i++) pages[i].SetActive(i == index);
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
            foreach (var cell in cells)
            {
                var entry = skinConfig.Find(cell.SkinId);
                cell.Show(entry, cell.SkinId == _equipped[_lane], TileSkinProgress.IsUnlocked(entry));
            }
        }
    }
}
