using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Scanner Drone: mesafesini korur, uyarı verip ateş eder, canı azalınca alarm verip kaçar.
    /// Bu sınıf yalnızca durumları ve aralarındaki geçiş kurallarını tanımlar.
    /// </summary>
    public class SentinelBrain : EnemyBrain
    {
        [SerializeField] private SentinelStatsSO stats;
        [SerializeField] private TelegraphLine telegraph;
        [SerializeField] private AlarmEmitter alarm;

        protected override EnemyStatsSO Stats => stats;

        protected override void BuildStateMachine()
        {
            var engage = new EngageState(this, stats);
            var aim = new TelegraphState(this, stats, telegraph);
            var flee = new FleeState(this, stats, alarm);

            // İlk sırada: ne yaparsa yapsın, canı azalınca önce kaçar (yalnızca bir kez).
            machine.AddTransitionFromAny(flee, () => !flee.HasFled && Health.Fraction <= stats.FleeThreshold);
            machine.AddTransition(flee, engage, () => flee.IsFinished);

            machine.AddTransition(patrol, engage, () => Awareness.SeesPlayer);
            machine.AddTransition(patrol, search, () => Awareness.IsAlerted);

            machine.AddTransition(engage, aim, () => Awareness.SeesPlayer && engage.IsReadyToFire);
            machine.AddTransition(engage, search, () => Awareness.HasLostPlayer);
            machine.AddTransition(aim, engage, () => aim.IsFinished);

            machine.AddTransition(search, engage, () => Awareness.SeesPlayer);
            machine.AddTransition(search, patrol, () => search.IsFinished);
        }
    }
}
