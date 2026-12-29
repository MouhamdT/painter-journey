using PainterJourney.Core;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PainterJourney.UI
{
    /// <summary>
    /// Makes a menu button follow the selection. Hovering the button with the mouse selects
    /// it, so only one button is yellow at a time (the Button swaps its picture for the
    /// selected state). The label is near black while the button is selected and cream
    /// otherwise, because the Button only changes its own picture.
    /// Each new selection makes a sound, but not the one that the menu makes by itself when it opens.
    /// </summary>
    [RequireComponent(typeof(Selectable))]
    public class MenuButton : MonoBehaviour, IPointerEnterHandler, ISelectHandler, IDeselectHandler
    {
        // Cream and near black from the palette in Docs/ArtStyle.md. Not tuning values.
        private static readonly Color NormalTextColor = new Color32(0xF0, 0xDF, 0xB8, 0xFF);
        private static readonly Color SelectedTextColor = new Color32(0x1B, 0x1A, 0x1F, 0xFF);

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
