using UnityEngine;

namespace VaultSignal
{
    /// <summary>Düşmanın görselini baktığı yöne çevirir ve tehlike düzeyine göre boyar.</summary>
    public class EnemyView : MonoBehaviour
    {
        [SerializeField] private EnemyBrain brain;
        [SerializeField] private SpriteRenderer body;
        [SerializeField] private Color calmColor = Color.white;
        [SerializeField] private Color suspiciousColor = Color.yellow;
        [SerializeField] private Color hostileColor = Color.red;

        /// <summary>Görüş konisi de aynı rengi kullanır.</summary>
        public Color CurrentColor => body.color;

        private void LateUpdate()
        {
            transform.rotation = Quaternion.LookRotation(Vector3.forward, brain.Vision.LookDirection);
            body.color = GetColor(brain.Alert);
        }

        private Color GetColor(AlertLevel level)
        {
            switch (level)
            {
                case AlertLevel.Calm: return calmColor;
                case AlertLevel.Suspicious: return suspiciousColor;
                default: return hostileColor;
            }
        }
    }
}
