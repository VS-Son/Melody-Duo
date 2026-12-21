using System;
using System.Collections.Generic;
using MidiPlayerTK;
using UnityEngine;

namespace Song.Chart
{
    public static class MidiChartReader
    {
        public static List<NoteData> Read(byte[] bytes, List<ChartMarker> markers = null)
        {
            var notes = new List<NoteData>();
            if (bytes == null  || bytes.Length == 0)
            {
                return notes;
            }

            var midi = new MidiLoad()
            {
                MPTK_KeepNoteOff = false, MPTK_EnableChangeTempo = true,
            };
            try
            {
                if (!midi.MPTK_Load(bytes) || midi.MPTK_MidiEvents == null) return notes;
            }
            catch (Exception ex)
            {
                Debug.LogWarning("MIDI could not be read: " + ex.Message);
                return notes;
            }

            foreach (var e in midi.MPTK_MidiEvents)
            {
                if (e.Command == MPTKCommand.NoteOn && e.Velocity>0 )
                    notes.Add(new NoteData(e.RealTime/1000f, e.Duration/1000f, e.Value,e.Velocity));
                else if (markers != null && e.Command == MPTKCommand.MetaEvent && e.Meta == MPTKMeta.Marker)
                    markers.Add(new ChartMarker(e.RealTime/1000f, e.Info));
            }
            notes.Sort((a, b) => a.time != b.time?a.time.CompareTo(b.time) : a.pitch.CompareTo(b.pitch));
            return notes;
        }
    }
}
