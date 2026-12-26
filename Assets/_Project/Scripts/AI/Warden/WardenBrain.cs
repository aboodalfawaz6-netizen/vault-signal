using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Patrol Warden: devriye gezer, görünce kovalar, yakınsa vurur, kaybederse arar.
    /// Bu sınıf yalnızca durumları ve aralarındaki geçiş kurallarını tanımlar.
    /// </summary>
    public class WardenBrain : EnemyBrain
    {
        // Saldırıdan çıkış mesafesi girişten büyük. Eşit olsaydı oyuncu tam sınırdayken
        // düşman her karede Chase ile Attack arasında gidip gelirdi.
        private const float LeaveRangeFactor = 1.3f;

        [SerializeField] private WardenStatsSO stats;
        [SerializeField] private MeleeStrike melee;
        [SerializeField] private TelegraphLine telegraph;

        protected override EnemyStatsSO Stats => stats;

        protected override void BuildStateMachine()
        {
            var chase = new ChaseState(this, stats);
            var attack = new AttackState(this, stats, melee, telegraph);

            machine.AddTransition(patrol, chase, () => SeesPlayer);
            machine.AddTransition(patrol, search, () => IsAlerted);

            machine.AddTransition(chase, attack, () => SeesPlayer && DistanceToPlayer <= stats.AttackRange);
            machine.AddTransition(chase, search, () => HasLostPlayer);

            machine.AddTransition(attack, chase, () => !SeesPlayer || DistanceToPlayer > stats.AttackRange * LeaveRangeFactor);

            machine.AddTransition(search, chase, () => SeesPlayer);
            machine.AddTransition(search, patrol, () => search.IsFinished);
        }
    }
}
