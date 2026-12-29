using PainterJourney.Core;
using UnityEngine;

namespace PainterJourney.Rooms
{
    /// <summary>
    /// Gives a painting its colour back while an enemy loses HP: grey at full HP, half coloured at
    /// half HP, full colour at 0 HP. The painting's material mixes its grey and its coloured
    /// picture, and this tells it how much. It only listens to Health and has no numbers of its own.
    /// </summary>
    public class ColorReturn : MonoBehaviour
    {
        private static readonly int Returned = Shader.PropertyToID("_Returned");

        [Tooltip("The enemy that took the colour.")]
        [SerializeField] private Health enemy;
        [Tooltip("The painting. Its material uses the shader Sprite Color Return.")]
        [SerializeField] private SpriteRenderer painting;

        private MaterialPropertyBlock block;

        private void Awake()
        {
            block = new MaterialPropertyBlock();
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
            // A property block changes only this painting in this scene, never the material file.
            painting.GetPropertyBlock(block);
            block.SetFloat(Returned, max > 0 ? 1f - (float)current / max : 0f);
            painting.SetPropertyBlock(block);
        }
    }
}
