using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Hasar alınca ve ölünce parçacık çıkarır. Oyuncu, düşmanlar ve kırılabilir siper aynı scripti kullanır.
    /// Parçacık prefab'ları bitince kendilerini siler (Stop Action: Destroy).
    /// </summary>
    public class HitEffects : MonoBehaviour
    {
        [SerializeField] private Health health;
        [SerializeField] private ParticleSystem hitEffect;
        [SerializeField] private ParticleSystem deathEffect;

        private void OnEnable()
        {
            health.Damaged += HandleDamaged;
            health.Died += HandleDied;
        }

        private void OnDisable()
        {
            health.Damaged -= HandleDamaged;
            health.Died -= HandleDied;
        }

        // Kıvılcımlar vuruşun gittiği yöne saçılır.
        private void HandleDamaged(DamageInfo damage)
        {
            Instantiate(hitEffect, transform.position, Quaternion.LookRotation(Vector3.forward, damage.Direction));
        }

        // Alt nesne değil, ayrı nesne: sahibi yok olsa da parçacıklar kalır.
        private void HandleDied() => Instantiate(deathEffect, transform.position, Quaternion.identity);
    }
}
