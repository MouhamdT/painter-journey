using System.Collections.Generic;
using PainterJourney.Core;
using PainterJourney.Player;
using UnityEngine;

namespace PainterJourney.Enemies
{
    /// <summary>
    /// The boss, the Grey: a tall figure under an old dust sheet with a worn brush. It repeats three attacks in
    /// the same order: a dash along the floor, a jump onto the player that splashes to both sides,
    /// and a few shots. Each attack starts with its own warning (a pose, the color of
    /// the eye, the place of the brush and a sound) and ends with a rest with an empty hood. Only the dash, the
    /// falling half of the jump and the blobs hurt, never the brush.
    /// After a hit it blinks and is protected for a moment. At 0 HP it disappears with its blobs.
    /// The room reload brings it back. All numbers come from BossConfig, and the sounds from SoundConfig.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(BoxCollider2D))]
    [RequireComponent(typeof(Health))]
    public class Boss : MonoBehaviour
    {
        private enum Attack { Dash, Slam, Shots }

        private enum Phase { Rest, Warning, Attack }

        // The timers count down in physics steps, and the sum of the steps is a little off.
        // Without this, a timer could last one step too long. Not a tuning value.
        private const float TimerTolerance = 0.0001f;

        // Closer than this to the player's centre counts as no direction to aim in. Not a tuning value.
        private const float MinAimDistance = 0.0001f;

        // Poses and colours from the boss spec. Not tuning values.
        private const float LeanAngle = 12f;
        private const float CrouchHeight = 0.75f;
        private static readonly Color HitColor = new Color32(0xF0, 0xDF, 0xB8, 0xFF);
        private static readonly Color DashEye = new Color32(0xF2, 0xD2, 0x7A, 0xFF);
        private static readonly Color ShotsEye = new Color32(0xE0, 0x60, 0x3A, 0xFF);
        private static readonly Color SlamEye = new Color32(0xF0, 0xDF, 0xB8, 0xFF);

        // Where the middle of the brush is, seen from the feet of a Grey that faces right, and as z
        // its angle in degrees. 0 is bristles up, and a positive angle tips them back.
        private static readonly Vector3 BrushOnBack = new Vector3(-0.6f, 1.2f, 0f);
        private static readonly Vector3 BrushDashWarning = new Vector3(-0.75f, 1.25f, 20f);
        private static readonly Vector3 BrushDash = new Vector3(-1f, 0.95f, 65f);
        private static readonly Vector3 BrushOverhead = new Vector3(0f, 2.45f, -75f);
        private static readonly Vector3 BrushUp = new Vector3(0f, 1.69f, 0f);

        [SerializeField] private BossConfig config;
        [SerializeField] private Transform player;
        [Tooltip("The blob prefab, for the shots and the splashes.")]
        [SerializeField] private PaintBlob blobPrefab;
        [Tooltip("The walls it stops at.")]
        [SerializeField] private Collider2D leftWall;
        [SerializeField] private Collider2D rightWall;
        [Tooltip("Parent of the sprites, with its pivot at the feet. It leans, crouches and turns. The collider doesn't.")]
        [SerializeField] private Transform pose;
        [SerializeField] private CharacterArt body;
        [SerializeField] private SpriteRenderer eye;
        [Tooltip("Only a picture that shows which attack comes. It has no collider.")]
        [SerializeField] private Transform brush;
        [SerializeField] private SoundConfig sounds;

        private readonly List<PaintBlob> blobs = new List<PaintBlob>();

        private Rigidbody2D rb;
        private Health health;
        private Health playerHealth;
        private int lastHealth;
        private Vector2 halfSize;
        private float floorY;

        private Phase phase = Phase.Rest;
        private Attack attack = Attack.Dash;
        private float timeLeft;
        private int facing;
        private bool canHurt;
        private bool hasHurt;
        private int shotsLeft;
        private int playerHealthBefore;
        private Vector2 slamFrom;
        private float slamToX;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            halfSize = GetComponent<BoxCollider2D>().bounds.extents;
            floorY = rb.position.y;

            health = GetComponent<Health>();
            health.Initialize(config.maxHealth);
            lastHealth = health.Current;
            playerHealth = player.GetComponent<Health>();

