using UnityEngine;

namespace VaultSignal
{
    /// <summary>Warden ve Drone'da olanları Animator'a aktarır. Drone'un klipleri AnimatorOverrideController'dadır.</summary>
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

        // Gerçek hız verilir: blend tree yavaş yürüyüş ile koşu arasını kendisi harmanlar.
        private void Update()
        {
            animator.SetFloat(AnimatorParameters.Speed, brain.Follower.CurrentSpeed, 0.12f, Time.deltaTime);
            animator.SetBool(AnimatorParameters.Stunned, brain.IsDisrupted);
        }

        private void HandleAttacked() => animator.SetTrigger(AnimatorParameters.Attack);
        private void HandleDamaged(DamageInfo damage) => animator.SetTrigger(AnimatorParameters.Hit);
    }
}
