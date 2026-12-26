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
            var squad = FindFirstObjectByType<SquadCoordinator>();
            var chase = new ChaseState(this, stats, squad);
            var attack = new AttackState(this, stats, melee, telegraph, squad);

            machine.AddTransition(patrol, chase, () => Awareness.SeesPlayer);
            machine.AddTransition(patrol, search, () => Awareness.IsAlerted);

            machine.AddTransition(chase, attack, () => Awareness.SeesPlayer && DistanceToPlayer <= stats.AttackRange);
            machine.AddTransition(chase, search, () => Awareness.HasLostPlayer);

            machine.AddTransition(attack, chase, () => !Awareness.SeesPlayer || DistanceToPlayer > stats.AttackRange * LeaveRangeFactor);

            machine.AddTransition(search, chase, () => Awareness.SeesPlayer);
            machine.AddTransition(search, patrol, () => search.IsFinished);
        }
    }
}
