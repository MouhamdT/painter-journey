using System.Collections;
using PainterJourney.Core;
using PainterJourney.Rooms;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace PainterJourney.UI
{
    /// <summary>
    /// Runs the painting reveal. After wipeDelay seconds a SpriteMask grows down from the top
    /// edge of the revealed panel over wipeDuration seconds, at an even speed. The coloured art
    /// is "Visible Inside Mask", so only the mask is scaled and the art is never stretched.
    /// When the wipe ends, the part text and the prompt appear, and from then on a new press of
    /// the Continue action (Space) loads the next room, or the Ending after the last one.
    /// The part is the number of the room that was just cleared. All numbers come from PaintingConfig.
    /// </summary>
    public class PaintingReveal : MonoBehaviour
    {
        // The scene that follows the last room's painting. Not a tuning value.
        private const string LastScene = "Ending";

        [SerializeField] private PaintingConfig config;
        [Tooltip("Knows which room comes next.")]
        [SerializeField] private RoomConfig roomConfig;
        [SerializeField] private InputActionReference continueAction;
        [Tooltip("The coloured art of each part, left to right, over its grey panel. A part without art yet stays grey.")]
        [SerializeField] private GameObject[] partArt;
        [Tooltip("Pivot at the panel's top edge. Its y scale in the scene is the panel's full height; the wipe grows it from 0 to that.")]
        [SerializeField] private Transform wipePivot;
        [SerializeField] private TMP_Text partText;
        [SerializeField] private TMP_Text promptText;
        [SerializeField] private SoundConfig sounds;

        private int part;
        private float fullHeight;
        private bool promptVisible;
        private int promptFrame;
        private bool isLeaving;

        private void Awake()
        {
            part = config.PartToShow(RunProgress.PartsPainted);
            ShowArt();

            // Start with nothing uncovered and no text.
            fullHeight = wipePivot.localScale.y;
            SetWipe(0f);

            partText.text = $"Part {part} of {config.totalParts}";
            partText.gameObject.SetActive(false);
            promptText.gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            // InputSystem_Actions is the project-wide actions asset. Enabling is safe to repeat.
            continueAction.action.Enable();
        }

        private IEnumerator Start()
        {
            yield return new WaitForSeconds(config.wipeDelay);

            sounds.Play(Sound.PaintingWipe);
            float elapsed = 0f;
            while (elapsed < config.wipeDuration)
            {
                SetWipe(elapsed / config.wipeDuration);
                yield return null;
                elapsed += Time.deltaTime;
            }

            SetWipe(1f);
            partText.gameObject.SetActive(true);
            promptText.gameObject.SetActive(true);
            promptVisible = true;
            promptFrame = Time.frameCount;
        }

        private void Update()
        {
            // Only a press that starts after the prompt appeared counts: a press during the
            // wipe, or a key held since before the prompt, does nothing.
            if (!promptVisible || isLeaving || Time.frameCount <= promptFrame)
            {
                return;
            }

            if (continueAction.action.WasPressedThisFrame())
            {
                isLeaving = true;
                sounds.Play(Sound.Continue);
                SceneManager.LoadScene(roomConfig.SceneAfter(part) ?? LastScene);
            }
        }

        /// <summary>Earlier parts show in full, the new one only inside the wipe, and later ones stay grey.</summary>
        private void ShowArt()
        {
            int newest = Mathf.Clamp(part, 1, partArt.Length) - 1;
            for (int i = 0; i < partArt.Length; i++)
            {
                partArt[i].SetActive(i <= newest);
                foreach (SpriteRenderer piece in partArt[i].GetComponentsInChildren<SpriteRenderer>(true))
                {
                    piece.maskInteraction = i == newest ? SpriteMaskInteraction.VisibleInsideMask : SpriteMaskInteraction.None;
                }
            }

            Vector3 wipePosition = wipePivot.position;
            wipePosition.x = partArt[newest].transform.position.x;
            wipePivot.position = wipePosition;
        }

        private void SetWipe(float progress)
        {
            Vector3 scale = wipePivot.localScale;
            scale.y = fullHeight * Mathf.Clamp01(progress);
            wipePivot.localScale = scale;
        }
    }
}
