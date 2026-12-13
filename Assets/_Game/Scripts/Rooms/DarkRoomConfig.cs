using UnityEngine;

namespace PainterJourney.Rooms
{
    /// <summary>
    /// All numbers for the dark room and the painter's light in it. One asset lives in
    /// Assets/_Game/Config/DarkRoomConfig.asset.
    /// </summary>
    [CreateAssetMenu(fileName = "DarkRoomConfig", menuName = "Painter Journey/Dark Room Config")]
    public class DarkRoomConfig : ScriptableObject
    {
        [Tooltip("Brightness of the room outside the painter's light. 1 is a normal room.")]
        [Range(0f, 1f)]
        public float darkness = 0.01f;

        [Tooltip("Radius of the painter's light at the start, in units.")]
        [Min(0f)]
        public float lightRadius = 6f;

        [Tooltip("Up to this distance the painter's light has full brightness. Then it fades to nothing at its radius.")]
        [Min(0f)]
        public float fullLightRadius = 2.5f;

        [Tooltip("How much the radius grows when an enemy dies.")]
        [Min(0f)]
        public float lightPerEnemy = 2f;

        [Tooltip("Seconds every change of the light takes.")]
        [Min(0f)]
        public float lightChangeTime = 0.5f;
    }
}
