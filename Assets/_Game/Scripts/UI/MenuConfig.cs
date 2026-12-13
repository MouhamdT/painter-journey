using UnityEngine;

namespace PainterJourney.UI
{
    /// <summary>
    /// All numbers for the main menu. One asset lives in Assets/_Game/Config/MenuConfig.asset.
    /// </summary>
    [CreateAssetMenu(fileName = "MenuConfig", menuName = "Painter Journey/Menu Config")]
    public class MenuConfig : ScriptableObject
    {
        [Tooltip("Seconds after the menu opens during which Start and Quit ignore presses, so a quick double Enter or double click on the Ending doesn't start or close the game.")]
        [Min(0f)]
        public float startDelay = 0.3f;
    }
}
