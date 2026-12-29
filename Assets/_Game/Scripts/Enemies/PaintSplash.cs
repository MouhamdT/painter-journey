using PainterJourney.Rooms;
using UnityEngine;

namespace PainterJourney.Enemies
{
    /// <summary>
    /// The mark that a paint blob leaves for a moment where it hits the room. Only a picture: it has
    /// no hit box and hurts nobody. The time comes from RoomConfig.
    /// </summary>
    public class PaintSplash : MonoBehaviour
    {
        [SerializeField] private RoomConfig config;

        private void Start()
        {
            Destroy(gameObject, config.splashTime);
        }
    }
}
