using TMPro;
using UnityEngine;

namespace VaultSignal
{
    /// <summary>Bir düşmanın durumunu, fark etme yüzdesini ve A* yolunu gösterir.</summary>
    [RequireComponent(typeof(LineRenderer))]
    public class EnemyDebugLabel : MonoBehaviour
    {
        [SerializeField] private TextMeshPro label;

        private EnemyBrain enemy;
        private LineRenderer line;

        public void Follow(EnemyBrain target)
        {
            enemy = target;
            line = GetComponent<LineRenderer>();
        }

        private void LateUpdate()
        {
            if (enemy == null) // Düşman yok edildi.
            {
                Destroy(gameObject);
                return;
            }
            transform.position = enemy.Position;
            label.text = $"{enemy.StateName}  %{enemy.Awareness.Detection * 100f:0}";
            DrawPath(enemy.Follower);
        }

        private void DrawPath(PathFollower follower)
        {
            int remaining = Mathf.Max(0, follower.Path.Count - follower.NextPoint);
            line.positionCount = remaining + 1;
            line.SetPosition(0, enemy.Position);
            for (int i = 0; i < remaining; i++) line.SetPosition(i + 1, follower.Path[follower.NextPoint + i]);
        }
    }
}
