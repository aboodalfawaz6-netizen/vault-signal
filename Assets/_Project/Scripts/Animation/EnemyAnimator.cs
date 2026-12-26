using UnityEngine;

namespace VaultSignal
{
    /// <summary>Warden ve Drone'da olanları Animator'a aktarır. Animasyonları AnimatorOverrideController seçer.</summary>
    public class EnemyAnimator : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private EnemyBrain brain;

        private void OnEnable()
        {
            brain.Attacked += HandleAttacked;
            brain.Health.Damaged += HandleDamaged;
        }

        private void OnDisable()
        {
            brain.Attacked -= HandleAttacked;
            brain.Health.Damaged -= HandleDamaged;
        }

        private void Update()
        {
            animator.SetFloat(AnimatorParameters.Speed, brain.Follower.IsMoving ? 1f : 0f);
        }

        private void HandleAttacked() => animator.SetTrigger(AnimatorParameters.Attack);
        private void HandleDamaged(DamageInfo damage) => animator.SetTrigger(AnimatorParameters.Hit);
    }
}
