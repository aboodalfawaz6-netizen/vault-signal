using UnityEngine;

namespace VaultSignal
{
    /// <summary>Scanner Drone'a özel ayarlar. Ortak olanlar EnemyStatsSO'dan gelir.</summary>
    [CreateAssetMenu(menuName = "Vault Signal/Sentinel Stats", fileName = "SentinelStats")]
    public class SentinelStatsSO : EnemyStatsSO
    {
        [Header("Mesafe koruma")]
        [SerializeField, Min(0f)] private float combatSpeed = 3f;
        [Tooltip("Oyuncuya bu mesafede durmaya çalışır.")]
        [SerializeField, Min(0f)] private float preferredDistance = 4.5f;
        [Tooltip("Bu kadarlık sapma düzeltilmez; yoksa drone sürekli ileri geri oynar.")]
        [SerializeField, Min(0f)] private float distanceTolerance = 1f;

        [Header("Ateş")]
        [SerializeField] private Projectile projectilePrefab;
        [SerializeField, Min(0f)] private float projectileSpeed = 9f;
        [SerializeField, Min(0)] private int projectileDamage = 1;
        [Tooltip("İki atış arasındaki bekleme (sn).")]
        [SerializeField, Min(0f)] private float fireCooldown = 1.2f;
        [Tooltip("Atıştan önce uyarı çizgisinin görünme süresi (sn).")]
        [SerializeField, Min(0f)] private float telegraphTime = 0.7f;
        [Tooltip("Uyarının son bu kadarında nişan kilitlenir; oyuncu yana kaçarsa mermi ıskalar (sn).")]
        [SerializeField, Min(0f)] private float aimLockTime = 0.25f;

        [Header("Kaçış ve alarm")]
        [Tooltip("Can oranı bu değere inince kaçar. 0.5 = yarı can.")]
        [SerializeField, Range(0f, 1f)] private float fleeThreshold = 0.5f;
        [SerializeField, Min(0f)] private float fleeSpeed = 4.5f;
        [SerializeField, Min(0f)] private float fleeDuration = 3f;
        [Tooltip("Bu yarıçaptaki düşmanlar alarmı duyar.")]
        [SerializeField, Min(0f)] private float alarmRadius = 12f;

        public float CombatSpeed => combatSpeed;
        public float PreferredDistance => preferredDistance;
        public float DistanceTolerance => distanceTolerance;
        public Projectile ProjectilePrefab => projectilePrefab;
        public float ProjectileSpeed => projectileSpeed;
        public int ProjectileDamage => projectileDamage;
        public float FireCooldown => fireCooldown;
        public float TelegraphTime => telegraphTime;
        public float AimLockTime => aimLockTime;
        public float FleeThreshold => fleeThreshold;
        public float FleeSpeed => fleeSpeed;
        public float FleeDuration => fleeDuration;
        public float AlarmRadius => alarmRadius;
    }
}
