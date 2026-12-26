using UnityEngine;

namespace VaultSignal
{
    /// <summary>Kısa ömürlü efekt: büyürken solar ve kendini siler. Vuruş izi, ses halkası, EMP dalgası.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class FadeOut : MonoBehaviour
    {
        [SerializeField, Min(0.01f)] private float duration = 0.4f;
        [SerializeField] private float startScale = 0.2f;
        [SerializeField] private float endScale = 1f;

        private SpriteRenderer view;
        private float startAlpha;
        private float progress;

        private void Awake()
        {
            view = GetComponent<SpriteRenderer>();
            startAlpha = view.color.a;
            Apply();
        }

        /// <summary>Halkanın son çapı, ona yol açan yarıçapa göre ayarlanabilir.</summary>
        public void SetEndScale(float scale) => endScale = scale;

        private void Update()
        {
            progress += Time.deltaTime / duration;
            if (progress >= 1f)
            {
                Destroy(gameObject);
                return;
            }
            Apply();
        }

        private void Apply()
        {
            // Hızlı başlayıp yavaşlayan büyüme (ease-out): patlama hissi verir.
            float eased = 1f - (1f - progress) * (1f - progress);
            transform.localScale = Vector3.one * Mathf.Lerp(startScale, endScale, eased);
            Color color = view.color;
            color.a = startAlpha * (1f - progress);
            view.color = color;
        }
    }
}
