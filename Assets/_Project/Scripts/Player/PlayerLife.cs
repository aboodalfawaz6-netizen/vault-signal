using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Oyuncunun canını başlatır, değişimini ve ölümünü oyuna duyurur.
    /// Health bunu yapamaz, çünkü onu düşmanlar da kullanıyor.
    /// </summary>
    public class PlayerLife : MonoBehaviour
    {
        [SerializeField] private PlayerStatsSO stats;
        [SerializeField] private Health health;

        private void Awake() => health.Initialize(stats.MaxHealth);

        private void OnEnable()
        {
            health.Damaged += HandleDamaged;
            health.Died += HandleDied;
        }

        private void OnDisable()
        {
            health.Damaged -= HandleDamaged;
            health.Died -= HandleDied;
        }

        private void Start() => AnnounceHealth(); // HUD ilk değeri buradan alır.

        private void HandleDamaged(DamageInfo damage)
        {
            AnnounceHealth();
            GameEvents.RaiseSound(SoundId.PlayerHurt);
        }

        private void AnnounceHealth() => GameEvents.RaisePlayerHealthChanged(health.Current, health.Max);

        private void HandleDied() => GameEvents.RaisePlayerDied(); // GameStateManager → GameOver
    }
}
