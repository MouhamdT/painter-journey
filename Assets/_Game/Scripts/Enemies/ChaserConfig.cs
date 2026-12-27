using UnityEngine;

namespace PainterJourney.Enemies
{
    /// <summary>
    /// All tuning numbers for enemy type A, the Chaser. One asset lives in Assets/_Game/Config/ChaserConfig.asset.
    /// </summary>
    [CreateAssetMenu(fileName = "ChaserConfig", menuName = "Painter Journey/Chaser Config")]
    public class ChaserConfig : ScriptableObject
    {
        [Tooltip("The Chaser's HP. Each brush hit takes 1.")]
        [Min(1)]
        public int maxHealth = 3;

        [Tooltip("Units per second while chasing, along the floor toward the player's x.")]
        [Min(0f)]
        public float moveSpeed = 4f;

        [Tooltip("It starts chasing when the player's centre is this close sideways (any height). Once it chases, it never stops.")]
        [Min(0f)]
        public float noticeRange = 6f;

        [Tooltip("Seconds it stands still at the edge of a gap before it jumps, as a warning.")]
        [Min(0f)]
        public float jumpWarning = 0.4f;

        [Tooltip("How many units its feet rise in the middle of a jump over a gap. It crosses at moveSpeed.")]
        [Min(0f)]
        public float jumpHeight = 1.5f;

        [Tooltip("Damage to the player per touch.")]
        [Min(1)]
        public int contactDamage = 1;

        [Tooltip("Seconds it stands still and can't hurt after it hurts the player.")]
        [Min(0f)]
        public float hitPause = 1f;

        [Tooltip("Seconds its picture stays cream after a brush hit that doesn't kill it.")]
        [Min(0f)]
        public float hitFlashDuration = 0.15f;

        [Header("Picture")]
        [Tooltip("How many art pixels the picture goes up with each step. 0 = no bob.")]
        [Min(0)]
        public int bobPixels = 2;

        [Tooltip("Steps per second while walking.")]
        [Min(0f)]
        public float bobsPerSecond = 4f;
    }
}
