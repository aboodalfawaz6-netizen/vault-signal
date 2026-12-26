using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Bir vuruşun verisi. İleride yeni bilgi eklemek gerekirse
    /// yalnızca bu struct değişir, TakeDamage'in imzası aynı kalır.
    /// </summary>
    public readonly struct DamageInfo
    {
        public readonly int Amount;
        public readonly Vector2 Direction; // Vuranın hedefe doğru yönü

        public DamageInfo(int amount, Vector2 direction)
        {
            Amount = amount;
            Direction = direction;
        }
    }
}
