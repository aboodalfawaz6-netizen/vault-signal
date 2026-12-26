using System.Collections.Generic;
using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// "Oyuncu şu an nerede olabilir?" haritası. Her karede bir olasılık durur (0-1).
    /// 1) İpucu gelince olasılık o karede 1 olur.
    /// 2) Zaman geçtikçe komşu boş karelere yayılır, çünkü oyuncu yürümüş olabilir.
    /// 3) Bir muhafızın görüp boş bulduğu kare 0 olur, kalanlar toplamı 1 yapacak kadar büyür (Bayes).
    /// Bütün muhafızlar aynı haritayı kullanır; bilgi paylaşımı ve iş bölümü buradan doğar.
    /// </summary>
    public class SuspicionMap : MonoBehaviour
    {
        private const float MinTotal = 0.0001f;

        [SerializeField] private GridMap grid;
        [Tooltip("Yayılma adımları arasındaki süre (sn).")]
        [SerializeField, Min(0.05f)] private float stepInterval = 0.25f;
        [Tooltip("Her adımda olasılığın ne kadarı komşulara geçer.")]
        [SerializeField, Range(0f, 1f)] private float spread = 0.6f;
        [Tooltip("Uzak kareler ne kadar az tercih edilir.")]
        [SerializeField, Min(0f)] private float distancePenalty = 0.12f;
        [Tooltip("Başka muhafızın hedefine bu kadar yakın kareler seçilmez.")]
        [SerializeField, Min(0f)] private float claimRadius = 4f;

        private readonly Dictionary<EnemyBrain, Vector2Int> claims = new Dictionary<EnemyBrain, Vector2Int>();
        private float[,] chance;
        private float[,] next;
        private float nextStepTime;

        public Vector2Int Size => grid.Size;
        public float GetChance(int x, int y) => chance[x, y];

        private void Awake()
        {
            chance = new float[grid.Size.x, grid.Size.y];
            next = new float[grid.Size.x, grid.Size.y];
        }

        /// <summary>Yeni ipucu: eski tahminler silinir, bütün olasılık bu karede toplanır.</summary>
        public void Report(Vector2 position)
        {
            System.Array.Clear(chance, 0, chance.Length);
            if (grid.TryGetWalkableCell(position, out Vector2Int cell)) chance[cell.x, cell.y] = 1f;
        }

        private void Update()
        {
            if (Time.time < nextStepTime) return;
            nextStepTime = Time.time + stepInterval;
            Spread();
        }

        private void Spread()
        {
            System.Array.Clear(next, 0, next.Length);
            for (int x = 0; x < Size.x; x++)
            {
                for (int y = 0; y < Size.y; y++)
                {
                    if (chance[x, y] <= 0f) continue;
                    float share = chance[x, y] * spread / 4f;
                    float kept = chance[x, y];
                    kept -= Give(x + 1, y, share) + Give(x - 1, y, share) + Give(x, y + 1, share) + Give(x, y - 1, share);
                    next[x, y] += kept;
                }
            }
            (chance, next) = (next, chance); // İki diziyi değiştir; yeni bellek ayrılmaz.
        }

        // Duvara olasılık geçmez; geçmeyen pay karede kalır. Verilen miktarı döndürür.
        private float Give(int x, int y, float amount)
        {
            if (!grid.IsWalkable(new Vector2Int(x, y))) return 0f;
            next[x, y] += amount;
            return amount;
        }

        /// <summary>Muhafızın gördüğü kareler boştur: olasılıkları sıfırlanır, kalanlar büyütülür.</summary>
        public void ClearSeenCells(VisionSensor vision)
        {
            Vector2 eye = vision.transform.position;
            Vector2Int min = Vector2Int.Max(grid.WorldToCell(eye - Vector2.one * vision.ViewRange), Vector2Int.zero);
            Vector2Int max = Vector2Int.Min(grid.WorldToCell(eye + Vector2.one * vision.ViewRange), Size - Vector2Int.one);
            for (int x = min.x; x <= max.x; x++)
            {
                for (int y = min.y; y <= max.y; y++)
                {
                    if (chance[x, y] > 0f && vision.CanSee(grid.CellToWorld(new Vector2Int(x, y)))) chance[x, y] = 0f;
                }
            }
            Normalize();
        }

        private void Normalize()
        {
            float total = 0f;
            foreach (float value in chance) total += value;
            if (total < MinTotal) return; // Her yer arandı; tahmin kalmadı.
            for (int x = 0; x < Size.x; x++)
            {
                for (int y = 0; y < Size.y; y++) chance[x, y] /= total;
            }
        }

        /// <summary>En olası ve yakın kareyi bu muhafıza ayırır. Başkasının seçtiği bölge atlanır.</summary>
        public bool TryClaimBestCell(EnemyBrain owner, out Vector2 position)
        {
            claims.Remove(owner);
            float bestScore = 0f;
            Vector2Int best = Vector2Int.zero;
            for (int x = 0; x < Size.x; x++)
            {
                for (int y = 0; y < Size.y; y++)
                {
                    if (chance[x, y] <= 0f) continue;
                    var cell = new Vector2Int(x, y);
                    if (IsClaimed(cell)) continue;
                    float distance = Vector2.Distance(owner.Position, grid.CellToWorld(cell));
                    float score = chance[x, y] / (1f + distance * distancePenalty);
                    if (score <= bestScore) continue;
                    bestScore = score;
                    best = cell;
                }
            }
            position = grid.CellToWorld(best);
            if (bestScore <= 0f) return false;
            claims[owner] = best;
            return true;
        }

        private bool IsClaimed(Vector2Int cell)
        {
            foreach (Vector2Int claimed in claims.Values)
            {
                if (Vector2Int.Distance(cell, claimed) < claimRadius) return true;
            }
            return false;
        }

        public void ReleaseClaim(EnemyBrain owner) => claims.Remove(owner);
    }
}
