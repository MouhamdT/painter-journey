using System.Collections.Generic;
using PainterJourney.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PainterJourney.UI
{
    /// <summary>
    /// Shows HP as a row of pips, one per maximum HP. A full pip is a blue paint drop and a lost
    /// one an empty outline; the right-most full pip empties first. Listens to Health.Changed, so the
    /// game code never knows about the HUD. Pip size and spacing come from the pip template
    /// and the layout group in the scene.
    /// </summary>
    public class HealthHud : MonoBehaviour
    {
        [SerializeField] private Health health;
        [Tooltip("An inactive pip inside the layout group. It is copied once per maximum HP.")]
        [SerializeField] private Image pipTemplate;
        [SerializeField] private Sprite fullPip;
        [SerializeField] private Sprite emptyPip;

        private readonly List<Image> pips = new List<Image>();

        private void OnEnable()
        {
            health.Changed += Refresh;

            // Draw what Health holds now. If its owner hasn't initialized it yet, the
            // Changed event from Initialize draws the pips instead, still before the first frame.
            Refresh(health.Current, health.Max);
        }

        private void OnDisable()
        {
            health.Changed -= Refresh;
        }

        private void Refresh(int current, int max)
        {
            while (pips.Count < max)
            {
                Image pip = Instantiate(pipTemplate, pipTemplate.transform.parent);
                pip.name = "Pip" + (pips.Count + 1);
                pip.gameObject.SetActive(true);
                pips.Add(pip);
            }

            while (pips.Count > max)
            {
                int last = pips.Count - 1;
                Destroy(pips[last].gameObject);
                pips.RemoveAt(last);
            }

            for (int i = 0; i < pips.Count; i++)
            {
                pips[i].sprite = i < current ? fullPip : emptyPip;
            }
        }
    }
}
