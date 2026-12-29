using System.Collections;
using PainterJourney.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PainterJourney.UI
{
    /// <summary>
    /// The main menu's three actions, hooked to the Start, Credits and Quit buttons' OnClick in the
    /// Inspector. Start loads a fresh Room01, and Credits the credits screen. Quit closes the build,
    /// and in the Editor it stops Play Mode so it can be tested. All three ignore presses for a short time after the menu
    /// opens (MenuConfig.startDelay), so a quick double Enter or double click on the Ending
    /// stops here. The EventSystem in the scene handles the selection, the keyboard and the mouse.
    /// </summary>
    public class MainMenu : MonoBehaviour
    {
        // The first room (next in the build list after MainMenu). Not a tuning value.
        private const string FirstRoom = "Room01";

        // The last scene in the build list. Not a tuning value.
        private const string CreditsScene = "Credits";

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
            Leave(FirstRoom);
        }

        public void OpenCredits()
        {
            Leave(CreditsScene);
        }

        private void Leave(string scene)
        {
            // A press right after the menu opened, or a second one before the scene changes,
            // does nothing.
            if (!isReady || isLeaving)
            {
                return;
            }

            isLeaving = true;
            sounds.Play(Sound.ButtonPress);
            SceneManager.LoadScene(scene);
        }

        public void QuitGame()
        {
            // The same as Start: the top edge of the credits' Back button is where Quit opens.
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
