using System.Collections.Generic;

namespace Song.Chart
{
    /// <summary>
    /// The playable notes of one song, sorted by time. Built once by ChartBuilder, then only read
    /// (spawner, judge, rewind). Named SongChart, not Chart, so it never clashes with the Song.Chart namespace.
    /// </summary>
    public sealed class SongChart
    {
        public readonly List<NoteData> notes;

        public SongChart(List<NoteData> notes)
        {
            this.notes = notes ?? new List<NoteData>();
        }

        public int Count => notes.Count;

        /// <summary>When the last note ends (hold included): the song can finish after this.</summary>
        public float EndTime
        {
            get
            {
                var end = 0f;
                foreach (var note in notes)
                    if (note.EndTime > end) end = note.EndTime;
                return end;
            }
        }

        public int CountWhere(System.Predicate<NoteData> match) => notes.FindAll(match).Count;
    }
}
