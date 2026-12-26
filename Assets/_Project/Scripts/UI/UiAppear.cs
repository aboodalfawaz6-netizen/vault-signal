using System.Collections;
using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Açılış animasyonu: nesne etkinleşince kayarak ve belirerek gelir. Menü satırlarına artan
    /// gecikme verilince sırayla dizilirler. Zaman durmuşken de çalışır.
    /// </summary>
    [RequireComponent(typeof(CanvasGroup))]
    public class UiAppear : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float delay;
        [SerializeField, Min(0.01f)] private float duration = 0.35f;
        [Tooltip("Nereden kayarak geleceği (piksel).")]
        [SerializeField] private Vector2 slideFrom = new Vector2(-40f, 0f);
        [Tooltip("0'dan büyükse bu kadar saniye sonra yeniden kaybolur (sektör başlığı).")]
        [SerializeField, Min(0f)] private float hideAfter;

        private CanvasGroup group;
        private RectTransform rect;
        private Vector2 restPosition;

        private void Awake()
        {
            group = GetComponent<CanvasGroup>();
            rect = (RectTransform)transform;
            restPosition = rect.anchoredPosition;
        }

        private void OnEnable() => StartCoroutine(Play());

        private IEnumerator Play()
        {
            Apply(0f);
            yield return new WaitForSecondsRealtime(delay);
            yield return Animate(0f, 1f);
            if (hideAfter <= 0f) yield break;
            yield return new WaitForSecondsRealtime(hideAfter);
            yield return Animate(1f, 0f);
        }

        private IEnumerator Animate(float from, float to)
        {
            for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / duration)
            {
                Apply(Mathf.Lerp(from, to, t));
                yield return null;
            }
            Apply(to);
        }

        private void Apply(float progress)
        {
            float eased = 1f - Mathf.Pow(1f - progress, 3f); // Hızlı gelir, yumuşak durur.
            group.alpha = eased;
            rect.anchoredPosition = restPosition + slideFrom * (1f - eased);
        }
    }
}
