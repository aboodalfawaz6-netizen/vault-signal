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

        [Tooltip("Çarptığı yerde çıkan kıvılcım.")]
        [SerializeField] private GameObject impactEffect;

        private Vector2 direction;
        private int damage;

        public void Launch(Vector2 launchDirection, float speed, int hitDamage)
        {
            direction = launchDirection;
            damage = hitDamage;
            transform.rotation = Quaternion.LookRotation(Vector3.forward, direction); // Uzun kenarı uçuş yönüne.
            GetComponent<Rigidbody2D>().linearVelocity = direction * speed;
            Destroy(gameObject, MaxLifetime);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent(out IDamageable target))
            {
                target.TakeDamage(new DamageInfo(damage, direction));
            }

            Instantiate(impactEffect, transform.position, Quaternion.LookRotation(Vector3.forward, -direction));
            Destroy(gameObject); // Duvara çarpsa da yok olur.
        }
    }
}