            timeLeft = config.firstAttackDelay;
            FacePlayer();
            ShowPose(null, BrushOnBack);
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

        private void FixedUpdate()
        {
            timeLeft -= Time.fixedDeltaTime;
            bool timeIsUp = timeLeft <= TimerTolerance;

            switch (phase)
            {
                case Phase.Rest:
                    if (timeIsUp)
                    {
                        StartWarning();
                    }
                    break;

                case Phase.Warning:
                    // It turns with the player until the attack starts.
                    FacePlayer();
                    if (timeIsUp)
                    {
                        StartAttack();
                    }
                    break;

                case Phase.Attack:
                    ContinueAttack(timeIsUp);
                    break;
            }
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            // One dash or one slam hurts once at most. The rest of the time a touch is harmless.
            if (!canHurt || hasHurt || health.IsDead)
            {
                return;
            }

            if (!other.TryGetComponent<PlayerController>(out _) || !other.TryGetComponent(out Health target))
            {
                return;
            }

            hasHurt = true;
            target.TakeDamage(config.contactDamage);
        }

        private void StartWarning()
        {
            phase = Phase.Warning;
            FacePlayer();

            switch (attack)
            {
                case Attack.Dash:
                    timeLeft = config.dashWarning;
                    ShowPose(DashEye, BrushDashWarning, lean: LeanAngle);
                    sounds.Play(Sound.BossWarnsDash);
                    break;

                case Attack.Shots:
                    timeLeft = config.shotWarning;
                    ShowPose(ShotsEye, BrushUp);
                    sounds.Play(Sound.BossWarnsShots);
                    break;

                case Attack.Slam:
                    timeLeft = config.slamWarning;
                    ShowPose(SlamEye, BrushOverhead, height: CrouchHeight);
                    sounds.Play(Sound.BossWarnsSlam);
                    break;
            }
        }

        private void StartAttack()
        {
            phase = Phase.Attack;
            hasHurt = false;

            switch (attack)
            {
                case Attack.Dash:
                    canHurt = true;
                    ShowPose(DashEye, BrushDash, lean: -LeanAngle);
                    sounds.Play(Sound.BossDash);
                    ContinueDash();
                    break;

                case Attack.Shots:
                    shotsLeft = config.shotCount;
                    playerHealthBefore = playerHealth.Current;
                    ContinueShots();
                    break;

                case Attack.Slam:
                    timeLeft = config.slamTime;
                    slamFrom = rb.position;
                    slamToX = KeepInRoom(player.position.x);
                    ShowPose(SlamEye, BrushOverhead);
                    ContinueSlam();
                    break;
            }
        }

        private void ContinueAttack(bool timeIsUp)
        {
            switch (attack)
            {
                case Attack.Dash:
                    ContinueDash();
                    break;

                case Attack.Shots:
                    if (timeIsUp)
                    {
                        ContinueShots();
                    }
                    break;

                case Attack.Slam:
                    if (timeIsUp)
                    {
                        Land();
                    }
                    else
                    {
                        ContinueSlam();
                    }
                    break;
            }
        }

        /// <summary>Runs on until it is dashPast units past the player, wherever the player is by then.</summary>
        private void ContinueDash()
        {
            float distance = DashDistance();
            if (distance <= TimerTolerance)
            {
                StartRest();
                return;
            }

            // On the last step it moves only the distance that is left.
            rb.linearVelocity = new Vector2(facing * Mathf.Min(config.dashSpeed, distance / Time.fixedDeltaTime), 0f);
        }

        private float DashDistance()
        {
            float stopX = KeepInRoom(player.position.x + facing * config.dashPast);
            return (stopX - rb.position.x) * facing;
        }

        private void ContinueShots()
        {
            // A shot that hits ends the attack, so standing close can't cost all HP at once.
            if (playerHealth.Current < playerHealthBefore)
            {
                StartRest();
                return;
            }

            FacePlayer();
            Vector2 origin = rb.position + Vector2.up * (halfSize.y + config.blobSize * 0.5f);
            Vector2 toPlayer = (Vector2)player.position - origin;
            Vector2 direction = toPlayer.sqrMagnitude > MinAimDistance * MinAimDistance ? toPlayer.normalized : Vector2.down;
            Fire(origin, direction * config.blobSpeed);
            sounds.Play(Sound.BossShot);

            shotsLeft--;

            // The rest starts right after the last shot.
            if (shotsLeft == 0)
            {
                StartRest();
            }
            else
            {
                timeLeft = config.shotInterval;
            }
        }

