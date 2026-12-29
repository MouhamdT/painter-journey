using PainterJourney.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PainterJourney.Player
{
    /// <summary>
    /// Runs left and right and jumps. Instant start and stop, full air control,
    /// a jump that can be cut short by releasing W, and no sticking to walls.
    /// A moving platform carries it along, and its speed stays with the player until it lands.
    /// Listens to its Health: a short flash on a hit, and at 0 HP it loses its color,
    /// freezes in place and ignores input. Falling out of the room costs HP and puts it back
    /// at the start. Its picture, the child Art, turns with it
    /// and bobs while it runs on the ground, with a footstep at each bob. All numbers come from
    /// PlayerConfig, and the sounds from SoundConfig.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Health))]
    public class PlayerController : MonoBehaviour
    {
        // A contact counts as ground when its normal points mostly up,
        // and as a wall when it points mostly sideways. Not tuning values.
        private const float GroundNormalMinY = 0.7f;
        private const float WallNormalMinX = 0.7f;
        private const float InputDeadZone = 0.01f;

        // Rising faster than this, it has left the ground, even while Unity still reports the old
        // contact for one physics step. Not a tuning value.
        private const float RisingSpeed = 0.01f;

        // Orange-red from the palette in ArtStyle.md. Not a tuning value.
        private static readonly Color HitColor = new Color32(0xE0, 0x60, 0x3A, 0xFF);

        [SerializeField] private PlayerConfig config;
        [SerializeField] private InputActionReference moveAction;
        [SerializeField] private InputActionReference jumpAction;
        [Tooltip("The picture, on the child Art.")]
        [SerializeField] private CharacterArt art;
        [Tooltip("The picture without color, shown at 0 HP.")]
        [SerializeField] private Sprite deadPicture;
        [SerializeField] private SoundConfig sounds;

        private readonly ContactPoint2D[] contacts = new ContactPoint2D[16];

        private Rigidbody2D rb;
        private Health health;
        private int lastHealth;
        private bool isDead;
        private Vector2 startPosition;
        private int facing = 1;
        private bool canCutJump;
        private bool jumpedSincePhysicsStep;
        private float platformSpeed;
        private bool hasStood;
        private float airTime;
        private float runTime;
        private bool isFalling;

        /// <summary>The side the player faces: 1 = right, -1 = left.</summary>
        public int Facing => facing;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = config.gravityScale;
            startPosition = rb.position;
            SetFacing(1);

            health = GetComponent<Health>();
            health.Initialize(config.maxHealth);
            lastHealth = health.Current;
        }

        private void OnEnable()
        {
            // InputSystem_Actions is the project-wide actions asset, so other scripts share
            // these actions. Enabling is safe to repeat; they are not disabled here.
            moveAction.action.Enable();
            jumpAction.action.Enable();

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
            // The physics step that follows refreshes the contacts.
            jumpedSincePhysicsStep = false;
        }

        private void Update()
        {
            // Dead: frozen and grey until the room reloads. All input is ignored.
            if (isDead)
            {
                return;
            }

            if (transform.position.y < config.fallResetY)
            {
                // Back at the start first, so a fall that kills shows the dead player there.
                ResetToStart();
                isFalling = true;
                health.TakeDamage(config.fallDamage);
                isFalling = false;
                return;
            }

            ReadContacts(out bool grounded, out bool wallLeft, out bool wallRight, out float groundSpeed);

            // In the air it keeps the speed of the platform it left. Normal ground sets it to 0.
            if (grounded)
            {
                platformSpeed = groundSpeed;
            }
            ListenForLanding(grounded);

            int direction = ReadMoveDirection();
            if (direction != 0)
            {
                SetFacing(direction);
            }

            Vector2 velocity = rb.linearVelocity;

            // Instant start and stop, the same on the ground and in the air.
            velocity.x = direction * config.moveSpeed + platformSpeed;

            // Pushing into a wall: stand still against it instead of pressing into it.
            if ((velocity.x > 0f && wallRight) || (velocity.x < 0f && wallLeft))
            {
                velocity.x = 0f;
            }

            // Every jump needs a fresh press, and only from the ground.
            if (jumpAction.action.WasPressedThisFrame() && grounded && !jumpedSincePhysicsStep)
            {
                velocity.y = JumpTakeOffSpeed();
                canCutJump = true;
                jumpedSincePhysicsStep = true;
                sounds.Play(Sound.Jump);
            }

            // Releasing W while rising cuts the upward speed once.
            if (canCutJump && velocity.y <= 0f)
            {
                canCutJump = false;
            }
            if (canCutJump && jumpAction.action.WasReleasedThisFrame())
            {
                velocity.y *= config.jumpCutMultiplier;
                canCutJump = false;
            }

            rb.linearVelocity = velocity;

            // Against a wall and in the air the picture stands still.
            bool isRunning = grounded && velocity.y <= RisingSpeed && direction != 0 && velocity.x != 0f;
            art.Walk(isRunning, config.bobPixels, config.bobsPerSecond);
            MakeFootsteps(isRunning);
        }

        private void OnHealthChanged(int current, int max)
        {
            // Only a hit that leaves the player alive flashes and hurts. Heals and the killing hit don't.
            if (current < lastHealth && current > 0)
            {
                // A hit during the flash restarts it, so the color lasts until after the last hit.
                art.Flash(HitColor, config.hitFlashDuration);
                sounds.Play(isFalling ? Sound.Fall : Sound.Hurt);
            }
            lastHealth = current;
        }

        private void OnDied()
        {
            isDead = true;
            art.ShowStill(deadPicture);
            sounds.Play(Sound.JingleLose);

            // Stop in place, also in mid-air: no falling, no sliding.
            rb.linearVelocity = Vector2.zero;
            rb.constraints = RigidbodyConstraints2D.FreezeAll;
        }

        /// <summary>Counts the time in the air. A moment without contact, such as on a moving platform, isn't a landing.</summary>
        private void ListenForLanding(bool grounded)
        {
            if (grounded)
            {
                if (airTime >= sounds.landMinAirTime)
                {
                    sounds.Play(Sound.Land);
                }
                airTime = 0f;
                hasStood = true;
            }
            else if (hasStood)
            {
                // Not before it has stood once: at the start of a room there is no contact yet.
                airTime += Time.deltaTime;
            }
        }

        /// <summary>One footstep each time a bob of the picture is back on the ground.</summary>
        private void MakeFootsteps(bool isRunning)
        {
            int stepsBefore = Mathf.FloorToInt(runTime * config.bobsPerSecond);
            runTime = isRunning ? runTime + Time.deltaTime : 0f;
            if (Mathf.FloorToInt(runTime * config.bobsPerSecond) > stepsBefore)
            {
                sounds.Play(Sound.Footstep);
            }
        }

        private float JumpTakeOffSpeed()
        {
            // √(2 × g × jumpHeight) is exact for continuous motion. Physics runs in steps of
            // fixedDeltaTime and applies gravity before it moves the body, which loses about
            // half a step of rise (3.36 instead of 3.5 units). The g·dt/2 terms put that back,
            // so the feet really rise jumpHeight.
            float gravity = Mathf.Abs(Physics2D.gravity.y) * config.gravityScale;
            float halfStep = 0.5f * gravity * Time.fixedDeltaTime;
            return halfStep + Mathf.Sqrt(halfStep * halfStep + 2f * gravity * config.jumpHeight);
        }

        private int ReadMoveDirection()
        {
            // Only the x of Move matters, and any push counts as full speed.
            float x = moveAction.action.ReadValue<Vector2>().x;
            if (x > InputDeadZone)
            {
                return 1;
            }
            if (x < -InputDeadZone)
            {
                return -1;
            }
            return 0;
        }

        private void ReadContacts(out bool grounded, out bool wallLeft, out bool wallRight, out float groundSpeed)
        {
            groundSpeed = 0f;
            grounded = false;
            wallLeft = false;
            wallRight = false;

            int count = rb.GetContacts(contacts);
            for (int i = 0; i < count; i++)
            {
                Vector2 normal = contacts[i].normal;
                if (normal.y >= GroundNormalMinY)
                {
                    grounded = true;

                    // Normal ground has no Rigidbody2D. A moving platform does.
                    Rigidbody2D ground = contacts[i].rigidbody;
                    if (ground != null)
                    {
                        groundSpeed = ground.linearVelocity.x;
                    }
                }
                else if (normal.x >= WallNormalMinX)
                {
                    wallLeft = true;
                }
                else if (normal.x <= -WallNormalMinX)
                {
                    wallRight = true;
                }
            }
        }

        private void SetFacing(int direction)
        {
            facing = direction;
            art.SetFacing(facing);
        }

        private void ResetToStart()
        {
            rb.position = startPosition;
            transform.position = startPosition;
            rb.linearVelocity = Vector2.zero;
            canCutJump = false;
            platformSpeed = 0f;
            hasStood = false;
            airTime = 0f;
            SetFacing(1);
        }
    }
}
