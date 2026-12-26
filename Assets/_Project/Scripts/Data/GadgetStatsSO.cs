using UnityEngine;

namespace VaultSignal
{
    /// <summary>Oyuncunun araçları ve sessiz etkisizleştirme ayarları.</summary>
    [CreateAssetMenu(menuName = "Vault Signal/Gadget Stats", fileName = "GadgetStats")]
    public class GadgetStatsSO : ScriptableObject
    {
        [Header("EMP")]
        [SerializeField, Min(0.5f)] private float empRadius = 5.5f;
        [Tooltip("Lamba, lazer ve düşmanların devre dışı kalma süresi (sn).")]
        [SerializeField, Min(0.1f)] private float empDuration = 5f;
        [SerializeField, Min(0f)] private float empCooldown = 1f;

        [Header("Ses yemi")]
        [SerializeField, Min(0.5f)] private float decoyRange = 6f;
        [SerializeField, Min(0.1f)] private float decoySpeed = 11f;
        [Tooltip("Yemin sesini bu uzaklıktaki düşmanlar duyar.")]
        [SerializeField, Min(0.5f)] private float decoyNoiseRadius = 8f;

        [Header("Sessiz etkisizleştirme")]
        [SerializeField, Min(0.1f)] private float takedownReach = 1.5f;
        [Tooltip("Düşmanın arkasındaki bu açının içinde olmalısın. 140 = arka yarının çoğu.")]
        [SerializeField, Range(10f, 180f)] private float takedownAngle = 140f;

        public float EmpRadius => empRadius;
        public float EmpDuration => empDuration;
        public float EmpCooldown => empCooldown;
        public float DecoyRange => decoyRange;
        public float DecoySpeed => decoySpeed;
        public float DecoyNoiseRadius => decoyNoiseRadius;
        public float TakedownReach => takedownReach;
        public float TakedownAngle => takedownAngle;
    }
}
