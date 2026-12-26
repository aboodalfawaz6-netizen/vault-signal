using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// "Şu an oyuncuyu görüyor muyum?" sorusunu cevaplar. Ne yapılacağına karar vermez.
    /// Üç kontrol, ucuzdan pahalıya: menzil, açı, görüş hattı.
    /// </summary>
    public class VisionSensor : MonoBehaviour
    {
        [SerializeField] private EnemyStatsSO stats;
        [Tooltip("Aranan hedefin layer'ı: Player.")]
        [SerializeField] private LayerMask targetLayers;
        [Tooltip("Görüşü kesen layer'lar: Wall ve Obstacle.")]
        [SerializeField] private LayerMask blockingLayers;
        [SerializeField] private Vector2 startDirection = Vector2.down;

        /// <summary>Şu anki bakış yönü (uzunluğu 1).</summary>
        public Vector2 LookDirection { get; private set; }

        public float ViewAngle => stats.ViewAngle;
        public float ViewRange => stats.ViewRange;

        private void Awake() => LookDirection = startDirection.normalized;

        /// <summary>Bakışı verilen yöne, dönüş hızını aşmadan çevirir. Her karede çağrılır.</summary>
        public void TurnTowards(Vector2 direction)
        {
            if (direction == Vector2.zero) return;

            // Açılarla çalışıyoruz: MoveTowardsAngle 350° → 10° arasını 20° sayar, kısa yoldan döner.
            float current = Vector2.SignedAngle(Vector2.up, LookDirection);
            float target = Vector2.SignedAngle(Vector2.up, direction);
            float angle = Mathf.MoveTowardsAngle(current, target, stats.TurnSpeed * Time.deltaTime);

            LookDirection = Quaternion.Euler(0f, 0f, angle) * Vector2.up;
        }

        /// <summary>Hedef görünüyorsa true döner ve konumunu verir.</summary>
        public bool TrySeeTarget(out Vector2 targetPosition)
        {
            targetPosition = Vector2.zero;
            Vector2 eye = transform.position;

            // 1) Menzil: çemberin içinde oyuncu var mı?
            Collider2D target = Physics2D.OverlapCircle(eye, stats.ViewRange, targetLayers);
            if (target == null) return false;

            // 2) ve 3): açı ve görüş hattı.
            Vector2 candidate = target.bounds.center;
            if (!CanSee(candidate)) return false;

            targetPosition = candidate;
            return true;
        }

        /// <summary>Verilen nokta şu an görüş konisinin içinde ve önü açık mı?</summary>
        public bool CanSee(Vector2 point)
        {
            Vector2 eye = transform.position;
            Vector2 toPoint = point - eye;
            if (toPoint.sqrMagnitude > stats.ViewRange * stats.ViewRange) return false;

            // Toplam açının yarısı sağa, yarısı sola.
            if (Vector2.Angle(LookDirection, toPoint) > stats.ViewAngle / 2f) return false;

            // Görüş hattı: aradaki ilk duvara çarpan bir ışın var mı?
            return Physics2D.Linecast(eye, point, blockingLayers).collider == null;
        }

        /// <summary>Verilen yönde duvara kadar (en fazla menzil kadar) görülebilen mesafe.</summary>
        public float GetSightDistance(Vector2 direction)
        {
            RaycastHit2D wall = Physics2D.Raycast(transform.position, direction, stats.ViewRange, blockingLayers);
            return wall.collider != null ? wall.distance : stats.ViewRange;
        }

        // Yalnızca Scene görünümünde: görüş konisinin sınırları.
        private void OnDrawGizmos()
        {
            if (stats == null) return;

            Vector2 look = Application.isPlaying ? LookDirection : startDirection;
            Vector3 center = look.normalized * stats.ViewRange;
            Quaternion halfTurn = Quaternion.Euler(0f, 0f, stats.ViewAngle / 2f);

            Gizmos.color = Color.yellow;
            Gizmos.DrawRay(transform.position, halfTurn * center);
            Gizmos.DrawRay(transform.position, Quaternion.Inverse(halfTurn) * center);
            Gizmos.DrawWireSphere(transform.position, stats.ViewRange);
        }
    }
}
