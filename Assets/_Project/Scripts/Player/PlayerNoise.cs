using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Her adımda ses çıkarır. Koşarken düşmanlar duyar; sızarken yalnızca hafif bir ses çalar.
    /// Adım anını koşu animasyonu (FootstepSound) bildirir.
    /// </summary>
    public class PlayerNoise : MonoBehaviour
    {
        [SerializeField] private PlayerStatsSO stats;
        [SerializeField] private PlayerMotor motor;
        [SerializeField] private FootstepSound footsteps;
        [SerializeField] private ParticleSystem dust;

        private void OnEnable() => footsteps.Stepped += HandleStepped;
        private void OnDisable() => footsteps.Stepped -= HandleStepped;

        private void HandleStepped()
        {
            // Analog çubukla yavaş yürümek de sessizdir: ölçüt tuş değil, gerçek hızdır.
            bool isQuiet = motor.CurrentSpeed <= stats.SneakSpeed + 0.2f;
            GameEvents.RaiseSound(isQuiet ? SoundId.SneakStep : SoundId.Footstep);
            if (isQuiet) return;
            dust.Emit(3);
            GameEvents.RaiseNoise(transform.position, stats.RunNoiseRadius);
        }
    }
}
