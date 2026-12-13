using UnityEngine;

namespace PainterJourney.UI
{
    /// <summary>
    /// All numbers for the main menu. One asset lives in Assets/_Game/Config/MenuConfig.asset.
    /// </summary>
    [CreateAssetMenu(fileName = "MenuConfig", menuName = "Painter Journey/Menu Config")]
    public class MenuConfig : ScriptableObject
    {
        [Tooltip("Seconds after the menu opens during which Start ignores presses, so a quick double Enter on the Ending doesn't start the game.")]
        [Min(0f)]
        public float startDelay = 0.3f;
    }
}
