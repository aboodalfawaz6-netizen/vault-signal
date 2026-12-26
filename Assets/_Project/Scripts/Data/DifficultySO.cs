using UnityEngine;

namespace VaultSignal
{
    /// <summary>Bir zorluk düzeyi. Kod değişmeden yeni düzey eklenebilir: yeni asset yeterlidir.</summary>
    [CreateAssetMenu(menuName = "Vault Signal/Difficulty", fileName = "Difficulty")]
    public class DifficultySO : ScriptableObject
    {
        [SerializeField] private string displayName = "Ajan";
        [SerializeField, TextArea] private string description;
        [Tooltip("Düşmanların fark etme hızı çarpanı. 2 = iki kat hızlı.")]
        [SerializeField, Range(0.25f, 3f)] private float detectionSpeed = 1f;
        [Tooltip("Muhafızların kovalama hızı çarpanı.")]
        [SerializeField, Range(0.5f, 2f)] private float chaseSpeed = 1f;
        [SerializeField, Min(1)] private int playerHealth = 5;
        [SerializeField, Min(0)] private int empCharges = 2;
        [SerializeField, Min(0)] private int decoyCharges = 2;
        [Tooltip("Son sektörde kilitlenmeden önce kaçış süresi (sn).")]
        [SerializeField, Min(10f)] private float escapeTime = 50f;
        [SerializeField, Min(0.1f)] private float scoreMultiplier = 1f;

        public string DisplayName => displayName;
        public string Description => description;
        public float DetectionSpeed => detectionSpeed;
        public float ChaseSpeed => chaseSpeed;
        public int PlayerHealth => playerHealth;
        public int EmpCharges => empCharges;
        public int DecoyCharges => decoyCharges;
        public float EscapeTime => escapeTime;
        public float ScoreMultiplier => scoreMultiplier;
    }
}
