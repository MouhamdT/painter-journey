using PainterJourney.Core;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace PainterJourney.Rooms
{
    /// <summary>
    /// Makes a room dark, with a circle of light around the painter. The circle grows with every
    /// enemy that dies. When the last one dies, the whole room becomes bright and the painter's
    /// own light fades, because it isn't needed any more. When the player dies, the circle closes.
    /// The room reload brings the dark back. All numbers come from DarkRoomConfig.
    /// </summary>
    public class DarkRoom : MonoBehaviour
    {
        // The brightness of the Global Light 2D in every other room. Not a tuning value.
        private const float NormalBrightness = 1f;

        [SerializeField] private DarkRoomConfig config;
        [Tooltip("Tells how many enemies are dead.")]
        [SerializeField] private RoomClear roomClear;
        [SerializeField] private Health player;
        [Tooltip("The room's Global Light 2D.")]
        [SerializeField] private Light2D roomLight;
        [Tooltip("The round light that follows the player.")]
        [SerializeField] private Light2D painterLight;
        [SerializeField] private SoundConfig sounds;

        private LightState from;
        private LightState to;
        private float changeTimeLeft;

        // What changes over time: the room's brightness, the circle's radius and its brightness.
        private struct LightState
        {
            public float Room;
            public float Radius;
            public float Circle;

            public static LightState Lerp(LightState a, LightState b, float t)
            {
                return new LightState
                {
                    Room = Mathf.Lerp(a.Room, b.Room, t),
                    Radius = Mathf.Lerp(a.Radius, b.Radius, t),
                    Circle = Mathf.Lerp(a.Circle, b.Circle, t),
                };
            }
        }

        private void Awake()
        {
            to = new LightState { Room = config.darkness, Radius = config.lightRadius, Circle = NormalBrightness };
            from = to;
            Show(to);
        }

        private void OnEnable()
        {
            roomClear.EnemyDied += OnEnemyDied;
            player.Died += OnPlayerDied;
        }

        private void OnDisable()
        {
            roomClear.EnemyDied -= OnEnemyDied;
            player.Died -= OnPlayerDied;
        }

        private void Update()
        {
            if (changeTimeLeft <= 0f)
            {
                return;
            }

            changeTimeLeft -= Time.deltaTime;
            Show(Current());
        }

        private void OnEnemyDied(int dead, int total)
        {
            LightState next = to;
            if (dead == total)
            {
                next.Room = NormalBrightness;
                next.Circle = 0f;
            }
            else if (!player.IsDead)
            {
                next.Radius = config.lightRadius + dead * config.lightPerEnemy;
            }
            ChangeTo(next);

            if (!player.IsDead)
            {
                sounds.Play(Sound.LightGrows);
            }
        }

        private void OnPlayerDied()
        {
            LightState next = to;
            next.Radius = 0f;
            ChangeTo(next);
        }

        /// <summary>Starts from what is visible now, so a change during another one doesn't jump.</summary>
        private void ChangeTo(LightState next)
        {
            from = Current();
            to = next;
            changeTimeLeft = config.lightChangeTime;
            Show(Current());
        }

        private LightState Current()
        {
            return changeTimeLeft > 0f ? LightState.Lerp(to, from, changeTimeLeft / config.lightChangeTime) : to;
        }

        private void Show(LightState state)
        {
            roomLight.intensity = state.Room;
            painterLight.intensity = state.Circle;
            painterLight.pointLightInnerRadius = Mathf.Min(config.fullLightRadius, state.Radius);
            painterLight.pointLightOuterRadius = state.Radius;
            painterLight.enabled = state.Radius > 0f && state.Circle > 0f;
        }
    }
}
