using UnityEngine;

namespace VaultSignal
{
    /// <summary>Tehditten uzaklaşmak için gidilecek noktayı seçer. Yalnızca hesap yapar.</summary>
    public static class RetreatFinder
    {
        private const int DirectionCount = 8;

        /// <summary>
        /// Çevredeki 8 yöne "distance" kadar uzakta birer nokta dener, tehditten en uzak
        /// olanı döndürür. Hiçbiri uygun değilse (köşeye sıkıştıysa) olduğu yerde kalır.
        /// </summary>
        public static Vector2 Find(GridMap grid, Vector2 from, Vector2 threat, float distance)
        {
            Vector2 best = from;
            float bestDistance = Vector2.Distance(from, threat);

            for (int i = 0; i < DirectionCount; i++)
            {
                Vector2 direction = Quaternion.Euler(0f, 0f, i * 360f / DirectionCount) * Vector2.up;
                Vector2 candidate = from + direction * distance;

                // Arada duvar varsa o noktaya ancak dolanarak, belki oyuncunun yanından gidilir.
                if (!grid.IsLineClear(from, candidate)) continue;
                if (!grid.IsWalkable(grid.WorldToCell(candidate))) continue;

                float threatDistance = Vector2.Distance(candidate, threat);
                if (threatDistance <= bestDistance) continue;

                bestDistance = threatDistance;
                best = candidate;
            }

            return best;
        }
    }
}
