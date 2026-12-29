using System;
using UnityEngine;

namespace PainterJourney.Core
{
    /// <summary>
    /// Plays the music and all sounds. Every scene has one in the prefab Sound. The first one stays
    /// while scenes load, so no sound is cut off when an enemy disappears or a room restarts, and the
    /// music goes on from the same place. A later one tells the first which mood its scene has and
    /// removes itself. The mood fades to its volume, muffling and speed. A jingle makes the music quiet
    /// until it ends. Each voice plays one sound at a time. All numbers come from SoundConfig.
    /// </summary>
    public class SoundPlayer : MonoBehaviour
    {
        // As high as the filter goes, so it lets everything through. Not a tuning value.
        private const float ClearCutoff = 22000f;

        [SerializeField] private SoundConfig config;
        [Tooltip("On its own child object, because the muffling works on everything on the same object.")]
        [SerializeField] private AudioSource music;
        [SerializeField] private AudioLowPassFilter muffling;
        [Tooltip("As many sounds as there are voices can play at the same time.")]
        [SerializeField] private AudioSource[] voices;
        [Tooltip("How the music sounds in this scene.")]
        [SerializeField] private MusicMood mood;

        private float[] voiceStarted;
        private float[] lastPlayed;
        private MusicState from;
        private MusicState to;
        private float fadeTimeLeft;
        private float jingleTimeLeft;
        private float jingleShare = 1f;
        private float musicPlace;

        // What changes with the mood.
        private struct MusicState
        {
            public float Volume;
            public float Cutoff;
            public float Speed;

            public static MusicState Lerp(MusicState a, MusicState b, float t)
            {
                return new MusicState
                {
                    Volume = Mathf.Lerp(a.Volume, b.Volume, t),
                    // By the same factor in the same time, because that is how pitch is heard.
                    Cutoff = a.Cutoff * Mathf.Pow(b.Cutoff / a.Cutoff, t),
                    Speed = Mathf.Lerp(a.Speed, b.Speed, t),
                };
            }
        }

        /// <summary>The mood of the scene that was loaded last.</summary>
        public MusicMood Mood => mood;

        private void Awake()
        {
            if (config.Player != null)
            {
                config.Player.ChangeMood(mood);
                Destroy(gameObject);
                return;
            }

            config.Player = this;
            DontDestroyOnLoad(gameObject);

            voiceStarted = new float[voices.Length];
            lastPlayed = new float[Enum.GetValues(typeof(Sound)).Length];
            Array.Fill(lastPlayed, float.NegativeInfinity);

            to = StateOf(mood);
            from = to;
            ShowMusic();
            music.clip = config.music;
            music.Play();
            AudioSettings.OnAudioConfigurationChanged += RestartMusic;
        }

        private void OnDestroy()
        {
            if (config.Player == this)
            {
                AudioSettings.OnAudioConfigurationChanged -= RestartMusic;
                config.Player = null;
            }
        }

        private void Update()
        {
            // Unscaled, so the music doesn't depend on the game's speed.
            float step = Time.unscaledDeltaTime;
            fadeTimeLeft = Mathf.Max(0f, fadeTimeLeft - step);

            bool isJingle = jingleTimeLeft > 0f;
            jingleTimeLeft -= step;
            float share = isJingle ? config.jingleMusicVolume : 1f;
            float seconds = isJingle ? config.jingleFadeDown : config.jingleFadeUp;
            float change = seconds > 0f ? (1f - config.jingleMusicVolume) * step / seconds : 1f;
            jingleShare = Mathf.MoveTowards(jingleShare, share, change);

            ShowMusic();

            if (music.isPlaying)
            {
                musicPlace = music.time;
            }
        }

        // Unity stops everything when its sound system restarts, for example for new headphones.
        private void RestartMusic(bool deviceWasChanged)
        {
            music.Play();
            music.time = musicPlace;
        }

        public void Play(Sound sound)
        {
            SoundConfig.Entry entry = config.Find(sound);
            float now = Time.unscaledTime;
            if (entry == null || now - lastPlayed[(int)sound] < config.sameSoundGap)
            {
                return;
            }

            lastPlayed[(int)sound] = now;
            int index = FreeVoice();
            voiceStarted[index] = now;

            AudioSource voice = voices[index];
            voice.clip = entry.clip;
            voice.volume = entry.volume;
            voice.pitch = 1f + UnityEngine.Random.Range(-entry.randomPitch, entry.randomPitch);
            voice.Play();

            if (sound == Sound.JingleLose || sound == Sound.JingleWin)
            {
                jingleTimeLeft = entry.clip.length;
            }
        }

        /// <summary>Starts from what is heard now, so a change during another one doesn't jump.</summary>
        private void ChangeMood(MusicMood next)
        {
            if (next == mood)
            {
                return;
            }

            from = CurrentState();
            to = StateOf(next);
            mood = next;
            fadeTimeLeft = config.moodFade;
        }

        private MusicState StateOf(MusicMood wanted)
        {
            bool isQuiet = wanted == MusicMood.Quiet;
            return new MusicState
            {
                Volume = isQuiet ? config.quietVolume : config.musicVolume,
                Cutoff = isQuiet ? config.quietCutoff : ClearCutoff,
                Speed = wanted == MusicMood.Fast ? config.bossSpeed : 1f,
            };
        }

        private MusicState CurrentState()
        {
            return fadeTimeLeft > 0f ? MusicState.Lerp(to, from, fadeTimeLeft / config.moodFade) : to;
        }

        private void ShowMusic()
        {
            MusicState now = CurrentState();
            music.volume = now.Volume * jingleShare;
            music.pitch = now.Speed;
            muffling.cutoffFrequency = now.Cutoff;
        }

        /// <summary>A voice that is silent. If all of them play, the one that started first.</summary>
        private int FreeVoice()
        {
            int oldest = 0;
            for (int i = 0; i < voices.Length; i++)
            {
                if (!voices[i].isPlaying)
                {
                    return i;
                }
                if (voiceStarted[i] < voiceStarted[oldest])
                {
                    oldest = i;
                }
            }
            return oldest;
        }
    }
}
