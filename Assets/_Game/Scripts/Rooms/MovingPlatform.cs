using UnityEngine;

namespace PainterJourney.Rooms
{
    /// <summary>
    /// A platform that moves back and forth between the place it has in the scene and a second
    /// one, and stands still for a moment at each end. It is a kinematic body moved by its
    /// velocity, so whoever stands on it can read how fast it goes. The speed and the wait come
    /// from RoomConfig.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class MovingPlatform : MonoBehaviour
    {
        // The wait counts down in physics steps, and the sum of the steps is a little off,
        // which would add a whole extra step. Not a tuning value.
        private const float TimerTolerance = 0.0001f;

        [SerializeField] private RoomConfig config;
        [Tooltip("From its place in the scene to the other end. Part of the room's layout, like the position itself.")]
        [SerializeField] private Vector2 travel;

        private Rigidbody2D rb;
        private Vector2 target;
        private Vector2 otherEnd;
        private float waitTimeLeft;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            otherEnd = rb.position;
            target = rb.position + travel;
            waitTimeLeft = config.platformWait;
        }

        private void FixedUpdate()
        {
            if (rb.position == target)
            {
                (target, otherEnd) = (otherEnd, target);
                waitTimeLeft = config.platformWait;
            }

            if (waitTimeLeft > TimerTolerance)
            {
                waitTimeLeft -= Time.fixedDeltaTime;
                rb.linearVelocity = Vector2.zero;
                return;
            }

            // The last step is shorter, so it stops exactly at the end.
            Vector2 next = Vector2.MoveTowards(rb.position, target, config.platformSpeed * Time.fixedDeltaTime);
            rb.linearVelocity = (next - rb.position) / Time.fixedDeltaTime;
        }
    }
}
