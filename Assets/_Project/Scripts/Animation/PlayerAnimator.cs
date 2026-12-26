using UnityEngine;

namespace VaultSignal
{
    /// <summary>Oyuncuda olanları Animator'a aktarır. Oyun kuralı içermez; silinse oyun yine çalışır.</summary>
    public class PlayerAnimator : MonoBehaviour
    {
        private const float SpeedDamping = 0.07f; // Yürüyüş ile koşu arasındaki geçiş süresi

        [SerializeField] private Animator animator;
        [SerializeField] private PlayerMotor motor;
        [SerializeField] private PlayerDash dash;
        [SerializeField] private PlayerAttack attack;
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private Health health;

        private void OnEnable()
        {
            dash.Dashed += HandleDashed;
            attack.Attacked += HandleAttacked;
            input.InteractPressed += HandleInteracted;
            health.Damaged += HandleDamaged;
            GameEvents.EnemyTakenDown += HandleTakedown;
            GameEvents.StateChanged += HandleStateChanged;
        }

        private void OnDisable()
        {
            dash.Dashed -= HandleDashed;
            attack.Attacked -= HandleAttacked;
            input.InteractPressed -= HandleInteracted;
            health.Damaged -= HandleDamaged;
            GameEvents.EnemyTakenDown -= HandleTakedown;
            GameEvents.StateChanged -= HandleStateChanged;
        }

        // Hız sürekli değişir, bu yüzden her karede okunur. Diğerleri anlık olaydır: trigger.
        private void Update() => animator.SetFloat(AnimatorParameters.Speed, motor.CurrentSpeed, SpeedDamping, Time.deltaTime);

        private void HandleDashed() => animator.SetTrigger(AnimatorParameters.Dash);
        private void HandleAttacked() => animator.SetTrigger(AnimatorParameters.Attack);
        private void HandleInteracted() => animator.SetTrigger(AnimatorParameters.Interact);
        private void HandleTakedown() => animator.SetTrigger(AnimatorParameters.Takedown);
        private void HandleDamaged(DamageInfo damage) => animator.SetTrigger(AnimatorParameters.Hit);

        private void HandleStateChanged(GameState state)
        {
            bool isEnding = state == GameState.Victory || state == GameState.GameOver;
            if (!isEnding) return;
            // Bitişte oyun zamanı yavaşlar ve durur; son poz yine de tam hızda oynamalı.
            animator.updateMode = AnimatorUpdateMode.UnscaledTime;
            // Son darbe Hit'i de tetikledi; silinmezse ölüm pozunu bölüp ayağa kaldırırdı.
            animator.ResetTrigger(AnimatorParameters.Hit);
            animator.SetTrigger(state == GameState.Victory ? AnimatorParameters.Victory : AnimatorParameters.Death);
        }
    }
}
