using UnityEngine;

namespace VaultSignal
{
    /// <summary>A* aramasında ulaşılmış bir kare.</summary>
    public class PathNode
    {
        public readonly Vector2Int Cell;
        public readonly float H; // Hedefe kalan tahmini maliyet

        public float G;          // Başlangıçtan buraya gerçek maliyet
        public PathNode Parent;  // Buraya hangi kareden gelindi

        public float F => G + H; // Bu kareden geçen yolun tahmini toplamı

        public PathNode(Vector2Int cell, float g, float h, PathNode parent)
        {
            Cell = cell;
            G = g;
            H = h;
            Parent = parent;
        }
    }
}
