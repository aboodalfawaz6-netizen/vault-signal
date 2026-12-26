using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Seviyeyi karelere böler ve her karenin yürünebilir olup olmadığını tutar.
    /// Yol hesaplamaz; yalnızca engellerin nerede olduğunu bilir.
    /// Bu nesnenin konumu, ızgaranın sol alt köşesidir.
    /// </summary>
    public class GridMap : MonoBehaviour
    {
        // Kontrol kutusu kareden biraz küçük: yandaki duvara yalnızca değen kare dolu sayılmasın.
        private const float CheckBoxScale = 0.9f;

        [SerializeField] private Vector2Int size = new Vector2Int(20, 12);
        [SerializeField, Min(0.1f)] private float cellSize = 1f;
        [Tooltip("Yolu kapatan layer'lar: Wall ve Obstacle.")]
        [SerializeField] private LayerMask blockingLayers;

        private bool[,] walkable;

        public Vector2Int Size => size;

        private void Awake()
        {
            walkable = new bool[size.x, size.y];
            RefreshCells(Vector2Int.zero, size - Vector2Int.one);
        }

        /// <summary>Yalnızca verilen bölgeyi yeniden tarar. Kapı açılınca tüm haritayı taramaya gerek kalmaz.</summary>
        public void RefreshArea(Bounds area) => RefreshCells(WorldToCell(area.min), WorldToCell(area.max));

        private void RefreshCells(Vector2Int min, Vector2Int max)
        {
            for (int x = min.x; x <= max.x; x++)
            {
                for (int y = min.y; y <= max.y; y++)
                {
                    var cell = new Vector2Int(x, y);
                    if (!IsInside(cell)) continue;

                    Vector2 boxSize = Vector2.one * (cellSize * CheckBoxScale);
                    walkable[x, y] = !Physics2D.OverlapBox(CellToWorld(cell), boxSize, 0f, blockingLayers);
                }
            }
        }

        public bool IsWalkable(Vector2Int cell) => IsInside(cell) && walkable[cell.x, cell.y];

        /// <summary>İki nokta arasındaki düz çizgide engel yok mu?</summary>
        public bool IsLineClear(Vector2 from, Vector2 to)
        {
            return Physics2D.Linecast(from, to, blockingLayers).collider == null;
        }

        public Vector2Int WorldToCell(Vector2 world)
        {
            Vector2 local = (world - (Vector2)transform.position) / cellSize;
            return Vector2Int.FloorToInt(local);
        }

        /// <summary>Karenin merkezinin dünya konumu (+0.5 bu yüzden).</summary>
        public Vector2 CellToWorld(Vector2Int cell)
        {
            return (Vector2)transform.position + ((Vector2)cell + Vector2.one * 0.5f) * cellSize;
        }

        /// <summary>
        /// Noktanın karesini bulur. Kare doluysa (örneğin nokta duvar dibindeyse)
        /// çevresindeki 8 kareden noktaya en yakın boş olanı verir.
        /// </summary>
        public bool TryGetWalkableCell(Vector2 world, out Vector2Int result)
        {
            result = WorldToCell(world);
            if (IsWalkable(result)) return true;

            Vector2Int center = result;
            float bestDistance = float.MaxValue;

            for (int x = -1; x <= 1; x++)
            {
                for (int y = -1; y <= 1; y++)
                {
                    Vector2Int cell = center + new Vector2Int(x, y);
                    float distance = Vector2.Distance(world, CellToWorld(cell));
                    if (!IsWalkable(cell) || distance >= bestDistance) continue;

                    bestDistance = distance;
                    result = cell;
                }
            }

            return bestDistance < float.MaxValue;
        }

        private bool IsInside(Vector2Int cell)
        {
            return cell.x >= 0 && cell.x < size.x && cell.y >= 0 && cell.y < size.y;
        }

        // Yalnızca Scene görünümünde: sarı çerçeve ızgara alanı, kırmızı kareler yürünemez.
        private void OnDrawGizmosSelected()
        {
            Vector2 worldSize = (Vector2)size * cellSize;
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube((Vector2)transform.position + worldSize / 2f, worldSize);

            if (walkable == null) return; // Play'e basılmadan tarama yapılmaz.

            Gizmos.color = new Color(1f, 0f, 0f, 0.35f);
            for (int x = 0; x < size.x; x++)
            {
                for (int y = 0; y < size.y; y++)
                {
                    if (!walkable[x, y])
                        Gizmos.DrawCube(CellToWorld(new Vector2Int(x, y)), Vector3.one * (cellSize * CheckBoxScale));
                }
            }
        }
    }
}
