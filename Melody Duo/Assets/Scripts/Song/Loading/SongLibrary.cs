using System;
using System.Collections.Generic;
using Song.Config;
using UnityEngine;

namespace Song.Loading
{
    /// <summary>A hold on a loaded song. Give it back with SongLibrary.Release when done.</summary>
    public sealed class SongLease
    {
        public SongData Song { get; internal set; }
        public SongFiles Files { get; internal set; }
        public bool Released { get; internal set; }
    }

    /// <summary>
    /// The one owner of loaded songs, shared by the preview and gameplay. A song is loaded once however many
    /// users it has, and its downloaded clip is destroyed only when nobody uses it any more. The last few songs nobody
    /// uses are kept, so preview → play of the same song (or back) needs no reload.
    /// </summary>
    public sealed class SongLibrary : MonoBehaviour
    {
        [SerializeField] private SongFileLoader loader;
        [Tooltip("Songs nobody uses that stay loaded (oldest unloaded first).")]
        [SerializeField] private int keepIdle = 2;

        private sealed class Waiter
        {
            public SongLease lease;
            public Action<SongLease> ready;
            public Action<string> failed;
        }

        private sealed class Entry
        {
            public SongData song;
            public SongFiles files;
            public int users;
            public bool loading;
            public float progress;
            public readonly List<Waiter> waiting = new();
        }

        private readonly Dictionary<string, Entry> _entries = new();
        private readonly List<Entry> _idle = new(); // oldest first

        public SongLease Acquire(SongData song, Action<SongLease> ready, Action<string> failed)
        {
            var lease = new SongLease { Song = song };
            if (song == null)
            {
                lease.Released = true;
                failed?.Invoke("No song.");
                return lease;
            }

            if (!_entries.TryGetValue(song.id, out var entry))
            {
                entry = new Entry { song = song };
                _entries[song.id] = entry;
            }
            entry.users++;
            _idle.Remove(entry);

            if (entry.files != null)
            {
                lease.Files = entry.files;
                ready?.Invoke(lease);
                return lease;
            }

            entry.waiting.Add(new Waiter { lease = lease, ready = ready, failed = failed });
            if (!entry.loading)
            {
                entry.loading = true;
                entry.progress = 0f;
                StartCoroutine(loader.Load(song, files => OnLoaded(entry, files), error => OnFailed(entry, error),
                    p => entry.progress = p));
            }
            return lease;
        }

        /// <summary>How far a song is loaded, 0..1.</summary>
        public float Progress(SongData song)
        {
            if (song == null || !_entries.TryGetValue(song.id, out var entry)) return 0f;
            return entry.files != null ? 1f : entry.progress;
        }

        public void Release(SongLease lease)
        {
            if (lease == null || lease.Released) return;
            lease.Released = true;
            if (!_entries.TryGetValue(lease.Song.id, out var entry)) return;
            entry.users--;
            if (entry.users <= 0 && !entry.loading) MakeIdle(entry);
        }

        private void OnLoaded(Entry entry, SongFiles files)
        {
            entry.loading = false;
            entry.files = files;
            var waiting = entry.waiting.ToArray();
            entry.waiting.Clear();
            foreach (var w in waiting)
            {
                if (w.lease.Released) continue;
                w.lease.Files = files;
                w.ready?.Invoke(w.lease);
            }
            if (entry.users <= 0) MakeIdle(entry);
        }

        private void OnFailed(Entry entry, string error)
        {
            entry.loading = false;
            _entries.Remove(entry.song.id);
            var waiting = entry.waiting.ToArray();
            entry.waiting.Clear();
            foreach (var w in waiting)
            {
                if (w.lease.Released) continue;
                w.lease.Released = true; // nothing to give back
                w.failed?.Invoke(error);
            }
        }

        private void MakeIdle(Entry entry)
        {
            _idle.Remove(entry);
            _idle.Add(entry);
            while (_idle.Count > Mathf.Max(0, keepIdle))
            {
                var oldest = _idle[0];
                _idle.RemoveAt(0);
                Unload(oldest);
            }
        }

        private void Unload(Entry entry)
        {
            _entries.Remove(entry.song.id);
            // Embedded clips are assets: never destroy them. Clips opened from the cache are runtime objects.
            if (entry.files != null && entry.files.source != SongSource.Embedded && entry.files.audio != null)
                Destroy(entry.files.audio);
            entry.files = null;
        }

        private void OnDestroy()
        {
            foreach (var entry in new List<Entry>(_entries.Values)) Unload(entry);
            _idle.Clear();
        }
    }
}
