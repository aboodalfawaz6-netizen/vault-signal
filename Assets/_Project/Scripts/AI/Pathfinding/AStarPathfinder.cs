using System.Collections.Generic;
using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// A* algoritması: iki nokta arasındaki en kısa yolu bulur.
    /// Durum tutmaz (static); yalnızca hesap yapar, kimseyi hareket ettirmez.
    /// </summary>
    public static class AStarPathfinder
    {
        private const float StraightCost = 1f;
        private const float DiagonalCost = 1.414f; // Karenin köşegeni: √2

        private static readonly Vector2Int[] Directions =
        {
            new Vector2Int(0, 1), new Vector2Int(0, -1), new Vector2Int(1, 0), new Vector2Int(-1, 0),
            new Vector2Int(1, 1), new Vector2Int(1, -1), new Vector2Int(-1, 1), new Vector2Int(-1, -1)
        };

        /// <summary>
        /// Yolu "path" listesine dünya konumları olarak yazar (başlangıç karesi hariç).
        /// Yol yoksa false döner ve liste boş kalır.
        /// </summary>
        public static bool TryFindPath(GridMap grid, Vector2 from, Vector2 to, List<Vector2> path)
        {
            path.Clear();

            if (!grid.TryGetWalkableCell(from, out Vector2Int start)) return false;
            if (!grid.TryGetWalkableCell(to, out Vector2Int goal)) return false;

            var open = new List<PathNode>();                       // Sırada bekleyen kareler
            var closed = new HashSet<Vector2Int>();                // İşi bitmiş kareler
            var openByCell = new Dictionary<Vector2Int, PathNode>(); // open içinde hızlı arama

            var startNode = new PathNode(start, 0f, Heuristic(start, goal), null);
            open.Add(startNode);
            openByCell[start] = startNode;

            while (open.Count > 0)
            {
                PathNode current = TakeCheapest(open);
                openByCell.Remove(current.Cell);
                closed.Add(current.Cell);

                if (current.Cell == goal)
                {
                    BuildPath(grid, current, path);
                    return true;
                }

                foreach (Vector2Int direction in Directions)
                {
                    Vector2Int next = current.Cell + direction;
                    if (closed.Contains(next) || !CanStep(grid, current.Cell, direction)) continue;

                    bool isDiagonal = direction.x != 0 && direction.y != 0;
                    float g = current.G + (isDiagonal ? DiagonalCost : StraightCost);

                    if (!openByCell.TryGetValue(next, out PathNode node))
                    {
                        // Bu kareye ilk kez ulaşıldı.
                        node = new PathNode(next, g, Heuristic(next, goal), current);
                        open.Add(node);
                        openByCell[next] = node;
                    }
                    else if (g < node.G)
                    {
                        // Daha önce bulunmuştu ama buradan gelmek daha kısa.
                        node.G = g;
                        node.Parent = current;
                    }
                }
            }

            return false; // Ulaşılabilen her kare denendi, hedef yok.
        }

        // F değeri en küçük kareyi listeden çıkarıp verir.
        private static PathNode TakeCheapest(List<PathNode> open)
        {
            int best = 0;
            for (int i = 1; i < open.Count; i++)
            {
                if (open[i].F < open[best].F) best = i;
            }

            PathNode node = open[best];
            open.RemoveAt(best);
            return node;
        }

        // Çapraz adımda iki komşu kare de boş olmalı; yoksa düşman duvarın köşesine takılır.
        private static bool CanStep(GridMap grid, Vector2Int cell, Vector2Int direction)
        {
            if (!grid.IsWalkable(cell + direction)) return false;
            if (direction.x == 0 || direction.y == 0) return true;

            return grid.IsWalkable(cell + new Vector2Int(direction.x, 0))
                && grid.IsWalkable(cell + new Vector2Int(0, direction.y));
        }

        // Octile mesafe: engel olmasaydı 8 yönlü hareketle maliyet ne olurdu?
        // Kısa eksen kadar çapraz, kalan fark kadar düz adım.
        private static float Heuristic(Vector2Int a, Vector2Int b)
        {
            int dx = Mathf.Abs(a.x - b.x);
            int dy = Mathf.Abs(a.y - b.y);
            return DiagonalCost * Mathf.Min(dx, dy) + StraightCost * Mathf.Abs(dx - dy);
        }

        // Hedeften başlangıca Parent zincirini izler, sonra listeyi ters çevirir.
        private static void BuildPath(GridMap grid, PathNode goal, List<Vector2> path)
        {
            for (PathNode node = goal; node.Parent != null; node = node.Parent)
            {
                path.Add(grid.CellToWorld(node.Cell));
            }

            path.Reverse();
        }
    }
}
