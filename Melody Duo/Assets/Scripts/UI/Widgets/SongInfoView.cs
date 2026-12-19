using Gameplay;
using MelodyDuo.Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Widgets
{
    /// <summary>
    /// Title, artist, cover, difficulty and best result of the selected song (SongPrefs.Selected, else the first listed song).
    /// Shared by Home and Action Phase so both show the same song. Every field is optional.
    /// </summary>
    public sealed class SongInfoView : MonoBehaviour
    {
        [SerializeField] private SongConfig songConfig;
        [SerializeField] private TextMeshProUGUI title;
        [SerializeField] private TextMeshProUGUI artist;
        [SerializeField] private Image cover;
        [SerializeField] private TextMeshProUGUI difficulty;
        [SerializeField] private TextMeshProUGUI bestScore;

        [Header("Best stars")]
        [SerializeField] private Image[] stars;
        [SerializeField] private Sprite starOn;
        [SerializeField] private Sprite starOff;

        public SongConfig Config => songConfig;

        /// <summary>The song shown now.</summary>
        public SongData Song { get; private set; }

        private void OnEnable()
        {
            SongPrefs.SelectedChanged += Refresh;
            Refresh();
        }

        private void OnDisable() => SongPrefs.SelectedChanged -= Refresh;

        public void Refresh()
        {
            if (songConfig == null) return;
            Song = songConfig.Resolve(SongPrefs.Selected);
            if (Song == null) return;

            if (title != null) title.text = Song.name;
            if (artist != null) artist.text = Song.artistName;
            if (cover != null)
            {
                var sprite = songConfig.CoverFor(Song);
                if (sprite != null) cover.sprite = sprite;
            }
            if (difficulty != null) difficulty.text = songConfig.DifficultyName(Song);
            if (bestScore != null)
                bestScore.text = SongPrefs.BestScore(Song.id).ToString("N0", System.Globalization.CultureInfo.InvariantCulture);
            if (stars != null)
            {
                var earned = SongPrefs.BestStars(Song.id);
                for (var i = 0; i < stars.Length; i++) stars[i].sprite = i < earned ? starOn : starOff;
            }
        }
    }
}
