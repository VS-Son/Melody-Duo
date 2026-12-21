using System;

namespace Song.Chart
{
    /// <summary>A text marker in the MIDI file (e.g. "STAR 101"), in song seconds.</summary>
    [Serializable]
    public struct ChartMarker
    {
        public float time;
        public string text;

        public ChartMarker(float time, string text)
        {
            this.time = time;
            this.text = text;
        }
    }
}
