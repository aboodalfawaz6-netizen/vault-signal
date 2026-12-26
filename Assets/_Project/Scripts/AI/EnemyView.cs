using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace VaultSignal
{
    /// <summary>
    /// Düşman görselini baktığı yöne çevirir; vizörünü ve fenerini tehlike düzeyine göre boyar.
    /// Şüphe dolarken renk de yavaşça değişir, yani oyuncu tehlikeyi sayı okumadan görür.
    /// </summary>
    public class EnemyView : MonoBehaviour
    {
        private const float ColorSpeed = 8f;

        [SerializeField] private EnemyBrain brain;
        [Tooltip("Işık yayan parçalar: vizör, sırt lambası.")]
        [SerializeField] private SpriteRenderer[] glows;
        [SerializeField] private Light2D flashlight;
        [SerializeField] private Color calmColor = Color.white;
        [SerializeField] private Color suspiciousColor = Color.yellow;
        [SerializeField] private Color hostileColor = Color.red;

        private float flashlightIntensity;

        /// <summary>EMP yemiş: koni de çizilmez.</summary>
        public bool IsDark => brain.IsDisrupted;

        /// <summary>Görüş konisi de aynı rengi kullanır.</summary>
        public Color CurrentColor { get; private set; }

        private void Awake()
        {
            CurrentColor = calmColor;
            flashlightIntensity = flashlight.intensity;
        }

        private void LateUpdate()
        {
            transform.rotation = Quaternion.LookRotation(Vector3.forward, brain.Vision.LookDirection);

            CurrentColor = Color.Lerp(CurrentColor, GetTargetColor(), ColorSpeed * Time.deltaTime);
            float power = brain.IsDisrupted ? 0f : 1f; // EMP: bütün ışıkları söner.
            foreach (SpriteRenderer glow in glows) glow.color = CurrentColor * new Color(1f, 1f, 1f, power);
            flashlight.color = CurrentColor;
            flashlight.intensity = flashlightIntensity * power;
        }

        private Color GetTargetColor()
        {
            switch (brain.Alert)
            {
                case AlertLevel.Calm: return Color.Lerp(calmColor, suspiciousColor, brain.Awareness.Detection);
                case AlertLevel.Suspicious: return suspiciousColor;
                default: return hostileColor;
            }
        }
    }
}
