using System;
using System.Collections;
using Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Widgets
{
    /// <summary>One tile skin on the Customize shelf: name, tile picture, tier chevrons and the action button.</summary>
    public sealed class TileSkinCell : MonoBehaviour
    {
        [Serializable]
        public class ButtonStyle
        {
            public Sprite background;
            [Tooltip("Optional.")]
            public Sprite icon;
            public Color textColor = Color.white;
        }

        [SerializeField] private string skinId;
        [SerializeField] private TextMeshProUGUI nameLabel;
        [SerializeField] private TileIdleView tile;
        [Tooltip("Bottom to top.")]
        [SerializeField] private Image[] chevrons;
        [SerializeField] private Sprite chevronOn;
        [SerializeField] private Sprite chevronOff;

        [Header("Action button")]
        [SerializeField] private Image buttonBackground;
        [SerializeField] private Image buttonIcon;
        [SerializeField] private TextMeshProUGUI buttonLabel;
        [SerializeField] private ButtonStyle equippedStyle;
        [SerializeField] private ButtonStyle selectStyle;
        [SerializeField] private ButtonStyle adStyle;
        [SerializeField] private ButtonStyle coinStyle;
        [SerializeField] private ButtonStyle levelStyle;
        [Tooltip("Price text when the player is short of coins.")]
        [SerializeField] private Color priceTooHighColor = new Color32(0xD1, 0x1A, 0x2A, 0xFF);

        private Coroutine _shake;

        public string SkinId => skinId;

        /// <param name="unlocked">The player owns the skin: the button offers Select instead of its unlock.</param>
        public void Show(TileSkinEntry entry, bool equipped, bool unlocked)
        {
            if (entry == null)
            {
                Debug.LogError($"Tile skin '{skinId}' is not in TileSkinConfig.", this);
                return;
            }
            nameLabel.text = entry.displayName;
            tile.Show(entry);
            var level = entry.MaxLevel > 0 ? TileSkinProgress.Owned(entry) : entry.tier;
            for (var i = 0; i < chevrons.Length; i++)
            {
                chevrons[i].gameObject.SetActive(level > 0);
                chevrons[i].sprite = i < level ? chevronOn : chevronOff;
            }

            if (equipped) SetButton(equippedStyle, "Equipped");
            else if (unlocked) SetButton(selectStyle, "Select");
            else if (entry.unlock == TileSkinUnlock.Ad) SetButton(adStyle, "Watch Ad");
            else if (entry.unlock == TileSkinUnlock.Coin)
            {
                SetButton(coinStyle, entry.unlockValue.ToString("N0", System.Globalization.CultureInfo.InvariantCulture));
                if (PlayerWallet.Coins < entry.unlockValue) buttonLabel.color = priceTooHighColor;
            }
            else if (entry.unlock == TileSkinUnlock.Level) SetButton(levelStyle, "Lv. " + entry.unlockValue);
            else SetButton(selectStyle, "Select");
        }

        public void Release() => tile.Release();

        /// <summary>Shake the button: the action is refused (not enough coins, level too low).</summary>
        public void Deny()
        {
            if (!isActiveAndEnabled) return;
            if (_shake != null) StopCoroutine(_shake);
            _shake = StartCoroutine(Shake(buttonBackground.rectTransform));
        }

        private void OnDisable()
        {
            if (_shake == null) return;
            StopCoroutine(_shake);
            _shake = null;
            buttonBackground.rectTransform.localRotation = Quaternion.identity;
        }

        // Short side-to-side wobble, ~0.3 s.
        private IEnumerator Shake(RectTransform target)
        {
            const float duration = 0.3f, angle = 6f, speed = 50f;
            for (var t = 0f; t < duration; t += Time.unscaledDeltaTime)
            {
                target.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * speed) * angle * (1f - t / duration));
                yield return null;
            }
            target.localRotation = Quaternion.identity;
            _shake = null;
        }

        private void SetButton(ButtonStyle style, string text)
        {
            buttonBackground.sprite = style.background;
            buttonIcon.gameObject.SetActive(style.icon != null);
            buttonIcon.sprite = style.icon;
            buttonLabel.text = text;
            buttonLabel.color = style.textColor;
        }
    }
}
