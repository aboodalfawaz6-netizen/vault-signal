using UnityEngine;

namespace VaultSignal
{
    /// <summary>Alarm verir, sonra müttefikine veya oyuncudan uzağa kaçar.</summary>
    public class FleeState : IState
    {
        private const float RetreatStep = 3f; // Müttefik yoksa her seferinde bu kadar uzaklaşır

        private readonly EnemyBrain enemy;
        private readonly SentinelStatsSO stats;
        private readonly AlarmEmitter alarm;

        private float endTime;
        private Vector2 destination;

        /// <summary>Daha önce kaçtı mı? Can düşük kaldığı için bu olmadan sonsuza dek kaçardı.</summary>
        public bool HasFled { get; private set; }
        public bool IsFinished => Time.time >= endTime;

        public FleeState(EnemyBrain enemy, SentinelStatsSO stats, AlarmEmitter alarm)
        {
            this.enemy = enemy;
            this.stats = stats;
            this.alarm = alarm;
        }

        public void Enter()
        {
            HasFled = true;
            endTime = Time.time + stats.FleeDuration;

            bool hasAlly = alarm.Raise(enemy.Awareness.LastKnownPosition, stats.AlarmRadius, out Vector2 allyPosition);
            destination = hasAlly ? allyPosition : FindRetreatPoint();
        }

        public void Tick()
        {
            enemy.Follower.MoveTo(destination, stats.FleeSpeed);
            enemy.LookAlongPath(); // Arkasını döner; oyuncu için saldırı fırsatı.

            // Vardı ama süre bitmedi: oyuncudan uzaklaşmaya devam et.
            if (!enemy.Follower.IsMoving) destination = FindRetreatPoint();
        }

        private Vector2 FindRetreatPoint()
        {
            return enemy.Follower.FindRetreatPoint(enemy.Awareness.LastKnownPosition, RetreatStep);
        }

        public void Exit() { }
    }
}
