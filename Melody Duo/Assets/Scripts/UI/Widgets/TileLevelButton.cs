using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Widgets
{
    /// <summary>One "Lv. n" button of the tile upgrade popup: in use, available or locked.</summary>
    public sealed class TileLevelButton : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private Image background;
        [SerializeField] private TextMeshProUGUI label;
        [SerializeField] private GameObject chevrons;
        [SerializeField] private GameObject lockIcon;
        [SerializeField] private GameObject usedBadge;

        [Header("Looks")]
        [SerializeField] private Sprite usedSprite;
        [SerializeField] private Sprite availableSprite;
        [SerializeField] private Sprite lockedSprite;
        [SerializeField] private Color usedColor = Color.white;
        [SerializeField] private Color availableColor = new Color32(0x4B, 0x1C, 0x7E, 0xFF);
        [SerializeField] private Color lockedColor = new Color32(0x7B, 0x6F, 0x93, 0xFF);

        public void Show(bool owned, bool used)
        {
            button.interactable = owned;
            background.sprite = used ? usedSprite : owned ? availableSprite : lockedSprite;
            background.rectTransform.sizeDelta = background.sprite.rect.size; // the used look has an extra outer ring
            label.color = used ? usedColor : owned ? availableColor : lockedColor;
            chevrons.SetActive(owned);
            lockIcon.SetActive(!owned);
            usedBadge.SetActive(used);
        }
    }
}
