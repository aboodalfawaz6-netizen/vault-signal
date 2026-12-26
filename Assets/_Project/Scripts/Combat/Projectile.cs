using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Düz giden mermi. Neye çarpabileceğine kod değil, EnemyProjectile layer'ının
    /// çarpışma ayarı karar verir: yalnızca Player, Wall ve Obstacle.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class Projectile : MonoBehaviour
    {
        private const float MaxLifetime = 5f; // Bir şeye çarpmazsa sahnede birikmesin.

        private Vector2 direction;
        private int damage;

        public void Launch(Vector2 launchDirection, float speed, int hitDamage)
        {
            direction = launchDirection;
            damage = hitDamage;
            GetComponent<Rigidbody2D>().linearVelocity = direction * speed;
            Destroy(gameObject, MaxLifetime);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent(out IDamageable target))
            {
                target.TakeDamage(new DamageInfo(damage, direction));
            }

            Destroy(gameObject); // Duvara çarpsa da yok olur.
        }
    }
}
