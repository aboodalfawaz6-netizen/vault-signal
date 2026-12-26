using System.Collections;
using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Final: son çekirdek alınınca tesis kilitlenmeye başlar. Bütün muhafızlara oyuncunun yeri bildirilir
    /// ve geri sayım başlar. Süre bitmeden tahliye noktasına ulaşılmazsa görev kaybedilir.
    /// </summary>
    public class LockdownDirector : MonoBehaviour
    {
        [Tooltip("Muhafızlara oyuncunun yerinin kaç saniyede bir bildirileceği.")]
        [SerializeField, Min(1f)] private float broadcastInterval = 9f;

        private Transform player;
        private bool hasStarted;

        private void Awake() => player = FindFirstObjectByType<PlayerMotor>().transform;
        private void OnEnable() => GameEvents.CoreCountChanged += HandleCoreCountChanged;
        private void OnDisable() => GameEvents.CoreCountChanged -= HandleCoreCountChanged;

        private void HandleCoreCountChanged(int collected, int total)
        {
            if (hasStarted || collected < total) return;
            hasStarted = true;
            GameEvents.RaiseLockdownStarted();
            GameEvents.RaiseSound(SoundId.Siren);
            StartCoroutine(Countdown());
            StartCoroutine(BroadcastPlayerPosition());
        }

        private IEnumerator Countdown()
        {
            for (float left = GameSession.Difficulty.EscapeTime; left > 0f; left -= Time.deltaTime)
            {
                GameEvents.RaiseLockdownTimeChanged(left);
                yield return null;
            }
            GameEvents.RaiseLockdownTimeChanged(0f);
            GameEvents.RaiseMissionFailed("Tesis kilitlendi");
        }

        private IEnumerator BroadcastPlayerPosition()
        {
            while (true)
            {
                // Her seferinde yeniden aranır, çünkü arada ölen düşmanlar olabilir. 9 saniyede bir ucuzdur.
                foreach (EnemyAwareness enemy in FindObjectsByType<EnemyAwareness>(FindObjectsSortMode.None))
                {
                    enemy.ReceiveAlert(player.position);
                }
                yield return new WaitForSeconds(broadcastInterval);
            }
        }
    }
}
