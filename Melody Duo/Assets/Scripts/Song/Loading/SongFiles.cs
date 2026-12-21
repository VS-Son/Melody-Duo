using UnityEngine;

namespace Song.Loading
{
    /// <summary>What a song needs to be played: the chart bytes (MIDI) and the music.</summary>
    public sealed class SongFiles
    {
        public byte[] chart;
        public AudioClip audio;
    }
}
