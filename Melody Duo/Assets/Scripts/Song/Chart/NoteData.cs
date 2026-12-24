using System;
using System.Globalization;

namespace Song.Chart
{
    [Serializable]
    public class NoteData
    {
        public float time;
        public float duration;
        public int pitch;
        public int velocity;

        public const int Inner = 0, Middle = 1, Outer = 2;
        private static readonly string[] ColumnNames = { "inner", "middle", "outer" };

        /// <summary>0 = left tile, 1 = right tile.</summary>
        public int lane = -1;
        /// <summary>Column inside the lane: Inner (next to the centre line), Middle, Outer (next to the screen edge).</summary>
        public int column;
        public bool isHold;
        public bool isStar;

        public float EndTime =>  time + duration;

        public NoteData(float time, float duration, int pitch, int velocity)
        {
            this.time = time;
            this.duration = duration;
            this.pitch = pitch;
            this.velocity = velocity;
        }
        public override string ToString() => string.Format(CultureInfo.InvariantCulture,
            "{0:0.000}s  {1} {2,-6}  {3}{4}",
            time, lane == 0 ? "L" : "R", column >= 0 && column < ColumnNames.Length ? ColumnNames[column] : "?",
            isHold ? string.Format(CultureInfo.InvariantCulture, "hold {0:0.00}s", duration) : "tap",
            isStar ? "  STAR" : "");    }
}
