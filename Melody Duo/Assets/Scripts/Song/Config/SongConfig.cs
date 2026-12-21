using System;
using System.Collections.Generic;
using Tools.Config;
using UnityEngine;

namespace Song.Config
{
    // Names must match the sheet values (case is ignored). Append new values at the end.
    public enum SongUnlockType { Free, Ads, Currency }

    /// <summary>One song: one row of the songs sheet. Field names = sheet column names.</summary>
    [Serializable]
    public class SongData
    {
        [Tooltip("Group: tutorialSongs, softLaunchSongs, onlineSongs.")]
        public string collection;
        public string category;
        public int order;
        public bool disable;
        public bool enable;
        [Tooltip("Badge: new, hot, superHot or empty.")]
        public string label;
        public int index;
        [Tooltip("Unique key.")]
        public string id;
        public string name;
        [Tooltip("File name, or a full URL to download.")]
        public string fileAudio;
        public string filePreview;
        [Tooltip("MIDI / note data.")]
        public string fileData;
        public SongUnlockType unlockType;
        public bool offlineAudio;
        public bool offlineData;
        public bool offlinePreviewAudio;
        public string loadType;
        public bool tutorial;
        public bool hasShortVersion;
        public string shortAudio;
        public string shortData;
        public bool shortModeOnly;
        public string artistName;
        public string imagePreview;
        public int difficulty;
        public int priority;
        public string genre;
        public bool isFullTutorialSong;
        [Tooltip("Ads: number of ads. Currency: coin price.")]
        public int price;
        public int revision;
    }

    /// <summary>Song list, synced from the songs Google Sheet (Tools > Config > Update).</summary>
    [CreateAssetMenu(fileName = "SongConfig", menuName = "ScriptableObjects/SongConfig")]
    public class SongConfig : SheetTable<SongData>
    {
        // Not from the sheet: kept when the rows are updated.
        [Header("Game side (not from the sheet)")]
        [Tooltip("Shown until the songs have their own cover art (SongData.imagePreview); picked per song id so a song always gets the same one on every screen.")]
        public Sprite[] placeholderCovers;
        [Tooltip("Name of each difficulty value (index = SongData.difficulty).")]
        public string[] difficultyNames = { "Easy", "Normal", "Hard", "Expert", "Master" };

        /// <summary>Songs the player can pick: not the tutorial, not disabled. Sheet order.</summary>
        public static bool IsListed(SongData song) => song != null && !song.disable && !song.tutorial;

        /// <summary>The song for an id, or the first listed song when the id is empty or not listed.</summary>
        public SongData Resolve(string id)
        {
            var song = Find(id);
            if (IsListed(song)) return song;
            foreach (var s in rows)
                if (IsListed(s)) return s;
            return null;
        }

        /// <summary>The listed song before (step -1) or after (step +1) a song, wrapping around.</summary>
        public SongData Neighbour(SongData song, int step)
        {
            var listed = rows.FindAll(IsListed);
            if (listed.Count == 0) return null;
            var i = Mathf.Max(0, listed.IndexOf(song));
            return listed[((i + step) % listed.Count + listed.Count) % listed.Count];
        }

        public Sprite CoverFor(SongData song)
        {
            if (song == null || placeholderCovers == null || placeholderCovers.Length == 0) return null;
            // Stable across runs (string.GetHashCode is not guaranteed to be).
            var hash = 0;
            foreach (var c in song.id) hash = hash * 31 + c;
            return placeholderCovers[(hash & int.MaxValue) % placeholderCovers.Length];
        }

        public string DifficultyName(SongData song) =>
            song != null && difficultyNames != null && difficultyNames.Length > 0
                ? difficultyNames[Mathf.Clamp(song.difficulty, 0, difficultyNames.Length - 1)]
                : string.Empty;

        public SongData Find(string id)
        {
            foreach (var song in rows)
                if (song.id == id) return song;
            return null;
        }

        protected override void Validate(List<SongData> list, List<string> errors)
        {
            var seen = new Dictionary<string, int>();
            for (var i = 0; i < list.Count; i++)
            {
                var song = list[i];
                var line = i + 2;
                if (string.IsNullOrWhiteSpace(song.id)) { errors.Add($"line {line}: id is empty"); continue; }
                if (seen.TryGetValue(song.id, out var first)) errors.Add($"line {line}: id '{song.id}' already used on line {first}");
                else seen[song.id] = line;
                if (string.IsNullOrWhiteSpace(song.name)) errors.Add($"line {line} ({song.id}): name is empty");
                if (string.IsNullOrWhiteSpace(song.fileAudio)) errors.Add($"line {line} ({song.id}): fileAudio is empty");
                if (string.IsNullOrWhiteSpace(song.fileData)) errors.Add($"line {line} ({song.id}): fileData is empty");
                if (song.difficulty < 0) errors.Add($"line {line} ({song.id}): difficulty {song.difficulty} < 0");
                if (song.unlockType == SongUnlockType.Currency && song.price <= 0)
                    errors.Add($"line {line} ({song.id}): Currency song needs a price");
            }
        }
    }
}
