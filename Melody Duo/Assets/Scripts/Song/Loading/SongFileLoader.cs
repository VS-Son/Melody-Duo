using System;
using System.Collections;
using Song.Config;
using UnityEngine;

namespace Song.Loading
{
    /// <summary>
    /// Gets a song's files from the best place: embedded in the build (SongEmbedded), the download cache,
    /// or the link in the sheet (then caches it). The rest of the game only sees SongFiles.
    /// </summary>
    public sealed class SongFileLoader : MonoBehaviour
    {
        [SerializeField] private SongEmbedded embedded;

        /// <summary>Run with StartCoroutine. Calls exactly one of done / failed.</summary>
        public IEnumerator Load(SongData song, Action<SongFiles> done, Action<string> failed)
        {
            // TODO (Bài 3):
            // 1. embedded.Find(song.id) -> chart = data.bytes, audio = clip
            // 2. else SongCache.TryRead(...) for fileData / fileAudio
            // 3. else UnityWebRequest (chart) + UnityWebRequestMultimedia.GetAudioClip (audio), then SongCache.Write
            // 4. any error -> failed(message); never leave a broken file in the cache
            failed?.Invoke("SongFileLoader is not written yet (Bài 3).");
            yield break;
        }
    }
}
