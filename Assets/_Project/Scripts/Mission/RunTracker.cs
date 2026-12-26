using UnityEngine;

namespace VaultSignal
{
    /// <summary>Süreyi, alarmları ve bulunan verileri sayar. Sonuç ekranı ve derece bunları kullanır.</summary>
    public class RunTracker : MonoBehaviour
    {
        private bool isPlaying;

        private void OnEnable()
        {
            GameEvents.StateChanged += HandleStateChanged;
            GameEvents.AlertLevelChanged += HandleAlertLevelChanged;
            GameEvents.IntelCollected += HandleIntelCollected;
        }

        private void OnDisable()
        {
            GameEvents.StateChanged -= HandleStateChanged;
            GameEvents.AlertLevelChanged -= HandleAlertLevelChanged;
            GameEvents.IntelCollected -= HandleIntelCollected;
        }

        private void Update()
        {
            if (isPlaying) GameSession.Stats.time += Time.deltaTime;
        }

        private void HandleStateChanged(GameState state) => isPlaying = state == GameState.Playing;

        private void HandleAlertLevelChanged(AlertLevel level)
        {
            if (level == AlertLevel.Hostile) GameSession.Stats.alerts++;
        }

        private void HandleIntelCollected()
        {
            GameSession.Stats.intel++;
            GameEvents.RaiseMessage("Gizli veri ele geçirildi");
        }
    }
}
