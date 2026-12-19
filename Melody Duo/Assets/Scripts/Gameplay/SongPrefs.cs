using System;
using UnityEngine;

namespace Gameplay
{
    /// <summary>The player's favourite songs, best results and the song chosen to play, persisted in PlayerPrefs (keys use SongData.id).</summary>
    public static class SongPrefs
    {
        private const string FavoriteKey = "SongFavorite_";
        private const string SelectedKey = "SelectedSong";
        private const string BestScoreKey = "SongBestScore_";
        private const string BestStarsKey = "SongBestStars_";

        /// <summary>Raised when the selected song changes.</summary>
        public static event Action SelectedChanged;

        /// <summary>Raised after a favourite is added or removed.</summary>
        public static event Action FavoritesChanged;

        public static bool IsFavorite(string songId) => PlayerPrefs.GetInt(FavoriteKey + songId, 0) == 1;

        public static void SetFavorite(string songId, bool favorite)
        {
            if (string.IsNullOrEmpty(songId) || IsFavorite(songId) == favorite) return;
            if (favorite) PlayerPrefs.SetInt(FavoriteKey + songId, 1);
            else PlayerPrefs.DeleteKey(FavoriteKey + songId);
            PlayerPrefs.Save();
            FavoritesChanged?.Invoke();
        }

        /// <summary>Id of the song the player picked last; empty until they pick one.</summary>
        public static string Selected
        {
            get => PlayerPrefs.GetString(SelectedKey, string.Empty);
            set
            {
                if (Selected == (value ?? string.Empty)) return;
                PlayerPrefs.SetString(SelectedKey, value ?? string.Empty);
                PlayerPrefs.Save();
                SelectedChanged?.Invoke();
            }
        }

        /// <summary>Best score on a song; 0 until it has been played.</summary>
        public static int BestScore(string songId) => PlayerPrefs.GetInt(BestScoreKey + songId, 0);

        /// <summary>Best star count on a song (0-3); 0 until it has been played.</summary>
        public static int BestStars(string songId) => PlayerPrefs.GetInt(BestStarsKey + songId, 0);

        /// <summary>Keep a result if it beats the best one. Call from the Result screen.</summary>
        public static void SubmitResult(string songId, int score, int stars)
        {
            if (string.IsNullOrEmpty(songId)) return;
            if (score > BestScore(songId)) PlayerPrefs.SetInt(BestScoreKey + songId, score);
            if (stars > BestStars(songId)) PlayerPrefs.SetInt(BestStarsKey + songId, stars);
            PlayerPrefs.Save();
        }
    }
}
