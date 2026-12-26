using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Öndeki küçük bir daireye tek seferlik yakın vuruş yapar.
    /// Oyuncu ve Warden aynı scripti kullanır; fark yalnızca Inspector'daki hedef layer'dır.
    /// </summary>
    public class MeleeStrike : MonoBehaviour
    {
        [SerializeField] private LayerMask targetLayers;
        [Tooltip("Vuruşu engelleyen layer: Wall.")]
        [SerializeField] private LayerMask wallLayers;

        /// <param name="direction">Vuruş yönü (uzunluğu 1).</param>
        /// <param name="reach">Merkezden ne kadar uzağa vurulur.</param>
        public void Strike(Vector2 direction, float reach, int damage)
        {
            Vector2 origin = transform.position;

            // Daire, vuranın merkezinden başlar ve tam "reach" kadar ileride biter.
            float radius = reach / 2f;
            Vector2 center = origin + direction * radius;

            foreach (Collider2D hit in Physics2D.OverlapCircleAll(center, radius, targetLayers))
            {
                Vector2 hitPosition = hit.bounds.center;
                if (Physics2D.Linecast(origin, hitPosition, wallLayers)) continue; // Duvarın arkasına vurulmaz.

                // Neye vurduğumuzu bilmiyoruz; tek sorumuz "hasar alabiliyor mu?"
                if (hit.TryGetComponent(out IDamageable target))
                {
                    target.TakeDamage(new DamageInfo(damage, (hitPosition - origin).normalized));
                }
            }
        }
    }
}
