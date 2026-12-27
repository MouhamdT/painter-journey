using UnityEngine;

namespace PainterJourney.Enemies
{
    /// <summary>
    /// All tuning numbers for the boss, the Grey. One asset lives in Assets/_Game/Config/BossConfig.asset.
    /// </summary>
    [CreateAssetMenu(fileName = "BossConfig", menuName = "Painter Journey/Boss Config")]
    public class BossConfig : ScriptableObject
    {
        [Header("Health")]
        [Tooltip("The boss's HP. Each brush hit takes 1.")]
        [Min(1)]
        public int maxHealth = 12;

        [Tooltip("Seconds it blinks after a hit. While it blinks, it can't be hurt again.")]
        [Min(0f)]
        public float hitProtection = 0.6f;

        [Tooltip("Seconds of cream, then seconds of normal, while it blinks after a hit.")]
        [Min(0.01f)]
        public float blinkTime = 0.2f;

        [Header("Rhythm")]
        [Tooltip("Seconds from the room starting to the first warning.")]
        [Min(0f)]
        public float firstAttackDelay = 1.5f;

        [Tooltip("Seconds it rests after each attack.")]
        [Min(0f)]
        public float restTime = 1.2f;

        [Tooltip("Seconds it rests after each attack from half HP down.")]
        [Min(0f)]
        public float restTimeAngry = 0.8f;

        [Tooltip("Damage to the player from the dash and from the slam, once per attack.")]
        [Min(1)]
        public int contactDamage = 1;

        [Header("Dash")]
        [Tooltip("Seconds it leans back before the dash.")]
        [Min(0f)]
        public float dashWarning = 0.6f;

        [Tooltip("Units per second along the floor.")]
        [Min(0.1f)]
        public float dashSpeed = 14f;

        [Tooltip("It stops when it is this many units past the player, or at the wall.")]
        [Min(0f)]
        public float dashPast = 3f;

        [Header("Shots")]
        [Tooltip("Seconds its eye is orange before the first shot.")]
        [Min(0f)]
        public float shotWarning = 0.5f;

        [Tooltip("Shots in a row. It stops earlier when one hits the player.")]
        [Min(1)]
        public int shotCount = 3;

        [Tooltip("Seconds between the shots.")]
        [Min(0.02f)]
        public float shotInterval = 0.4f;

        [Tooltip("Units per second, toward where the player was at the moment of firing.")]
        [Min(0f)]
        public float blobSpeed = 8f;

        [Tooltip("Width and height of a shot and of a splash, in units.")]
        [Min(0.01f)]
        public float blobSize = 0.5f;

        [Tooltip("Damage to the player per shot or splash.")]
        [Min(1)]
        public int blobDamage = 1;

        [Header("Slam")]
        [Tooltip("Seconds it crouches before the jump.")]
        [Min(0f)]
        public float slamWarning = 0.5f;

        [Tooltip("Seconds from the take-off to the landing.")]
        [Min(0.1f)]
        public float slamTime = 0.9f;

        [Tooltip("How many units its feet rise in the middle of the jump.")]
        [Min(0f)]
        public float slamHeight = 5f;

        [Tooltip("Units per second of the two splashes that run along the floor after the landing.")]
        [Min(0f)]
        public float splashSpeed = 7f;
    }
}
