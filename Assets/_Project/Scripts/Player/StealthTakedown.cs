using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Habersiz bir düşmanın arkasındayken saldırı tuşu onu tek hamlede etkisizleştirir.
    /// Uygun hedefin üstünde işaret gösterir; oyuncu tahmin etmek zorunda kalmaz.
    /// </summary>
    public class StealthTakedown : MonoBehaviour
    {
        [SerializeField] private GadgetStatsSO stats;
        [SerializeField] private LayerMask enemyLayers;
        [SerializeField] private LayerMask wallLayers;
        [SerializeField] private Transform marker;
        [SerializeField] private PlayerMotor motor;

        private EnemyBrain target;

        private void Update()
        {
            target = FindTarget();
            if (marker.gameObject.activeSelf != (target != null)) marker.gameObject.SetActive(target != null);
            if (target != null) marker.position = target.Position;
        }

        /// <summary>Uygun hedef varsa etkisizleştirir ve true döner. PlayerAttack önce bunu dener.</summary>
        public bool TryExecute()
        {
            if (target == null) return false;
            Vector2 direction = (target.Position - (Vector2)transform.position).normalized;
            motor.Face(direction);
            Health health = target.Health;
            target = null;
            health.TakeDamage(new DamageInfo(health.Current, direction)); // Kalan canın tamamı kadar.
            GameSession.Stats.takedowns++;
            GameEvents.RaiseEnemyTakenDown();
            GameEvents.RaiseSound(SoundId.Takedown);
            return true;
        }

        private EnemyBrain FindTarget()
        {
            Vector2 origin = transform.position;
            Collider2D hit = Physics2D.OverlapCircle(origin, stats.TakedownReach, enemyLayers);
            if (hit == null || !hit.TryGetComponent(out EnemyBrain enemy) || !enemy.IsUnaware) return null;

            // Düşmanın baktığı yön ile "benden ona" yönü aynıysa arkasındayım demektir.
            Vector2 toEnemy = enemy.Position - origin;
            bool isBehind = Vector2.Angle(enemy.Vision.LookDirection, toEnemy) <= stats.TakedownAngle / 2f;
            if (!isBehind && !enemy.IsDisrupted) return null; // Sersemlemiş olana her yönden yapılabilir.
            return Physics2D.Linecast(origin, enemy.Position, wallLayers) ? null : enemy;
        }
    }
}
