using PainterJourney.Core;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PainterJourney.UI
{
    /// <summary>
    /// Makes a menu button follow the selection. Hovering the button with the mouse selects
    /// it, so only one button is yellow at a time (the Button's colour tint shows the yellow
    /// for the selected state). The label is dark while the button is selected and white
    /// otherwise, because the colour tint only changes the background image.
    /// Each new selection makes a sound, but not the one that the menu makes by itself when it opens.
    /// </summary>
    [RequireComponent(typeof(Selectable))]
    public class MenuButton : MonoBehaviour, IPointerEnterHandler, ISelectHandler, IDeselectHandler
    {
        // Placeholder colours from the main menu spec. Not tuning values.
        private static readonly Color NormalTextColor = new Color32(0xFF, 0xFF, 0xFF, 0xFF);
        private static readonly Color SelectedTextColor = new Color32(0x1E, 0x1E, 0x1E, 0xFF);

        // In its first frames a menu selects its first button, or the one under the resting mouse.
        // Not a tuning value.
        private const int OpeningFrames = 3;

        [SerializeField] private TMP_Text label;
        [SerializeField] private SoundConfig sounds;

        private Selectable selectable;
        private int openedFrame;

        private void Awake()
        {
            selectable = GetComponent<Selectable>();
            label.color = NormalTextColor;
            openedFrame = Time.frameCount;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            selectable.Select();
        }

        public void OnSelect(BaseEventData eventData)
        {
            label.color = SelectedTextColor;
            if (Time.frameCount > openedFrame + OpeningFrames)
            {
                sounds.Play(Sound.ButtonMove);
            }
        }

        public void OnDeselect(BaseEventData eventData)
        {
            label.color = NormalTextColor;
        }
    }
}
