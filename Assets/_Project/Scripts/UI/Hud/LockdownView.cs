using TMPro;
using UnityEngine;

namespace VaultSignal
{
    /// <summary>Kaçış geri sayımı. Kilitlenme başlayana kadar görünmez.</summary>
    public class LockdownView : MonoBehaviour
    {
        private const float HurryTime = 10f; // Son 10 saniye büyüyüp küçülür

        [SerializeField] private GameObject content;
        [SerializeField] private TMP_Text timeText;

        private int shownTenths = -1;

        private void OnEnable()
        {
            GameEvents.LockdownStarted += HandleStarted;
            GameEvents.LockdownTimeChanged += ShowTime;
            content.SetActive(false);
        }

        private void OnDisable()
        {
            GameEvents.LockdownStarted -= HandleStarted;
            GameEvents.LockdownTimeChanged -= ShowTime;
        }

        private void HandleStarted() => content.SetActive(true);

        private void ShowTime(float seconds)
        {
            int tenths = Mathf.CeilToInt(seconds * 10f);
            if (tenths == shownTenths) return; // Yazı değişmediyse yeni metin üretme.
            shownTenths = tenths;
            timeText.text = $"{tenths / 10:00}.{tenths % 10}";
            float beat = seconds < HurryTime ? 0.12f * Mathf.Abs(Mathf.Sin(seconds * Mathf.PI)) : 0f;
            timeText.transform.localScale = Vector3.one * (1f + beat);
        }
    }
}
