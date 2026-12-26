using System.Collections;
using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Time.timeScale değerini değiştiren TEK sınıf.
    /// Pause ve hitstop aynı değeri kullanır; iki ayrı sınıf yazsaydı birbirlerini ezerlerdi.
    /// </summary>
    public class TimeController : MonoBehaviour
    {
        [SerializeField] private FeedbackSettingsSO feedback;

        private bool frozenByState;   // Pause, Victory veya GameOver
        private bool frozenByHitstop; // Vuruş anındaki kısa donma
        private bool isEnding;        // Oyun bitti: zaman yavaşlayarak durur

        private void OnEnable()
        {
            GameEvents.StateChanged += HandleStateChanged;
            GameEvents.HitLanded += HandleHitLanded;
        }

        private void OnDisable()
        {
            GameEvents.StateChanged -= HandleStateChanged;
            GameEvents.HitLanded -= HandleHitLanded;

            // timeScale sahneler arasında korunur; donmuş bir değer sonraki sahneye taşınmasın.
            Time.timeScale = 1f;
        }

        private void HandleStateChanged(GameState state)
        {
            isEnding = state == GameState.Victory || state == GameState.GameOver;
            frozenByState = state == GameState.Paused;
            ApplyTimeScale();
            if (isEnding) StartCoroutine(SlowDownRoutine());
        }

        private void HandleHitLanded()
        {
            if (frozenByHitstop) return; // Üst üste vuruşlar donmayı uzatmasın.
            StartCoroutine(HitstopRoutine());
        }

        private IEnumerator HitstopRoutine()
        {
            frozenByHitstop = true;
            ApplyTimeScale();

            // Realtime şart: timeScale 0 iken normal WaitForSeconds hiç bitmez.
            yield return new WaitForSecondsRealtime(feedback.HitstopDuration);

            frozenByHitstop = false;
            ApplyTimeScale();
        }

        // Sinematik bitiş: zaman ağır çekimden başlayıp gerçek süreyle yavaşça durur.
        private IEnumerator SlowDownRoutine()
        {
            for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / feedback.EndingDuration)
            {
                Time.timeScale = Mathf.Lerp(feedback.EndingTimeScale, 0f, t);
                yield return null;
            }
            Time.timeScale = 0f;
        }

        // Zaman, ancak iki sebep de yoksa akar.
        private void ApplyTimeScale()
        {
            if (isEnding) return; // Bitiş sahnesinde değeri SlowDownRoutine yönetir.
            Time.timeScale = frozenByState || frozenByHitstop ? 0f : 1f;
        }
    }
}
