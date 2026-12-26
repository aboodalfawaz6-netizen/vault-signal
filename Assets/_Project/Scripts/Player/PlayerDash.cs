using System;
using UnityEngine;

namespace VaultSignal
{
    /// <summary>Dash'in ne zaman başlayıp biteceğine karar verir; hareketi PlayerMotor uygular.</summary>
    public class PlayerDash : MonoBehaviour
    {
        [SerializeField] private PlayerStatsSO stats;
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private PlayerMotor motor;

        private InputBuffer buffer;
        private float dashEndTime;
        private float nextDashTime;

        /// <summary>Animasyon ve dash izi bunu dinler.</summary>
        public event Action Dashed;

        public bool IsDashing { get; private set; }

        private void Awake() => buffer = new InputBuffer(stats.DashBufferTime);

        private void OnEnable() => input.DashPressed += HandleDashPressed;

        private void OnDisable()
        {
            input.DashPressed -= HandleDashPressed;
            EndDash(); // Dash ortasında kapanırsa hız takılı kalmasın.
        }

        // Tuşa basılınca dash hemen başlamaz; istek yalnızca kaydedilir.
        private void HandleDashPressed() => buffer.Press(Time.time);

        private void FixedUpdate()
        {
            if (IsDashing)
            {
                if (Time.time >= dashEndTime) EndDash();
                return;
            }

            // Sıra önemli: önce bekleme kontrol edilir. Ters olsaydı TryConsume,
            // bekleme sürerken isteği silerdi ve buffer hiçbir işe yaramazdı.
            if (Time.time >= nextDashTime && buffer.TryConsume(Time.time)) StartDash();
        }

        private void StartDash()
        {
            IsDashing = true;
            dashEndTime = Time.time + stats.DashDuration;
            nextDashTime = dashEndTime + stats.DashCooldown;
            motor.SetVelocityOverride(motor.Facing * stats.DashSpeed);
            Dashed?.Invoke();
            GameEvents.RaiseSound(SoundId.Dash);
        }

        private void EndDash()
        {
            IsDashing = false;
            motor.ClearVelocityOverride();
        }
    }
}
