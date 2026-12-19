using Gameplay;
using TMPro;
using UI.Base;
using UI.Core;
using UI.Widgets;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Popup_Root
{
    /// <summary>Preview a tile skin, choose which owned level to show and buy the next one.</summary>
    public class TileUpgradePopup : UIPopup
    {
        [SerializeField] private TextMeshProUGUI titleLabel;
        [SerializeField] private TileIdleView preview;
        [Tooltip("Lv. 1 first.")]
        [SerializeField] private TileLevelButton[] levelButtons;

        [Header("Upgrade button")]
        [SerializeField] private Button upgradeButton;
        [SerializeField] private Image upgradeBackground;
        [SerializeField] private Sprite upgradeOnSprite;
        [SerializeField] private Sprite upgradeOffSprite;
        [SerializeField] private TextMeshProUGUI upgradeLabel;
        [SerializeField] private GameObject priceGroup;
        [SerializeField] private TextMeshProUGUI priceLabel;
        [SerializeField] private Color priceColor = new Color32(0x6B, 0x35, 0x06, 0xFF);
        [SerializeField] private Color priceTooHighColor = new Color32(0xD1, 0x1A, 0x2A, 0xFF);

        private TileSkinEntry _skin;

        public void Show(TileSkinEntry skin)
        {
            _skin = skin;
            Refresh();
        }

        public override void Close()
        {
            preview.Release();
            base.Close();
            Resources.UnloadUnusedAssets();
        }

        public void OnClickClose() => UIManager.ClosePopup(this);

        public void OnClickReplay() => preview.Restart();

        public void OnClickLevel(int level)
        {
            TileSkinProgress.Use(_skin, level);
            Refresh();
        }

        public void OnClickUpgrade()
        {
            if (TileSkinProgress.TryUpgrade(_skin)) Refresh();
        }

        private void Refresh()
        {
            var owned = TileSkinProgress.Owned(_skin);
            var used = TileSkinProgress.Used(_skin);
            var next = _skin.Level(owned + 1);
            // Locked skins can only be previewed until they are bought or unlocked on the Customize shelf.
            var unlocked = TileSkinProgress.IsUnlocked(_skin);

            titleLabel.text = next == null ? _skin.displayName + " \u00B7 MAX" : "Upgrade " + _skin.displayName;
            for (var i = 0; i < levelButtons.Length; i++)
            {
                levelButtons[i].gameObject.SetActive(i < _skin.MaxLevel);
                levelButtons[i].Show(i < owned, i + 1 == used);
            }
            var level = _skin.Level(used);
            if (level != null) preview.Show(level.icon, level.previewPath);

            var canUpgrade = next != null && unlocked;
            var affordable = canUpgrade && PlayerWallet.Coins >= next.upgradeCost;
            upgradeButton.interactable = affordable;
            upgradeBackground.sprite = canUpgrade ? upgradeOnSprite : upgradeOffSprite;
            upgradeLabel.text = next == null ? "Max Level" : unlocked ? "Upgrade to Lv. " + (owned + 1) : "Unlock this tile first";
            priceGroup.SetActive(canUpgrade);
            if (!canUpgrade) return;
            priceLabel.text = next.upgradeCost.ToString("N0", System.Globalization.CultureInfo.InvariantCulture);
            priceLabel.color = affordable ? priceColor : priceTooHighColor;
        }
    }
}
