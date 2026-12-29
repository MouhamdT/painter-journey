using UnityEngine;

namespace PainterJourney.UI
{
    /// <summary>
    /// All numbers for the main menu and the credits screen. One asset lives in Assets/_Game/Config/MenuConfig.asset.
    /// </summary>
    [CreateAssetMenu(fileName = "MenuConfig", menuName = "Painter Journey/Menu Config")]
    public class MenuConfig : ScriptableObject
    {
        [Tooltip("Seconds after the menu or the credits screen opens during which its buttons ignore presses, so the second half of a quick double Enter or double click does nothing.")]
        [Min(0f)]
        public float startDelay = 0.3f;
    }
}
