using System;
using UnityEngine;

namespace VaultSignal
{
    /// <summary>Saldırı tuşunu yakın vuruşa çevirir. Vuruşun kendisini MeleeStrike yapar.</summary>
    public class PlayerAttack : MonoBehaviour
    {
        [SerializeField] private PlayerStatsSO stats;
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private PlayerMotor motor;
        [SerializeField] private MeleeStrike melee;

        private float nextAttackTime;

        /// <summary>Animasyon bunu dinler.</summary>
        public event Action Attacked;

        private void OnEnable() => input.AttackPressed += HandleAttackPressed;
        private void OnDisable() => input.AttackPressed -= HandleAttackPressed;

        // Update yok: yalnızca tuşa basıldığında çalışır.
        private void HandleAttackPressed()
        {
            if (Time.time < nextAttackTime) return;

            nextAttackTime = Time.time + stats.AttackCooldown;
            melee.Strike(motor.Facing, stats.AttackReach, stats.AttackDamage);
            Attacked?.Invoke();
            GameEvents.RaiseSound(SoundId.Swing);
        }
    }
}
