using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Song.Chart
{
    /// <summary>Turns raw MIDI notes + markers into the game's notes: lane, column (3 per lane, 6 in all), hold, star.</summary>
    public static class ChartBuilder
    {
        public const int LeftOuter = 96;
        public const int LeftMiddle = 97;
        public const int LeftInner = 98;
        public const int RightInner = 99;
        public const int RightMiddle = 100;
        public const int RightOuter = 101;
        private const float HoldMinDuration = 0.2f;
        private const float StarTimeTolerance = 0.01f;
        private const string StarPrefix = "STAR ";
        public static SongChart Build(List<NoteData> raw, List<ChartMarker> markers)
        {
            var notes = new List<NoteData>(raw?.Count ?? 0);
            if (raw != null)
            {
                foreach (var note in raw)
                {
                    if (!TryPlace(note.pitch, out note.lane, out note.column))
                    {
                        Debug.LogWarning($"Chart: pitch {note.pitch} at {note.time:0.000}s is not lane, note skipped.");
                        continue;
                    }
                    note.isHold = note.duration > HoldMinDuration;
                    notes.Add(note);
                }
            }

            if (markers != null) foreach (var marker in markers) MarkStar(notes, marker);
            return new SongChart(notes);
        }

        private static bool TryPlace(int pitch, out int lane, out int column)
        {
            switch (pitch)
            {
                case LeftOuter: lane = 0; column = NoteData.Outer; return true;
                case LeftMiddle: lane = 0; column = NoteData.Middle; return true;
                case LeftInner: lane = 0; column = NoteData.Inner; return true;
                case RightInner: lane = 1; column = NoteData.Inner; return true;
                case RightMiddle: lane = 1; column = NoteData.Middle; return true;
                case RightOuter: lane = 1; column = NoteData.Outer; return true;
                default: lane = -1; column = 0; return false;
            }
        }

        private static void MarkStar(List<NoteData> notes, ChartMarker marker)
        {
            if (marker.text == null || !marker.text.StartsWith(StarPrefix, StringComparison.OrdinalIgnoreCase)) return;
            var number = marker.text.Substring(StarPrefix.Length).Trim();
            if (!int.TryParse(number, NumberStyles.Integer, CultureInfo.InvariantCulture, out var pitch))
            {
                Debug.LogWarning($"Chart: marker '{marker.text}' at {marker.time:0.000}s has no pitch.");
                return;
            }

            foreach (var note in notes)
            {
                if (note.pitch == pitch && Mathf.Abs(note.time - marker.time) <= StarTimeTolerance)
                {
                    note.isStar = true;
                    return;
                }
            }
            Debug.LogWarning($"Chart: marker '{marker.text}' at {marker.time:0.000}s matches no note.");
        }
    }
}
