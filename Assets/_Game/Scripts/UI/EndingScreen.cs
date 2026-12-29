using PainterJourney.Core;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PainterJourney.UI
{
    /// <summary>
    /// The Ending's text and its two actions. On opening it writes "N of M parts painted" from
    /// RunProgress and PaintingConfig, and shows the art of those parts. When every part is painted,
    /// the title says that the painting is finished, the frame is golden and the win jingle plays. MainMenu and QuitGame are
    /// hooked to the buttons' OnClick in the Inspector,
    /// and the EventSystem in the scene handles the selection, the keyboard and the mouse, as on
    /// the main menu.
    /// </summary>
    public class EndingScreen : MonoBehaviour
    {
        // The first scene in the build list. Not a tuning value.
        private const string MenuScene = "MainMenu";

        // The title after the whole game. The scene has the title for an unfinished painting.
        private const string FinishedTitle = "The painting is finished";

        [SerializeField] private PaintingConfig config;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text progressText;
        [Tooltip("The coloured art of each part, left to right. Only the painted parts show.")]
        [SerializeField] private GameObject[] partArt;
        [SerializeField] private SpriteRenderer frame;
        [Tooltip("The golden frame. It replaces the grey one when every part is painted.")]
        [SerializeField] private Sprite finishedFrame;
        [SerializeField] private SoundConfig sounds;

        private bool isFinished;
        private bool isLeaving;

        private void Awake()
        {
            int painted = config.PartToShow(RunProgress.PartsPainted);
            progressText.text = $"{painted} of {config.totalParts} parts painted";
            isFinished = painted >= config.totalParts;
            if (isFinished)
            {
                titleText.text = FinishedTitle;
                frame.sprite = finishedFrame;
            }

            for (int i = 0; i < partArt.Length; i++)
            {
                partArt[i].SetActive(i < painted);
            }
        }

        private void Start()
        {
            // Not in Awake: the scene's sound player may not be ready there.
            if (isFinished)
            {
                sounds.Play(Sound.JingleWin);
            }
        }

        public void MainMenu()
        {
            // A second press before the scene changes (Enter twice quickly) does nothing.
            if (isLeaving)
            {
                return;
            }

            isLeaving = true;
            sounds.Play(Sound.ButtonPress);
            SceneManager.LoadScene(MenuScene);
        }

        public void QuitGame()
        {
            // The same as the main menu's Quit.
            if (isLeaving)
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
