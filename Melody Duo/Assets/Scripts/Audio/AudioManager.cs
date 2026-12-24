using System.Collections;
using Song.Config;
using Song.Loading;
using UnityEngine;

namespace Audio
{
    public sealed class AudioManager : MonoBehaviour
    {
        private const string PrefabPath = "Audio/AudioManager";
        private const string MusicVolumeKey = "MusicVolume";
        private const string SfxVolumeKey = "SfxVolume";

        [SerializeField] private AudioSource gameplayMusic;
        [SerializeField] private AudioSource preview;
        [SerializeField] private SongLibrary songs;
        [Tooltip("One-shot sounds that can overlap.")]
        [SerializeField] private int sfxVoices = 6;

        [Header("Preview")]
        [Tooltip("Where the preview starts, as a fraction of the song (until the sheet gives a preview start).")]
        [Range(0f, 0.9f)]
        [SerializeField] private float previewStart = 0.3f;
        [SerializeField] private float previewFade = 0.5f;

        private AudioSource[] _sfx;
        private int _nextSfx;
        private SongLease _previewLease;
        private SongData _previewSong;
        private Coroutine _previewFading;
        private float _fadeTarget;
        private System.Action _fadeDone;

        public static AudioManager Instance { get; private set; }

        public AudioSource GameplayMusic => gameplayMusic;
        public SongLibrary Songs => songs;

        public float MusicVolume
        {
            get => PlayerPrefs.GetFloat(MusicVolumeKey, 1f);
            set
            {
                PlayerPrefs.SetFloat(MusicVolumeKey, Mathf.Clamp01(value));
                PlayerPrefs.Save();
                ApplyVolumes();
            }
        }

        /// <summary>0..1, saved.</summary>
        public float SfxVolume
        {
            get => PlayerPrefs.GetFloat(SfxVolumeKey, 1f);
            set
            {
                PlayerPrefs.SetFloat(SfxVolumeKey, Mathf.Clamp01(value));
                PlayerPrefs.Save();
                ApplyVolumes();
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Instance = null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Create()
        {
            var prefab = Resources.Load<AudioManager>(PrefabPath);
            if (prefab == null)
            {
                Debug.LogError($"[AudioManager] Missing prefab Resources/{PrefabPath}.");
                return;
            }
            Instantiate(prefab).name = prefab.name;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            _sfx = new AudioSource[Mathf.Max(1, sfxVoices)];
            for (var i = 0; i < _sfx.Length; i++)
            {
                var voice = new GameObject("Sfx_" + i).AddComponent<AudioSource>();
                voice.transform.SetParent(transform, false);
                voice.playOnAwake = false;
                _sfx[i] = voice;
            }
            ApplyVolumes();
        }

        private void ApplyVolumes()
        {
            gameplayMusic.volume = MusicVolume;
            if (_previewFading == null) preview.volume = MusicVolume;
            foreach (var voice in _sfx) voice.volume = SfxVolume;
        }


        public void PlaySfx(AudioClip clip, float volume = 1f)
        {
            if (clip == null) return;
            var voice = _sfx[_nextSfx++ % _sfx.Length];
            voice.PlayOneShot(clip, volume);
        }

        public void PlayPreview(SongData song)
        {
            if (song == null || song == _previewSong) return;
            StopPreview();
            _previewSong = song;
            var lease = songs.Acquire(song, StartPreview, error =>
            {
                if (_previewSong == song) _previewSong = null;
                Debug.LogWarning("[AudioManager] Preview: " + error, this);
            });
            if (_previewSong == song && !lease.Released) _previewLease = lease;
        }

        /// <summary>Fade the preview out and let its song go.</summary>
        public void StopPreview()
        {
            _previewSong = null;
            if (_previewLease == null) return;
            var lease = _previewLease;
            _previewLease = null;
            Fade(0f, () =>
            {
                preview.Stop();
                preview.clip = null;
                songs.Release(lease);
            });
        }

        private void StartPreview(SongLease lease)
        {
            if (lease.Song != _previewSong) return; // another preview was asked for meanwhile
            CompleteFade(); // the previous song's fade-out must finish (and release it) before this one plays
            _previewLease = lease;
            var clip = lease.Files.audio;
            preview.Stop();
            preview.clip = clip;
            preview.loop = true;
            preview.time = clip.length * previewStart;
            preview.volume = 0f;
            preview.Play();
            Fade(MusicVolume, null);
        }

        private void Fade(float to, System.Action done)
        {
            CompleteFade();
            _fadeTarget = to;
            _fadeDone = done;
            _previewFading = StartCoroutine(FadeRoutine(to));
        }

        private void CompleteFade()
        {
            if (_previewFading == null) return;
            StopCoroutine(_previewFading);
            EndFade();
        }

        private void EndFade()
        {
            preview.volume = _fadeTarget;
            _previewFading = null;
            var done = _fadeDone;
            _fadeDone = null;
            done?.Invoke();
        }

        private IEnumerator FadeRoutine(float to)
        {
            var from = preview.volume;
            for (var t = 0f; t < previewFade; t += Time.unscaledDeltaTime)
            {
                preview.volume = Mathf.Lerp(from, to, t / previewFade);
                yield return null;
            }
            EndFade();
        }
    }
}
