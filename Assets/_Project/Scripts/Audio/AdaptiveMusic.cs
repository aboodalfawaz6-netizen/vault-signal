using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Müzik üç katmandan oluşur: sakin, gergin, savaş. Üçü de aynı anda ve aynı tempoda çalar;
    /// alarm düzeyine göre yalnızca ses yükseklikleri değişir. Bu yüzden geçişte ritim hiç bozulmaz.
    /// </summary>
    public class AdaptiveMusic : MonoBehaviour
    {
        private const float StartDelay = 0.1f;

        [SerializeField] private AudioSource calmLayer;
        [SerializeField] private AudioSource tensionLayer;
        [SerializeField] private AudioSource combatLayer;
        [Tooltip("Duraklatınca tiz sesleri keser; müzik duvar arkasından geliyormuş gibi olur.")]
        [SerializeField] private AudioLowPassFilter[] pauseFilters;
        [SerializeField, Range(0f, 1f)] private float volume = 0.55f;
        [SerializeField, Min(0.01f)] private float fadeTime = 1.6f;

        private float tension;
        private float combat;
        private bool isLockdown;
        private bool isOver;

        private void OnEnable()
        {
            GameEvents.AlertLevelChanged += HandleAlertLevelChanged;
            GameEvents.LockdownStarted += HandleLockdownStarted;
            GameEvents.StateChanged += HandleStateChanged;
        }

        private void OnDisable()
        {
            GameEvents.AlertLevelChanged -= HandleAlertLevelChanged;
            GameEvents.LockdownStarted -= HandleLockdownStarted;
            GameEvents.StateChanged -= HandleStateChanged;
        }

        private void Start()
        {
            // Üç katman ses kartının saatine göre tam aynı anda başlar; Play() bunu garanti etmez.
            double startTime = AudioSettings.dspTime + StartDelay;
            calmLayer.PlayScheduled(startTime);
            tensionLayer.PlayScheduled(startTime);
            combatLayer.PlayScheduled(startTime);
        }

        private void HandleAlertLevelChanged(AlertLevel level)
        {
            if (isLockdown) return; // Kaçış müziği sonuna kadar sürer.
            tension = level == AlertLevel.Calm ? 0f : 1f;
            combat = level == AlertLevel.Hostile ? 1f : 0f;
        }

        private void HandleLockdownStarted()
        {
            isLockdown = true;
            tension = 1f;
            combat = 1f;
        }

        private void HandleStateChanged(GameState state)
        {
            isOver = state == GameState.Victory || state == GameState.GameOver;
            foreach (AudioLowPassFilter filter in pauseFilters) filter.enabled = state == GameState.Paused;
            if (state == GameState.Victory) GameEvents.RaiseSound(SoundId.Victory);
            if (state == GameState.GameOver) GameEvents.RaiseSound(SoundId.GameOver);
        }

        private void Update()
        {
            float overall = isOver ? 0.25f : 1f; // Bitiş ezgisi duyulsun.
            Fade(calmLayer, volume * overall);
            Fade(tensionLayer, tension * volume * overall);
            Fade(combatLayer, combat * volume * overall);
        }

        private void Fade(AudioSource layer, float target)
        {
            layer.volume = Mathf.MoveTowards(layer.volume, target, volume * Time.unscaledDeltaTime / fadeTime);
        }
    }
}
