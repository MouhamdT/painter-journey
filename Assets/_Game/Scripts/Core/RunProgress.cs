using UnityEngine;

namespace PainterJourney.Core
{
    /// <summary>
    /// How far the player is in this run: the number of the last cleared room, which is also how
    /// many parts of the painting are done. The door sets it, and the painting and the Ending read
    /// it. It lives only in memory, so closing the game forgets it.
    /// </summary>
    public static class RunProgress
    {
        /// <summary>0 until a room is cleared, for example when a screen is opened on its own in the Editor.</summary>
        public static int PartsPainted { get; private set; }

        public static void RoomCleared(int roomNumber)
        {
            PartsPainted = roomNumber;
        }

        // This project starts Play Mode without a domain reload, so the number of the last run
        // would still be here.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetForNewSession()
        {
            PartsPainted = 0;
        }
    }
}
