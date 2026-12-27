using System.Collections;
using System.Globalization;
using Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Widgets
{
    /// <summary>One note skin on the Customize shelf: name, the pair of notes (tap it to preview) and the action button.</summary>
    public sealed class NoteSkinCell : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI nameLabel;
        [Tooltip("Pair on the shelf; Set Native Size keeps every skin aligned (the art has its own padding).")]
        [SerializeField] private Image notes;
        [Tooltip("Glow behind the pair of the skin in use.")]
        [SerializeField] private GameObject focus;

        [Header("Action button")]
        [SerializeField] private Image buttonBackground;
        [SerializeField] private Image buttonIcon;
        [SerializeField] private TextMeshProUGUI buttonLabel;
        [SerializeField] private TileSkinCell.ButtonStyle equippedStyle;
        [SerializeField] private TileSkinCell.ButtonStyle selectStyle;
        [SerializeField] private TileSkinCell.ButtonStyle adStyle;
        [SerializeField] private TileSkinCell.ButtonStyle coinStyle;
        [SerializeField] private TileSkinCell.ButtonStyle levelStyle;
        [Tooltip("Price text when the player is short of coins.")]
        [SerializeField] private Color priceTooHighColor = new Color32(0xD1, 0x1A, 0x2A, 0xFF);

        private Coroutine _shake;

        /// <summary>Skin shown now (cells are reused by the list, so this changes).</summary>
        public string SkinId { get; private set; }

        public void Show(NoteSkinEntry entry, bool equipped)
        {
            if (entry == null) return;
            SkinId = entry.id;
            nameLabel.text = entry.displayName;
            notes.sprite = entry.Shelf(NoteKind.Small);
            notes.enabled = notes.sprite != null;
            if (notes.sprite != null) notes.SetNativeSize();
            if (focus != null) focus.SetActive(equipped);

            if (equipped) SetButton(equippedStyle, "Equipped");
            else if (NoteSkinProgress.IsUnlocked(entry)) SetButton(selectStyle, "Select");
            else if (entry.unlock == TileSkinUnlock.Ad)
                SetButton(adStyle, $"{NoteSkinProgress.AdsWatched(entry)}/{Mathf.Max(1, entry.unlockValue)}");
            else if (entry.unlock == TileSkinUnlock.Coin)
            {
                SetButton(coinStyle, entry.unlockValue.ToString("N0", CultureInfo.InvariantCulture));
                if (PlayerWallet.Coins < entry.unlockValue) buttonLabel.color = priceTooHighColor;
            }
            else if (entry.unlock == TileSkinUnlock.Level) SetButton(levelStyle, "Lv. " + entry.unlockValue);
            else SetButton(selectStyle, "Select");
        }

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

        private void SetButton(TileSkinCell.ButtonStyle style, string text)
        {
            buttonBackground.sprite = style.background;
            buttonIcon.gameObject.SetActive(style.icon != null);
            buttonIcon.sprite = style.icon;
            buttonLabel.text = text;
            buttonLabel.color = style.textColor;
        }
    }
}
