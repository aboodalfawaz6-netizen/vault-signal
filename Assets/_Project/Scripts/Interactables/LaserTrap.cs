using System.Collections;
using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Yanıp sönen lazer. Açıkken dokunan oyuncuya hasar verir.
    /// Kapalıyken soluk çizgisi görünür, yani tuzak hiçbir zaman gizli değildir.
    /// </summary>
    public class LaserTrap : MonoBehaviour
    {
        [SerializeField] private Collider2D hitArea;
        [SerializeField] private SpriteRenderer beam;
        [SerializeField, Min(0)] private int damage = 1;
        [SerializeField, Min(0.1f)] private float onTime = 1.5f;
        [Tooltip("0 = lazer hiç sönmez; yalnızca şalter kapatabilir.")]
        [SerializeField, Min(0f)] private float offTime = 1.5f;
        [Tooltip("Başlangıç gecikmesi. Yan yana lazerlerin sırayla yanmasını sağlar.")]
        [SerializeField, Min(0f)] private float startDelay;
        [SerializeField, Range(0f, 1f)] private float offAlpha = 0.15f;

        private void Start() => StartCoroutine(Cycle());

        private IEnumerator Cycle()
        {
            SetBeam(false);
            yield return new WaitForSeconds(startDelay);

            while (true)
            {
                SetBeam(true);
                yield return new WaitForSeconds(onTime);

                if (offTime <= 0f) yield break; // Sürekli açık lazer.

                SetBeam(false);
                yield return new WaitForSeconds(offTime);
            }
        }

        /// <summary>Şalter ile kalıcı olarak kapatılır.</summary>
        public void TurnOff()
        {
            StopAllCoroutines();
            SetBeam(false);
        }

        private void SetBeam(bool isOn)
        {
            hitArea.enabled = isOn;

            Color color = beam.color;
            color.a = isOn ? 1f : offAlpha;
            beam.color = color;
        }

        // Oyuncu ışının içindeyken lazer yanarsa da çalışır: collider açılınca Enter tetiklenir.
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.TryGetComponent(out IDamageable target)) return;

            Vector2 direction = (other.transform.position - transform.position).normalized;
            target.TakeDamage(new DamageInfo(damage, direction));
        }
    }
}
