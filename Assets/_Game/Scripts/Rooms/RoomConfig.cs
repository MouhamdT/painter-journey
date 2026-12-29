using UnityEngine;

namespace PainterJourney.Rooms
{
    /// <summary>
    /// The numbers all rooms share, and the order of the rooms. One asset lives in Assets/_Game/Config/RoomConfig.asset.
    /// </summary>
    [CreateAssetMenu(fileName = "RoomConfig", menuName = "Painter Journey/Room Config")]
    public class RoomConfig : ScriptableObject
    {
        [Tooltip("Seconds from the last enemy dying to the door opening.")]
        [Min(0f)]
        public float doorOpenDelay = 0.5f;

        [Tooltip("Units per second a moving platform travels.")]
        [Min(0f)]
        public float platformSpeed = 3f;

        [Tooltip("Seconds a moving platform stands still at each end.")]
        [Min(0f)]
        public float platformWait = 0.5f;

        [Tooltip("Seconds a paint splash is visible where a blob hit the room.")]
        [Min(0f)]
        public float splashTime = 0.2f;

        [Tooltip("The scene names of the rooms, in the order they are played. Room 1 paints part 1, and so on.")]
        public string[] rooms = { "Room01", "Room02", "Room03", "Room04", "BossRoom" };

        /// <summary>The room's number, starting at 1, or 0 if the scene isn't in the list.</summary>
        public int NumberOf(string sceneName)
        {
            return System.Array.IndexOf(rooms, sceneName) + 1;
        }

        /// <summary>The scene after the room with this number, or null after the last one.</summary>
        public string SceneAfter(int roomNumber)
        {
            return roomNumber < rooms.Length ? rooms[roomNumber] : null;
        }
    }
}
