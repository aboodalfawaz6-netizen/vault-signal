using UnityEngine;

namespace VaultSignal
{
    /// <summary>Vuruş hissiyatı ayarları.</summary>
    [CreateAssetMenu(menuName = "Vault Signal/Feedback Settings", fileName = "FeedbackSettings")]
    public class FeedbackSettingsSO : ScriptableObject
    {
        [Tooltip("Vuruşta oyunun donduğu süre (gerçek saniye).")]
        [SerializeField, Range(0f, 0.2f)] private float hitstopDuration = 0.06f;
        [Tooltip("Ekran sarsıntısının süresi (gerçek saniye).")]
        [SerializeField, Range(0.01f, 0.5f)] private float shakeDuration = 0.15f;
        [Tooltip("Kameranın en fazla ne kadar kayacağı (dünya birimi).")]
        [SerializeField, Range(0f, 0.5f)] private float shakeStrength = 0.12f;

        [Header("Bitiş sahnesi")]
        [Tooltip("Oyun bitince ağır çekimin başlangıç hızı.")]
        [SerializeField, Range(0.05f, 1f)] private float endingTimeScale = 0.35f;

        [Tooltip("Zamanın tamamen durmasına kadar geçen gerçek süre (sn).")]
        [SerializeField, Range(0.2f, 5f)] private float endingDuration = 2.2f;

        public float EndingTimeScale => endingTimeScale;
        public float EndingDuration => endingDuration;
        public float HitstopDuration => hitstopDuration;
        public float ShakeDuration => shakeDuration;
        public float ShakeStrength => shakeStrength;
    }
}
