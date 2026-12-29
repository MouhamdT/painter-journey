using System;
using System.Collections.Generic;
using UnityEngine;

namespace PainterJourney.Core
{
    /// <summary>
    /// The music, all sounds and their numbers. One asset lives in Assets/_Game/Config/SoundConfig.asset.
    /// Whoever makes a sound has this asset in the Inspector and calls Play. The asset passes it on to
    /// the SoundPlayer of the running game, so nobody has to search for it.
    /// </summary>
    [CreateAssetMenu(fileName = "SoundConfig", menuName = "Painter Journey/Sound Config")]
    public class SoundConfig : ScriptableObject
    {
        [Serializable]
        public class Entry
        {
            public Sound sound;
            public AudioClip clip;
            [Range(0f, 1f)] public float volume = 0.5f;
            [Tooltip("0.08 plays it up to 8 % higher or lower each time. 0 always plays it the same.")]
            [Range(0f, 0.5f)] public float randomPitch;
        }

        [Header("Music")]
        [Tooltip("The one track. It loops through the whole game.")]
        public AudioClip music;

        [Tooltip("Volume in the rooms and the boss room.")]
        [Range(0f, 1f)] public float musicVolume = 1f;

        [Tooltip("Volume on the menu, the painting screen and the Ending.")]
        [Range(0f, 1f)] public float quietVolume = 0.7f;

        [Tooltip("Hz. Above this the quiet music is muffled.")]
        [Range(10f, 22000f)] public float quietCutoff = 900f;

        [Tooltip("Speed of the music in the boss room. 1 is normal.")]
        [Min(0.1f)] public float bossSpeed = 1.1f;

        [Tooltip("Seconds for a change between the screens, the rooms and the boss room.")]
        [Min(0f)] public float moodFade = 0.5f;

        [Tooltip("Share of the music's volume that is left during a jingle.")]
        [Range(0f, 1f)] public float jingleMusicVolume = 0.2f;

        [Tooltip("Seconds in which the music goes down when a jingle starts.")]
        [Min(0f)] public float jingleFadeDown = 0.1f;

        [Tooltip("Seconds in which the music comes back after a jingle.")]
        [Min(0f)] public float jingleFadeUp = 0.5f;

        [Header("Sounds")]
        [Tooltip("Seconds in which the same sound plays only once, for example when two pots shoot at the same moment.")]
        [Min(0f)] public float sameSoundGap = 0.05f;

        [Tooltip("Seconds the painter must be in the air before a landing makes a sound.")]
        [Min(0f)] public float landMinAirTime = 0.1f;

        public List<Entry> sounds = new List<Entry>();

        /// <summary>The one object that plays everything. It sets this itself. Empty while no game runs.</summary>
        public SoundPlayer Player { get; set; }

        public void Play(Sound sound)
        {
            if (Player != null)
            {
                Player.Play(sound);
            }
        }

        /// <summary>The file and numbers of a sound, or null if it isn't in the list.</summary>
        public Entry Find(Sound sound)
        {
            foreach (Entry entry in sounds)
            {
                if (entry.sound == sound)
                {
                    return entry;
                }
            }
            return null;
        }
    }
}
