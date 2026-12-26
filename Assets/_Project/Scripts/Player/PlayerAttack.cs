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
        [SerializeField] private StealthTakedown takedown;
        [Tooltip("Savrulan bıçağın bıraktığı ışık izi.")]
        [SerializeField] private GameObject slashPrefab;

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
            // Arkasından yakalanan habersiz düşman tek hamlede etkisizleşir; normal vuruş gerekmez.
            if (takedown.TryExecute()) return;

            melee.Strike(motor.Facing, stats.AttackReach, stats.AttackDamage);
            Instantiate(slashPrefab, transform.position, Quaternion.LookRotation(Vector3.forward, motor.Facing), transform);
            Attacked?.Invoke();
            GameEvents.RaiseSound(SoundId.Swing);
        }
    }
}
