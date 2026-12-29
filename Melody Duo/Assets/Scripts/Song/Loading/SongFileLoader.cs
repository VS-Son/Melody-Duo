using System;
using System.Collections;
using System.IO;
using Song.Chart;
using Song.Config;
using UnityEngine;
using UnityEngine.Networking;

namespace Song.Loading
{
    public sealed class SongFileLoader : MonoBehaviour
    { private const string ChartFile = "chart.bytes";
        private const string AudioFile = "audio.mp3";
        /// <summary>In the error text when the server could not be reached at all.</summary>
        public const string NoConnection = "no connection";
        // Shares of the load progress: chart, then audio, then opening the clip.
        private const float ChartPart = 0.05f, AudioPart = 0.95f;

        [SerializeField] private SongEmbedded embedded;
        [SerializeField] private int timeoutSeconds = 30;
        /// <summary>Run with StartCoroutine. Calls exactly one of done / failed; progress (0..1) while it runs.</summary>
        public IEnumerator Load(SongData song, Action<SongFiles> done, Action<string> failed, Action<float> progress = null)
        {
            if (song == null)
            {
                failed?.Invoke("No song.");
                yield break;
            }

            // 1. Shipped in the build.
            var local = embedded != null ? embedded.Find(song.id) : null;
            if (local != null && local.data != null && local.clip != null)
            {
                done?.Invoke(new SongFiles { chart = local.data.bytes, audio = local.clip, source = SongSource.Embedded });
                yield break;
            }

            // Songs meant to ship in the build have file names, not links, in the sheet: say so instead of trying to download.
            if (!IsLink(song.fileData) || !IsLink(song.fileAudio))
            {
                var why = local == null
                    ? "is not in SongEmbedded"
                    : "has an entry in SongEmbedded without its " + (local.clip == null ? "audio clip" : "chart (.bytes)");
                failed?.Invoke($"{song.id}: {why}, and the sheet gives no download link " +
                               $"(fileData '{song.fileData}', fileAudio '{song.fileAudio}'). Add its mp3 + chart to Config/Song/SongEmbedded " +
                               "(Tools/Song/Check Embedded Songs lists every such song).");
                yield break;
            }

            // 2. Cache, else 3. download into the cache.
            var source = SongSource.Cache;
            if (!SongCache.TryGet(song.id, ChartFile, song.revision, out var chartPath) ||
                !SongCache.TryGet(song.id, AudioFile, song.revision, out var audioPath))
            {
                source = SongSource.Download;
                SongCache.Delete(song.id); // an older revision, or a download that never finished

                byte[] chart = null, audio = null;
                string error = null;

                yield return Download(song.fileData, b => chart = b, e => error = e, p => progress?.Invoke(p * ChartPart));
                if (error != null) { Fail(song, "chart: " + error, failed); yield break; }
                // A wrong link often answers with an HTML error page: never cache what is not a chart.
                if (MidiChartReader.Read(chart).Count == 0) { Fail(song, "chart has no notes: " + song.fileData, failed); yield break; }
                chartPath = SongCache.Write(song.id, ChartFile, chart);

                yield return Download(song.fileAudio, b => audio = b, e => error = e, p => progress?.Invoke(Mathf.Lerp(ChartPart, AudioPart, p)));
                if (error != null) { Fail(song, "audio: " + error, failed); yield break; }
                audioPath = SongCache.Write(song.id, AudioFile, audio);

                SongCache.MarkComplete(song.id, song.revision); // last: the folder is now complete
            }
            progress?.Invoke(AudioPart);
            AudioClip clip = null;
            string clipError = null;
            yield return LoadClip(audioPath, c => clip = c, e => clipError = e);
            if (clipError != null) { Fail(song, "audio: " + clipError, failed); yield break; }

            done?.Invoke(new SongFiles { chart = File.ReadAllBytes(chartPath), audio = clip, source = source });
        }
        public static bool IsLink(string path) =>
            !string.IsNullOrEmpty(path) &&
            (path.StartsWith("https://", StringComparison.OrdinalIgnoreCase) || path.StartsWith("http://", StringComparison.OrdinalIgnoreCase));

        private IEnumerator Download(string url, Action<byte[]> ok, Action<string> fail, Action<float> progress)
        {
            if (string.IsNullOrEmpty(url))
            {
                fail("no link in the sheet");
                yield break;
            }
            using (var req = UnityWebRequest.Get(url))
            {
                req.timeout = timeoutSeconds;
                var sending = req.SendWebRequest();
                while (!sending.isDone)
                {
                    progress(Mathf.Clamp01(req.downloadProgress));
                    yield return null;
                }
                if (req.result == UnityWebRequest.Result.Success) ok(req.downloadHandler.data);
                else if (req.result == UnityWebRequest.Result.ConnectionError) fail($"{NoConnection}: {req.error} ({url})");
                else fail($"{req.error} ({url})");
            }
        }

        private static IEnumerator LoadClip(string path, Action<AudioClip> ok, Action<string> fail)
        {
            using (var req = UnityWebRequestMultimedia.GetAudioClip(new Uri(path).AbsoluteUri, AudioType.MPEG))
            {
                yield return req.SendWebRequest();
                if (req.result != UnityWebRequest.Result.Success)
                {
                    fail(req.error);
                    yield break;
                }
                var clip = DownloadHandlerAudioClip.GetContent(req);
                if (clip == null || clip.length <= 0f) fail("not a playable mp3");
                else ok(clip);
            }
        }

        // Nothing half-done stays in the cache.
        private static void Fail(SongData song, string message, Action<string> failed)
        {
            SongCache.Delete(song.id);
            failed?.Invoke($"{song.id}: {message}");
        }
    }
}
