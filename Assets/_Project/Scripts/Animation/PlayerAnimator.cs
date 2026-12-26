using UnityEngine;

namespace VaultSignal
{
    /// <summary>Oyuncuda olanları Animator'a aktarır. Oyun kuralı içermez; silinse oyun yine çalışır.</summary>
    public class PlayerAnimator : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private PlayerMotor motor;
        [SerializeField] private PlayerDash dash;
        [SerializeField] private PlayerAttack attack;
        [SerializeField] private Health health;

        private void OnEnable()
        {
            dash.Dashed += HandleDashed;
            attack.Attacked += HandleAttacked;
            health.Damaged += HandleDamaged;
        }

        private void OnDisable()
        {
            dash.Dashed -= HandleDashed;
            attack.Attacked -= HandleAttacked;
            health.Damaged -= HandleDamaged;
        }

        // Hız sürekli değişir, bu yüzden her karede okunur. Diğerleri anlık olaydır: trigger.
        private void Update() => animator.SetFloat(AnimatorParameters.Speed, motor.CurrentSpeed);

        private void HandleDashed() => animator.SetTrigger(AnimatorParameters.Dash);
        private void HandleAttacked() => animator.SetTrigger(AnimatorParameters.Attack);
        private void HandleDamaged(DamageInfo damage) => animator.SetTrigger(AnimatorParameters.Hit);
    }
}