        private void ContinueSlam()
        {
            // Where it should be after the coming physics step. The height is a curve with its top
            // in the middle, so the second half is the fall, and only the fall hurts.
            float progress = Mathf.Clamp01(1f - (timeLeft - Time.fixedDeltaTime) / config.slamTime);
            canHurt = progress > 0.5f;
            Vector2 next = new Vector2(
                Mathf.Lerp(slamFrom.x, slamToX, progress),
                floorY + 4f * config.slamHeight * progress * (1f - progress));
            rb.linearVelocity = (next - rb.position) / Time.fixedDeltaTime;
        }

        private void Land()
        {
            sounds.Play(Sound.BossSlam);

            // The player already paid for this slam, so there is no splash on top.
            if (!hasHurt)
            {
                float y = floorY - halfSize.y + config.blobSize * 0.5f + 0.05f;
                Fire(new Vector2(rb.position.x - halfSize.x, y), Vector2.left * config.splashSpeed);
                Fire(new Vector2(rb.position.x + halfSize.x, y), Vector2.right * config.splashSpeed);
            }
            StartRest();
        }

        private void StartRest()
        {
            phase = Phase.Rest;
            canHurt = false;
            rb.linearVelocity = Vector2.zero;
            timeLeft = health.Current * 2 <= health.Max ? config.restTimeAngry : config.restTime;
            attack = attack == Attack.Shots ? Attack.Dash : attack + 1;
            ShowPose(null, BrushOnBack);
        }

        private void Fire(Vector2 origin, Vector2 velocity)
        {
            PaintBlob blob = Instantiate(blobPrefab, origin, Quaternion.identity);
            blob.Launch(velocity, config.blobSize, config.blobDamage);

            // Blobs that are gone already don't need to be remembered.
            blobs.RemoveAll(old => old == null);
            blobs.Add(blob);
        }

        /// <summary>The closest x to the given one where its whole body is between the walls.</summary>
        private float KeepInRoom(float x)
        {
            return Mathf.Clamp(x, leftWall.bounds.max.x + halfSize.x, rightWall.bounds.min.x - halfSize.x);
        }

        private void FacePlayer()
        {
            facing = player.position.x < rb.position.x ? -1 : 1;

            // At a wall with the player in the corner behind it, a dash has no room on that side.
            // Then it turns around, so the corner isn't a safe place.
            if (attack == Attack.Dash && DashDistance() <= TimerTolerance)
            {
                facing = -facing;
            }

            Vector3 scale = pose.localScale;
            scale.x = facing;
            pose.localScale = scale;
        }

        /// <summary>
        /// Without an eye color the hood is empty. The brush is one of the places above. A positive
        /// lean is back, away from the player. The height is a share of the normal one.
        /// </summary>
        private void ShowPose(Color? eyeColor, Vector3 brushPlace, float lean = 0f, float height = 1f)
        {
            eye.enabled = eyeColor.HasValue;
            eye.color = eyeColor.GetValueOrDefault();
            brush.localPosition = new Vector3(brushPlace.x, brushPlace.y, 0f);
            brush.localRotation = Quaternion.Euler(0f, 0f, brushPlace.z);
            pose.localScale = new Vector3(facing, height, 1f);
            pose.localRotation = Quaternion.Euler(0f, 0f, lean * facing);
        }

        private void OnHealthChanged(int current, int max)
        {
            if (current < lastHealth && current > 0)
            {
                // Blinking means protected, so both last equally long.
                health.Protect(config.hitProtection);
                body.Flash(HitColor, config.hitProtection, config.blinkTime);
                sounds.Play(Sound.BossHurt);
            }
            lastHealth = current;
        }

        private void OnDied()
        {
            sounds.Play(Sound.BossDefeated);

            // Its blobs go with it, so the player can't die after winning.
            foreach (PaintBlob blob in blobs)
            {
                if (blob != null)
                {
                    blob.Vanish();
                }
            }
            gameObject.SetActive(false);
        }
    }
}
