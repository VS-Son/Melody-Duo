using System;
using System.Collections.Generic;
using UnityEngine;

namespace MelodyDuo.Config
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
