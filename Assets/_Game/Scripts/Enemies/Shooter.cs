using PainterJourney.Core;
using UnityEngine;

namespace PainterJourney.Enemies
{
    /// <summary>
    /// Enemy type B. It never moves by itself (a platform can carry it) and fires a paint blob firstShotDelay seconds after the room
    /// starts, then one every fireInterval seconds until it dies. Each blob starts at its centre
    /// and flies at blobSpeed toward the player's centre as it was at the moment of firing.
    /// Touching it is harmless (its collider is a trigger). It listens to its Health: a short
    /// flash on a hit that doesn't kill it, and at 0 HP it disappears and stops firing.
    /// Its picture, the child Art, turns toward the player and shakes shortly before every shot.
    /// The room reload brings it back. All numbers come from ShooterConfig, and the sounds from SoundConfig.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    [RequireComponent(typeof(Health))]
    public class Shooter : MonoBehaviour
    {
        // Closer than this to the player's centre counts as no direction to aim in. Not a tuning value.
        private const float MinAimDistance = 0.0001f;

        // Cream from the palette in ArtStyle.md. Not a tuning value.
        private static readonly Color HitColor = new Color32(0xF0, 0xDF, 0xB8, 0xFF);

        [SerializeField] private ShooterConfig config;
        [Tooltip("The player it aims at. Its position at the moment of firing is the target.")]
        [SerializeField] private Transform player;
        [Tooltip("The picture, on the child Art.")]
        [SerializeField] private CharacterArt art;
        [Tooltip("The blob prefab, created once per shot.")]
        [SerializeField] private PaintBlob blobPrefab;
        [SerializeField] private SoundConfig sounds;

        private Health health;
        private int lastHealth;
        private float nextShotTime;

        private void Awake()
        {
            health = GetComponent<Health>();
            health.Initialize(config.maxHealth);
            lastHealth = health.Current;

            // The room starts when the scene loads, so the first-shot timer starts here too.
            nextShotTime = Time.time + config.firstShotDelay;
        }

        private void OnEnable()
        {
            health.Changed += OnHealthChanged;
            health.Died += OnDied;
        }

        private void OnDisable()
        {
            health.Changed -= OnHealthChanged;
            health.Died -= OnDied;
        }

        private void Update()
        {
            FacePlayer();

            if (Time.time >= nextShotTime)
            {
                Fire();
                // Counted from the planned time, not from this frame, so the rhythm doesn't drift.
                nextShotTime += config.fireInterval;
            }

            // Only a warning for the player. The shot comes at its planned time.
            bool isAboutToFire = nextShotTime - Time.time <= config.shakeTime;
            art.Shake(isAboutToFire, config.shakePixels, config.shakesPerSecond);
        }

        private void Fire()
        {
            Vector2 origin = transform.position;
            Vector2 toPlayer = (Vector2)player.position - origin;

            // The player standing inside the Shooter: no direction to aim in, so it fires straight left.
            Vector2 direction = toPlayer.sqrMagnitude > MinAimDistance * MinAimDistance ? toPlayer.normalized : Vector2.left;

            PaintBlob blob = Instantiate(blobPrefab, origin, Quaternion.identity);
            blob.Launch(direction * config.blobSpeed, config.blobSize, config.blobDamage);
            sounds.Play(Sound.PotShoots);
        }

        private void FacePlayer()
        {
            // Exactly above or below the player it keeps its side.
            float toPlayer = player.position.x - transform.position.x;
            if (toPlayer != 0f)
            {
                art.SetFacing(toPlayer > 0f ? 1 : -1);
            }
        }

        private void OnHealthChanged(int current, int max)
        {
            // Only a hit that leaves the Shooter standing flashes. The killing hit makes it disappear.
            if (current < lastHealth && current > 0)
            {
                // A hit during the flash restarts it.
                art.Flash(HitColor, config.hitFlashDuration);
                sounds.Play(Sound.BrushHit);
            }
            lastHealth = current;
        }

        private void OnDied()
        {
            // Blobs already in the air are not its children, so they keep flying.
            sounds.Play(Sound.PotDies);
            gameObject.SetActive(false);
        }
    }
}
