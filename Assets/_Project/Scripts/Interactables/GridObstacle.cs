using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Kaldırılabilen engel. Collider'ı kapatır ve ızgaraya "burası artık boş" der;
    /// yoksa düşmanlar açık kapının etrafından dolaşmaya devam ederdi.
    /// Kapı ve kırılabilir siper aynı scripti kullanır.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class GridObstacle : MonoBehaviour
    {
        private Collider2D body;
        private GridMap grid;

        private void Awake()
        {
            body = GetComponent<Collider2D>();
            grid = FindFirstObjectByType<GridMap>(); // Sahne başında bir kez.
        }

        public void Clear()
        {
            Bounds area = body.bounds; // Önce al: kapalı collider'ın alanı boş döner.
            body.enabled = false;
            grid.RefreshArea(area);
        }
    }
}
