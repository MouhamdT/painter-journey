using System.Collections;
using PainterJourney.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PainterJourney.UI
{
    /// <summary>
    /// The credits screen's one action, hooked to the Back button's OnClick in the Inspector: it
    /// loads the main menu. Like the menu, it ignores presses for a short time after it opens
    /// (MenuConfig.startDelay), so a quick double Enter on the menu's Credits button stops here.
    /// The text is in the scene and comes from Docs/AssetLog.md.
    /// </summary>
    public class CreditsScreen : MonoBehaviour
    {
        // The first scene in the build list. Not a tuning value.
        private const string MenuScene = "MainMenu";

        [SerializeField] private MenuConfig config;
        [SerializeField] private SoundConfig sounds;

        private bool isReady;
        private bool isLeaving;

        private IEnumerator Start()
        {
            // Count from the second frame: the first one includes the time the scene took to load.
            yield return null;
            yield return new WaitForSeconds(config.startDelay);
            isReady = true;
        }

        public void Back()
        {
            // A press right after the screen opened, or a second one before the scene changes,
            // does nothing.
            if (!isReady || isLeaving)
            {
                return;
            }

            isLeaving = true;
            sounds.Play(Sound.ButtonPress);
            SceneManager.LoadScene(MenuScene);
        }
    }
}
