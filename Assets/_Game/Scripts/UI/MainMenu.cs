using System.Collections;
using PainterJourney.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PainterJourney.UI
{
    /// <summary>
    /// The main menu's two actions, hooked to the Start and Quit buttons' OnClick in the
    /// Inspector. Start loads a fresh Room01. Quit closes the build, and in the Editor it
    /// stops Play Mode so it can be tested. Both ignore presses for a short time after the menu
    /// opens (MenuConfig.startDelay), so a quick double Enter or double click on the Ending
    /// stops here. The EventSystem in the scene handles the selection, the keyboard and the mouse.
    /// </summary>
    public class MainMenu : MonoBehaviour
    {
        // The first room (next in the build list after MainMenu). Not a tuning value.
        private const string FirstRoom = "Room01";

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

        public void StartGame()
        {
            // A press right after the menu opened, or a second one before the scene changes,
            // does nothing.
            if (!isReady || isLeaving)
            {
                return;
            }

            isLeaving = true;
            sounds.Play(Sound.ButtonPress);
            SceneManager.LoadScene(FirstRoom);
        }

        public void QuitGame()
        {
            // The same as Start: the Ending's Main Menu button is where Quit opens.
            if (!isReady || isLeaving)
            {
                return;
            }

            isLeaving = true;
            sounds.Play(Sound.ButtonPress);
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
