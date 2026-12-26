using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Tüm düşmanların ortak ayarları. "abstract": tek başına asset'i olmaz,
    /// WardenStatsSO ve SentinelStatsSO bundan türer.
    /// </summary>
    public abstract class EnemyStatsSO : ScriptableObject
    {
        [Header("Can")]
        [SerializeField, Min(1)] private int maxHealth = 3;

        [Header("Hareket")]
        [Tooltip("Devriye ve arama hızı.")]
        [SerializeField, Min(0f)] private float moveSpeed = 2f;
        [Tooltip("Saniyede kaç derece dönebilir.")]
        [SerializeField, Min(0f)] private float turnSpeed = 360f;

        [Header("Görüş")]
        [SerializeField, Min(0f)] private float viewRange = 6f;
        [Tooltip("Görüş konisinin toplam açısı. 90 = her iki yana 45 derece.")]
        [SerializeField, Range(0f, 360f)] private float viewAngle = 90f;

        [Header("Devriye ve arama")]
        [Tooltip("Devriye noktasında bekleme (sn).")]
        [SerializeField, Min(0f)] private float patrolWaitTime = 1f;
        [Tooltip("Oyuncu gözden kaybolduktan ne kadar sonra takip bırakılır (sn).")]
        [SerializeField, Min(0f)] private float loseSightTime = 0.6f;
        [Tooltip("Son görülen yerde etrafa bakma süresi (sn).")]
        [SerializeField, Min(0f)] private float searchDuration = 3f;

        public int MaxHealth => maxHealth;
        public float MoveSpeed => moveSpeed;
        public float TurnSpeed => turnSpeed;
        public float ViewRange => viewRange;
        public float ViewAngle => viewAngle;
        public float PatrolWaitTime => patrolWaitTime;
        public float LoseSightTime => loseSightTime;
        public float SearchDuration => searchDuration;
    }
}
