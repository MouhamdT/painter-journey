using System;
using System.Collections;
using System.Collections.Generic;
using PainterJourney.Core;
using UnityEngine;

namespace PainterJourney.Rooms
{
    /// <summary>
    /// The room is clear when every enemy in its list has died, in any order. Then it opens the
    /// door doorOpenDelay seconds later, once. It also tells how many enemies are dead after each
    /// death. Give it the enemies' Health, the door and the
    /// RoomConfig in the Inspector. The room reload brings everything back with the door closed.
    /// </summary>
    public class RoomClear : MonoBehaviour
    {
        /// <summary>Raised when an enemy dies, with the number of dead enemies and of all enemies.</summary>
        public event Action<int, int> EnemyDied;

        [Tooltip("Every enemy that must die before the door opens.")]
        [SerializeField] private List<Health> enemies = new List<Health>();
        [SerializeField] private Door door;
        [SerializeField] private RoomConfig config;

        private bool cleared;

        private void OnEnable()
        {
            foreach (Health enemy in enemies)
            {
                enemy.Died += OnEnemyDied;
            }
        }

        private void OnDisable()
        {
            foreach (Health enemy in enemies)
            {
                enemy.Died -= OnEnemyDied;
            }
        }

        private void OnEnemyDied()
        {
            int dead = CountDead();
            EnemyDied?.Invoke(dead, enemies.Count);

            // Two enemies dying in the same frame both land here: the door still opens only once.
            if (cleared || dead < enemies.Count)
            {
                return;
            }

            cleared = true;
            StartCoroutine(OpenDoorAfterDelay());
        }

        private int CountDead()
        {
            int dead = 0;
            foreach (Health enemy in enemies)
            {
                if (enemy.IsDead)
                {
                    dead++;
                }
            }
            return dead;
        }

        private IEnumerator OpenDoorAfterDelay()
        {
            yield return new WaitForSeconds(config.doorOpenDelay);
            door.Open();
        }
    }
}
