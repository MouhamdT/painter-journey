using UnityEngine;

namespace PainterJourney.UI
{
    /// <summary>
    /// All numbers for the painting: how many parts there are, and the
    /// timing of the brush wipe. One asset lives in Assets/_Game/Config/PaintingConfig.asset.
    /// </summary>
    [CreateAssetMenu(fileName = "PaintingConfig", menuName = "Painter Journey/Painting Config")]
    public class PaintingConfig : ScriptableObject
    {
        [Tooltip("The part to show when no room was cleared, so when a screen is opened on its own in the Editor (1 = leftmost).")]
        [Min(1)]
        public int revealedPart = 1;

        [Tooltip("Number of panels in the painting (4 rooms plus the boss).")]
        [Min(1)]
        public int totalParts = 5;

        [Tooltip("Seconds from the scene starting to the brush wipe starting.")]
        [Min(0f)]
        public float wipeDelay = 0.5f;

        [Tooltip("Seconds the wipe takes to cover the panel from top to bottom.")]
        [Min(0.01f)]
        public float wipeDuration = 1.5f;

        /// <summary>The last cleared room's part, or revealedPart when no room was cleared.</summary>
        public int PartToShow(int partsPainted)
        {
            return partsPainted > 0 ? partsPainted : revealedPart;
        }
    }
}
