using System;
using UnityEngine;

namespace PainterJourney.Core
{
    /// <summary>
    /// Plays all sounds. Every scene has one in the prefab Sound. The first one stays while scenes
    /// load, so no sound is cut off when an enemy disappears or a room restarts. A later one tells
    /// the first which mood its scene has and removes itself.
    /// Each voice plays one sound at a time. All numbers come from SoundConfig.
    /// </summary>
    public class SoundPlayer : MonoBehaviour
    {
        [SerializeField] private SoundConfig config;
        [Tooltip("As many sounds as there are voices can play at the same time.")]
        [SerializeField] private AudioSource[] voices;
        [Tooltip("How the music sounds in this scene.")]
        [SerializeField] private MusicMood mood;

        private float[] voiceStarted;
        private float[] lastPlayed;

        /// <summary>The mood of the scene that was loaded last.</summary>
        public MusicMood Mood => mood;

        private void Awake()
        {
            if (config.Player != null)
            {
                config.Player.mood = mood;
                Destroy(gameObject);
                return;
            }

            config.Player = this;
            DontDestroyOnLoad(gameObject);

            voiceStarted = new float[voices.Length];
            lastPlayed = new float[Enum.GetValues(typeof(Sound)).Length];
            Array.Fill(lastPlayed, float.NegativeInfinity);
        }

        private void OnDestroy()
        {
            if (config.Player == this)
            {
                config.Player = null;
            }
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
