using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace VaultSignal
{
    /// <summary>
    /// Ekran efektlerini olaylara bağlar: hasarda renk kayması, düşük canda kırmızı kenar,
    /// kilitlenmede soğuyup kızaran renkler. Değerler her karede hedefe yumuşakça yaklaşır.
    /// </summary>
    [RequireComponent(typeof(Volume))]
    public class PostFxDirector : MonoBehaviour
    {
        private const float RestVignette = 0.3f;
        private const float DangerVignette = 0.46f;
        private const float RecoverSpeed = 2.5f;

        [SerializeField] private Color dangerColor = new Color(0.5f, 0.02f, 0.05f);
        [SerializeField] private Color lockdownFilter = new Color(1f, 0.72f, 0.7f);

        private Vignette vignette;
        private ChromaticAberration aberration;
        private ColorAdjustments colors;
        private float danger;   // 0 = sağlıklı, 1 = ölmek üzere
        private Color filter = Color.white;

        private void Awake()
        {
            // "profile" (sharedProfile değil) bu sahneye özel bir kopya verir; asset dosyası değişmez.
            VolumeProfile profile = GetComponent<Volume>().profile;
            profile.TryGet(out vignette);
            profile.TryGet(out aberration);
            profile.TryGet(out colors);
        }

        private void OnEnable()
        {
            GameEvents.PlayerHealthChanged += HandleHealthChanged;
            GameEvents.EmpFired += HandleEmpFired;
            GameEvents.LockdownStarted += HandleLockdownStarted;
        }

        private void OnDisable()
        {
            GameEvents.PlayerHealthChanged -= HandleHealthChanged;
            GameEvents.EmpFired -= HandleEmpFired;
            GameEvents.LockdownStarted -= HandleLockdownStarted;
        }

        private void HandleHealthChanged(int current, int max)
        {
            if (current < max) aberration.intensity.value = 0.35f;
            danger = Mathf.InverseLerp(0.6f, 0.1f, (float)current / max);
        }

        private void HandleEmpFired(Vector2 center, float radius, float duration) => aberration.intensity.value = 0.4f;
        private void HandleLockdownStarted() => filter = lockdownFilter;

        private void Update()
        {
            float t = 1f - Mathf.Exp(-RecoverSpeed * Time.unscaledDeltaTime);
            aberration.intensity.value = Mathf.Lerp(aberration.intensity.value, 0f, t);
            // Kalp atışı gibi hafifçe nabız atar; yalnızca can azken fark edilir.
            float pulse = danger * 0.05f * Mathf.Sin(Time.unscaledTime * 6f);
            vignette.intensity.value = Mathf.Lerp(vignette.intensity.value, Mathf.Lerp(RestVignette, DangerVignette, danger) + pulse, t);
            vignette.color.value = Color.Lerp(Color.black, dangerColor, danger);
            colors.colorFilter.value = Color.Lerp(colors.colorFilter.value, filter, t);
        }
    }
}
