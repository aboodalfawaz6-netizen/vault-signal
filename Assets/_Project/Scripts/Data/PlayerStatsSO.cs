using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Oyuncunun ayar değerleri. Yalnızca okunur; anlık durum (hız, bekleme) burada tutulmaz.
    /// </summary>
    [CreateAssetMenu(menuName = "Vault Signal/Player Stats", fileName = "PlayerStats")]
    public class PlayerStatsSO : ScriptableObject
    {
        [Header("Hareket")]
        [SerializeField, Min(0f)] private float maxSpeed = 5f;
        [Tooltip("Durgun halden tam hıza çıkma süresi (sn).")]
        [SerializeField, Min(0.01f)] private float accelerationTime = 0.12f;
        [Tooltip("Tam hızdan durma süresi (sn).")]
        [SerializeField, Min(0.01f)] private float decelerationTime = 0.08f;
        [Tooltip("X: hızlanmanın ne kadarı bitti (0-1). Y: maxSpeed'in ne kadarı kullanılır (0-1).")]
        [SerializeField] private AnimationCurve speedCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        [Header("Dash")]
        [SerializeField, Min(0f)] private float dashSpeed = 16f;
        [SerializeField, Min(0.02f)] private float dashDuration = 0.15f;
        [Tooltip("Dash bittikten sonra yenisi için bekleme (sn).")]
        [SerializeField, Min(0f)] private float dashCooldown = 0.5f;
        [Tooltip("Erken basılan dash tuşu bu süre boyunca hatırlanır (sn).")]
        [SerializeField, Min(0f)] private float dashBufferTime = 0.15f;

        [Header("Savaş")]
        [SerializeField, Min(1)] private int maxHealth = 5;
        [SerializeField, Min(0)] private int attackDamage = 1;
        [Tooltip("Vuruşun oyuncu merkezinden uzaklığı.")]
        [SerializeField, Min(0.1f)] private float attackReach = 1.3f;
        [SerializeField, Min(0f)] private float attackCooldown = 0.35f;

        public float MaxSpeed => maxSpeed;
        public float AccelerationTime => accelerationTime;
        public float DecelerationTime => decelerationTime;
        public AnimationCurve SpeedCurve => speedCurve;
        public float DashSpeed => dashSpeed;
        public float DashDuration => dashDuration;
        public float DashCooldown => dashCooldown;
        public float DashBufferTime => dashBufferTime;
        public int MaxHealth => maxHealth;
        public int AttackDamage => attackDamage;
        public float AttackReach => attackReach;
        public float AttackCooldown => attackCooldown;
    }
}
