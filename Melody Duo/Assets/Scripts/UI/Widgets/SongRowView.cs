using System;
using EnhancedUI.EnhancedScroller;
using Gameplay;
using MelodyDuo.Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Widgets
{
    /// <summary>
    /// One song in the Songs list, a recycled EnhancedScroller cell (it shows different songs as the list scrolls).
    /// The row's buttons call OnClickPlay / OnClickFavorite (persistent listeners in SongRow.prefab);
    /// the screen that owns the row handles them through PlayClicked / FavoriteClicked.
    /// </summary>
    public sealed class SongRowView : EnhancedScrollerCellView
    {
        [SerializeField] private Image cover;
        [SerializeField] private TextMeshProUGUI title;

        [Header("Difficulty stars (SongData.difficulty 0-4: one star more than the value, at most the number of stars)")]
        [SerializeField] private Image[] stars;
        [SerializeField] private Sprite starOn;
        [SerializeField] private Sprite starOff;

        [Header("Favourite")]
        [SerializeField] private Image favoriteIcon;
        [SerializeField] private Sprite favoriteOn;
        [SerializeField] private Sprite favoriteOff;

        [Header("Unlock badge on the cover (hidden for free songs)")]
        [SerializeField] private Image badge;
        [SerializeField] private Sprite adsBadge;
        [SerializeField] private Sprite currencyBadge;

        public event Action<SongRowView> PlayClicked;
        public event Action<SongRowView> FavoriteClicked;

        public SongData Song { get; private set; }

        public void Show(SongData song, Sprite coverSprite, bool favorite)
        {
            Song = song;
            title.text = song.name;
            if (coverSprite != null) cover.sprite = coverSprite;

            var filled = Mathf.Clamp(song.difficulty + 1, 1, stars.Length);
            for (var i = 0; i < stars.Length; i++) stars[i].sprite = i < filled ? starOn : starOff;

            SetFavorite(favorite);

            var badgeSprite = song.unlockType switch
            {
                SongUnlockType.Ads => adsBadge,
                SongUnlockType.Currency => currencyBadge,
                _ => null
            };
            badge.gameObject.SetActive(badgeSprite != null);
            badge.sprite = badgeSprite;
        }

        public void SetFavorite(bool favorite) => favoriteIcon.sprite = favorite ? favoriteOn : favoriteOff;

        /// <summary>Called by EnhancedScroller.RefreshActiveCellViews: update what can change without reloading the list.</summary>
        public override void RefreshCellView()
        {
            if (Song != null) SetFavorite(SongPrefs.IsFavorite(Song.id));
        }

        public void OnClickPlay() => PlayClicked?.Invoke(this);

        public void OnClickFavorite() => FavoriteClicked?.Invoke(this);
    }
}
