using System.Collections.Generic;
using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Tüm düşmanların tehlike düzeyini izler ve en yükseğini duyurur.
    /// HUD tek tek düşmanlara değil, bu özete bakar.
    /// </summary>
    public class AlertTracker : MonoBehaviour
    {
        private readonly Dictionary<EnemyBrain, AlertLevel> levels = new Dictionary<EnemyBrain, AlertLevel>();
        private AlertLevel highest = AlertLevel.Calm;

        private void OnEnable() => GameEvents.EnemyAlertChanged += HandleEnemyAlertChanged;
        private void OnDisable() => GameEvents.EnemyAlertChanged -= HandleEnemyAlertChanged;

        private void HandleEnemyAlertChanged(EnemyBrain enemy, AlertLevel level)
        {
            levels[enemy] = level;

            AlertLevel newHighest = AlertLevel.Calm;
            foreach (AlertLevel value in levels.Values)
            {
                if (value > newHighest) newHighest = value; // Enum sırası: Calm < Suspicious < Hostile
            }

            if (newHighest == highest) return;

            highest = newHighest;
            GameEvents.RaiseAlertLevelChanged(highest);
            if (highest == AlertLevel.Hostile) GameEvents.RaiseSound(SoundId.Spotted);
        }
    }
}
