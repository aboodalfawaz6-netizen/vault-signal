using System.Collections;
using UnityEngine;

namespace VaultSignal
{
    /// <summary>Uçar, yere düşer ve birkaç kez öter. Her ötüşü düşmanlar duyar.</summary>
    public class Decoy : MonoBehaviour
    {
        private const int BeepCount = 3;
        private const float BeepInterval = 0.8f;

        [SerializeField] private Transform view;
        [Tooltip("Havadayken görselin ne kadar büyüyeceği; yukarı fırlatılmış hissi verir.")]
        [SerializeField] private float arcScale = 0.8f;

        public void Launch(Vector2 target, float speed, float noiseRadius)
        {
            StartCoroutine(Fly(target, speed, noiseRadius));
        }

        private IEnumerator Fly(Vector2 target, float speed, float noiseRadius)
        {
            Vector2 start = transform.position;
            float duration = Mathf.Max(0.05f, Vector2.Distance(start, target) / speed);
            for (float t = 0f; t < 1f; t += Time.deltaTime / duration)
            {
                transform.position = Vector2.Lerp(start, target, t);
                view.localScale = Vector3.one * (1f + Mathf.Sin(t * Mathf.PI) * arcScale); // Yarım sinüs: yüksel, in.
                view.Rotate(0f, 0f, 720f * Time.deltaTime);
                yield return null;
            }
            transform.position = target;
            view.localScale = Vector3.one;

            for (int i = 0; i < BeepCount; i++)
            {
                GameEvents.RaiseSoundAt(SoundId.Decoy, target);
                GameEvents.RaiseNoise(target, noiseRadius);
                yield return new WaitForSeconds(BeepInterval);
            }
            Destroy(gameObject);
        }
    }
}
