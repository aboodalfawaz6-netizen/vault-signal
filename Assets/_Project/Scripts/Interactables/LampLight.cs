using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace VaultSignal
{
    /// <summary>
    /// Tavan lambası. Yalnızca süs değildir: altında duran oyuncu daha çabuk fark edilir.
    /// EMP ile söner ve karanlık bir geçit açar.
    /// </summary>
    public class LampLight : MonoBehaviour, IDisruptable
    {
        [SerializeField] private Light2D lamp;
        [SerializeField] private SpriteRenderer glow;
        [Tooltip("0 = sabit yanar. Büyüdükçe bozuk floresan gibi titrer.")]
        [SerializeField, Range(0f, 1f)] private float flicker;

        private float fullIntensity;
        private bool isOff;

        private void Awake() => fullIntensity = lamp.intensity;

        /// <summary>Verilen noktadaki parlaklık: merkezde 1, yarıçapın dışında 0.</summary>
        public float GetBrightnessAt(Vector2 position)
        {
            if (isOff) return 0f;
            float distance = Vector2.Distance(transform.position, position);
            // Karekök: ışık havuzunun çoğu parlak sayılır, yalnız kenarı hızla kararır.
            return Mathf.Sqrt(Mathf.Clamp01(1f - distance / lamp.pointLightOuterRadius));
        }

        private void Update()
        {
            if (isOff || flicker <= 0f) return;
            // Perlin gürültüsü: rastgele ama ani sıçramayan değerler.
            float noise = Mathf.PerlinNoise(Time.time * 9f, transform.position.x);
            SetPower(noise < 0.35f ? 1f - flicker : 1f);
        }

        public void Disrupt(float duration)
        {
            StopAllCoroutines(); // İkinci EMP, süreyi baştan başlatır.
            StartCoroutine(TurnOffFor(duration));
        }

        private IEnumerator TurnOffFor(float duration)
        {
            isOff = true;
            SetPower(0f);
            yield return new WaitForSeconds(duration);
            isOff = false;
            SetPower(1f);
        }

        private void SetPower(float power)
        {
            lamp.intensity = fullIntensity * power;
            Color color = glow.color;
            color.a = power;
            glow.color = color;
        }
    }
}
