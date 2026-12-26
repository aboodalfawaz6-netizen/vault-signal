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

        [Header("Fark etme")]
        [Tooltip("Tam ışıktaki oyuncuyu dibindeyken fark etme süresi (sn).")]
        [SerializeField, Min(0.01f)] private float nearDetectionTime = 0.15f;
        [Tooltip("Menzilin ucundayken fark etme süresi (sn).")]
        [SerializeField, Min(0.01f)] private float farDetectionTime = 1.5f;
        [Tooltip("Oyuncu görünmezken şüphenin saniyede azalması.")]
        [SerializeField, Min(0f)] private float detectionDecay = 0.35f;
        [Tooltip("Şüphe bu düzeyi geçince bakmaya gider (0-1).")]
        [SerializeField, Range(0f, 1f)] private float suspicionThreshold = 0.5f;
        [Tooltip("EMP etkisi bu sayıyla çarpılır. Drone 1, zırhlı muhafız daha az.")]
        [SerializeField, Range(0f, 1f)] private float empSensitivity = 1f;

        [Header("Devriye ve arama")]
        [Tooltip("Devriye noktasında bekleme (sn).")]
        [SerializeField, Min(0f)] private float patrolWaitTime = 1f;
        [Tooltip("Oyuncu gözden kaybolduktan ne kadar sonra takip bırakılır (sn).")]
        [SerializeField, Min(0f)] private float loseSightTime = 0.6f;
        [Tooltip("Arama hızı. Devriyeden biraz hızlı.")]
        [SerializeField, Min(0f)] private float searchSpeed = 2.6f;

        [Tooltip("Aranan yerlerde geçirilen toplam süre (sn).")]
        [SerializeField, Min(0f)] private float searchDuration = 3f;

        public int MaxHealth => maxHealth;
        public float MoveSpeed => moveSpeed;
        public float TurnSpeed => turnSpeed;
        public float ViewRange => viewRange;
        public float ViewAngle => viewAngle;
        public float NearDetectionTime => nearDetectionTime;
        public float FarDetectionTime => farDetectionTime;
        public float DetectionDecay => detectionDecay;
        public float SuspicionThreshold => suspicionThreshold;
        public float EmpSensitivity => empSensitivity;
        public float PatrolWaitTime => patrolWaitTime;
        public float LoseSightTime => loseSightTime;
        public float SearchSpeed => searchSpeed;
        public float SearchDuration => searchDuration;
    }
}
