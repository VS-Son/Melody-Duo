using Song.Chart;
using Song.Config;
using UnityEngine;

namespace Song.Loading
{
    public sealed class SongFileLoaderTest: MonoBehaviour
    {
        [SerializeField] private SongFileLoader loader;
        [SerializeField] private SongConfig songConfig;

        [ContextMenu("Load Embedded")]
        private void LoadEmbedded() => Run(songConfig.Find("Believer_ImagineDragons_Tutorial"));

        [ContextMenu("Load Online")]
        private void LoadOnline() => Run(songConfig.Find("YouGotMeToo_LovingCaliber_easy"));

        [ContextMenu("Load Bad Link")]
        private void LoadBadLink()
        {
            // A copy, so the real config row is not changed.
            var bad = JsonUtility.FromJson<SongData>(JsonUtility.ToJson(songConfig.Find("YouGotMeToo_LovingCaliber_easy")));
            bad.id = "BadLink_Test";
            bad.fileData = "https://d2jyo5jq6fv6y.cloudfront.net/23q3duettiles/Content/does_not_exist.mid";
            Run(bad);
        }

        [ContextMenu("Clear Cache")]
        private void ClearCache() => SongCache.Delete("YouGotMeToo_LovingCaliber_easy");

        private void Run(SongData song)
        {
            var start = Time.realtimeSinceStartup;
            StartCoroutine(loader.Load(song, files => Debug.Log($"{song.id}: {files.source}, chart {files.chart.Length} bytes " +
                                                                $"({MidiChartReader.Read(files.chart).Count} notes), audio {files.audio.length:0.00}s, " +
                                                                $"{(Time.realtimeSinceStartup - start) * 1000:0} ms"),
                error => Debug.LogWarning("FAILED " + error)));
        }
    }
}
