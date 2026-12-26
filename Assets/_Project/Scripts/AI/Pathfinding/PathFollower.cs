using System.Collections.Generic;
using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// A* yolunu ister ve düşmanı bu yol üzerinde yürütür.
    /// Düşmanın Rigidbody2D hızını yazan TEK sınıf budur.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(CrowdSpacing))]
    public class PathFollower : MonoBehaviour
    {
        // Noktaya bu kadar yaklaşınca sıradakine geçilir. Tam üstüne basmayı beklersek
        // düşman noktayı aşıp geri döner ve titrer.
        private const float ArriveDistance = 0.15f;

        [Tooltip("Hedef sabitken bile yol bu aralıkla yenilenir; yolda bir kapı kapanmış olabilir (sn).")]
        [SerializeField, Min(0.1f)] private float repathInterval = 0.5f;

        private readonly List<Vector2> path = new List<Vector2>();
        private Rigidbody2D body;
        private CrowdSpacing crowd;
        private GridMap grid;
        private int nextPoint; // path içinde sıradaki noktanın indeksi
        private float speed;
        private bool hasGoal;
        private Vector2Int goalCell;
        private float nextRepathTime;

        /// <summary>Gidilecek nokta kaldı mı? Varınca veya yol yoksa false olur.</summary>
        public bool IsMoving => nextPoint < path.Count;

        /// <summary>F1 görünümü için: kalan yol noktaları.</summary>
        public IReadOnlyList<Vector2> Path => path;
        public int NextPoint => nextPoint;

        /// <summary>Anlık hız. Yürüme animasyonu bununla hızlanır.</summary>
        public float CurrentSpeed => body.linearVelocity.magnitude;

        /// <summary>Son yürüme yönü (uzunluğu 1). Dururken de korunur.</summary>
        public Vector2 Direction { get; private set; } = Vector2.down;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            crowd = GetComponent<CrowdSpacing>();
            // Sahnede tek ızgara var. Bir kez, Awake'te aranır; Update içinde arama yapılmaz.
            grid = FindFirstObjectByType<GridMap>();
        }

        /// <summary>
        /// Hedefe yürü. Her karede çağrılabilir: yol yalnızca hedef başka bir kareye
        /// geçince veya repathInterval dolunca yeniden hesaplanır.
        /// </summary>
        public void MoveTo(Vector2 destination, float moveSpeed)
        {
            speed = moveSpeed;

            Vector2Int cell = grid.WorldToCell(destination);
            bool isNewGoal = !hasGoal || cell != goalCell;
            if (!isNewGoal && Time.time < nextRepathTime) return;

            hasGoal = true;
            goalCell = cell;
            nextRepathTime = Time.time + repathInterval;
            nextPoint = 0;
            AStarPathfinder.TryFindPath(grid, body.position, destination, path);
        }

        /// <summary>Tehditten uzaklaşmak için yürünebilir bir nokta önerir.</summary>
        public Vector2 FindRetreatPoint(Vector2 threat, float distance)
        {
            return RetreatFinder.Find(grid, body.position, threat, distance);
        }

        public void Stop()
        {
            hasGoal = false;
            path.Clear();
            nextPoint = 0;
        }

        private void FixedUpdate()
        {
            // Yaklaşılan noktaları geç.
            while (IsMoving && Vector2.Distance(body.position, path[nextPoint]) <= ArriveDistance) nextPoint++;

            if (!IsMoving)
            {
                body.linearVelocity = crowd.GetPush(); // Dururken de arkadaşına yer açar.
                return;
            }

            Direction = (path[nextPoint] - body.position).normalized;
            body.linearVelocity = Direction * speed + crowd.GetPush();
        }

        // Yalnızca Scene görünümünde: kalan yolu çizer.
        private void OnDrawGizmos()
        {
            if (!IsMoving) return;

            Gizmos.color = Color.cyan;
            Vector2 previous = transform.position;
            for (int i = nextPoint; i < path.Count; i++)
            {
                Gizmos.DrawLine(previous, path[i]);
                previous = path[i];
            }
        }
    }
}
