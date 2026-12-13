using PainterJourney.Core;
using UnityEngine;

namespace PainterJourney.Rooms
{
    /// <summary>
    /// Gives a picture its colour back while an enemy loses HP: grey at full HP, half coloured at
    /// half HP, full colour at 0 HP. The colours in the scene are the full ones, and the grey of
    /// each piece is worked out from them. It only listens to Health and has no numbers of its own.
    /// </summary>
    public class ColorReturn : MonoBehaviour
    {
        [Tooltip("The enemy that took the colour.")]
        [SerializeField] private Health enemy;
        [Tooltip("Parent of the picture. Every sprite below it takes part.")]
        [SerializeField] private Transform picture;

        private SpriteRenderer[] pieces;
        private Color[] colors;

        private void Awake()
        {
            pieces = picture.GetComponentsInChildren<SpriteRenderer>();
            colors = new Color[pieces.Length];
            for (int i = 0; i < pieces.Length; i++)
            {
                colors[i] = pieces[i].color;
            }
        }

        private void OnEnable()
        {
            enemy.Changed += Refresh;

            // Show what Health holds now. If its owner hasn't initialized it yet, the Changed
            // event from Initialize follows, still before the first frame.
            Refresh(enemy.Current, enemy.Max);
        }

        private void OnDisable()
        {
            enemy.Changed -= Refresh;
        }

        private void Refresh(int current, int max)
        {
            float returned = max > 0 ? 1f - (float)current / max : 0f;
            for (int i = 0; i < pieces.Length; i++)
            {
                float grey = colors[i].grayscale;
                pieces[i].color = Color.Lerp(new Color(grey, grey, grey, colors[i].a), colors[i], returned);
            }
        }
    }
}
