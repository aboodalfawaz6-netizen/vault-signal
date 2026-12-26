using UnityEngine;

namespace VaultSignal
{
    /// <summary>Gizli veri parçası. İsteğe bağlıdır; puanı ve dereceyi yükseltir.</summary>
    public class IntelShard : MonoBehaviour
    {
        [SerializeField] private ParticleSystem pickupEffect;

        // Interactable layer'ı yalnızca Player ile temas eder; ayrıca kontrol gerekmez.
        private void OnTriggerEnter2D(Collider2D other)
        {
            Instantiate(pickupEffect, transform.position, Quaternion.identity);
            GameEvents.RaiseSound(SoundId.Intel);
            GameEvents.RaiseIntelCollected();
            Destroy(gameObject);
        }
    }
}
