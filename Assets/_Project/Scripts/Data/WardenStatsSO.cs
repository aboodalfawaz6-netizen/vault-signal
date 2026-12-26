using UnityEngine;

namespace VaultSignal
{
    /// <summary>Patrol Warden'a özel ayarlar. Ortak olanlar EnemyStatsSO'dan gelir.</summary>
    [CreateAssetMenu(menuName = "Vault Signal/Warden Stats", fileName = "WardenStats")]
    public class WardenStatsSO : EnemyStatsSO
    {
        [Header("Takip")]
        [SerializeField, Min(0f)] private float chaseSpeed = 4f;

        [Tooltip("Oyuncuyu görünce bağırdığında sesin ulaştığı mesafe. 0 = bağırmaz.")]
        [SerializeField, Min(0f)] private float shoutRadius = 9f;
        [Tooltip("İki bağırma arasındaki en kısa süre (sn).")]
        [SerializeField, Min(0f)] private float shoutCooldown = 6f;

        [Header("Yakın saldırı")]
        [Tooltip("Oyuncu bu mesafeye girince saldırı başlar.")]
        [SerializeField, Min(0.1f)] private float attackRange = 1.1f;
        [Tooltip("Vuruşun Warden merkezinden uzaklığı. attackRange'den biraz büyük olmalı.")]
        [SerializeField, Min(0.1f)] private float attackReach = 1.4f;
        [SerializeField, Min(0)] private int attackDamage = 1;
        [Tooltip("Vuruştan önceki uyarı süresi (sn). Oyuncu bu sürede kaçabilir.")]
        [SerializeField, Min(0f)] private float attackWindup = 0.4f;
        [Tooltip("İki vuruş arasındaki süre (sn).")]
        [SerializeField, Min(0.1f)] private float attackCooldown = 1f;

        public float ChaseSpeed => chaseSpeed;
        public float ShoutRadius => shoutRadius;
        public float ShoutCooldown => shoutCooldown;
        public float AttackRange => attackRange;
        public float AttackReach => attackReach;
        public int AttackDamage => attackDamage;
        public float AttackWindup => attackWindup;
        public float AttackCooldown => attackCooldown;
    }
}
