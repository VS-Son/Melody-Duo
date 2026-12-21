using System.Collections.Generic;
using System.Text;
using Song.Chart;
using UnityEditor;
using UnityEngine;
using System.IO;
using Song.Config;

namespace MelodyDuo.EditorTools.Chart
{
    public static class MidiChartReaderTest
    {
        private const string TestFile = "Assets/MidiPlayer/Resources/MidiDB/All Night Long.bytes";
        [MenuItem("Tools/Chart/Read Test MIDI")]
        private static void ReadTestMidi()
        {
            if (!File.Exists(TestFile))
            {
                Debug.LogError("Test MIDI not found: " + TestFile);
                return;
            }

            var notes = MidiChartReader.Read(File.ReadAllBytes(TestFile));
            if (notes.Count == 0)
            {
                Debug.LogWarning("No notes read from " + TestFile);
                return;
            }

            var log = new StringBuilder();
            log.AppendLine($"{notes.Count} notes, first {notes[0].time:0.000}s, last {notes[notes.Count - 1].time:0.000}s");
            for (var i = 0; i < Mathf.Min(10, notes.Count); i++) log.AppendLine(notes[i].ToString());
            Debug.Log(log.ToString());
        }
        [MenuItem("Tools/Chart/Build Believer Chart")]
        private static void BuildBelieverChart()
        {
            var embedded = AssetDatabase.LoadAssetAtPath<SongEmbedded>("Assets/Config/SongEmbedded.asset");
            var song = embedded != null ? embedded.Find("Believer_ImagineDragons_Tutorial") : null;
            if (song == null || song.data == null)
            {
                Debug.LogError("Believer is not in Config/SongEmbedded.asset.");
                return;
            }

            var markers = new List<ChartMarker>();
            var chart = ChartBuilder.Build(MidiChartReader.Read(song.data.bytes, markers), markers);

            var log = new StringBuilder();
            log.AppendLine($"{chart.Count} notes, left {chart.CountWhere(n => n.lane == 0)}, right {chart.CountWhere(n => n.lane == 1)}, " +
                           $"hold {chart.CountWhere(n => n.isHold)}, star {chart.CountWhere(n => n.isStar)}, ends {chart.EndTime:0.000}s");
            foreach (var note in chart.notes) log.AppendLine(note.ToString());
            Debug.Log(log.ToString());
        }
    }
}
