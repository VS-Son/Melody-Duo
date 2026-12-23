using UnityEngine;

namespace Song.Loading
{
    /// <summary>What a song needs to be played: the chart bytes (MIDI) and the music.</summary>
     public enum SongSource { Embedded, Cache, Download }
    public sealed class SongFiles
    {
        public byte[] chart;
        public AudioClip audio;
        public SongSource source;
    }
}
