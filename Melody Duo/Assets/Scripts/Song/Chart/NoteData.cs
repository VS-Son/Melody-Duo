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

        public int lane;
        public bool outer;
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
            "{0:0.000}s  {1} {2,-5}  {3}{4}",
            time, lane == 0 ? "L" : "R", outer ? "outer" : "inner",
            isHold ? string.Format(CultureInfo.InvariantCulture, "hold {0:0.00}s", duration) : "tap",
            isStar ? "  STAR" : "");    }
}
