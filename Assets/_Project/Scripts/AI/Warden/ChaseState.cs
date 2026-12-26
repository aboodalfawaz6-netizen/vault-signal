using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Oyuncunun son görüldüğü yere koşar. Nereden yaklaşacağını SquadCoordinator söyler:
    /// tek başınaysa düz gider, ekip varsa bazıları yandan dolaşır.
    /// </summary>
    public class ChaseState : IState
    {
        private readonly EnemyBrain enemy;
        private readonly WardenStatsSO stats;
        private readonly SquadCoordinator squad;
        private float nextShoutTime;

        public ChaseState(EnemyBrain enemy, WardenStatsSO stats, SquadCoordinator squad)
        {
            this.enemy = enemy;
            this.stats = stats;
            this.squad = squad;
        }

        public void Enter()
        {
            squad.Join(enemy);
            Shout();
        }

        // Bağırma da bir sestir: yakındaki muhafızlar duyar ve bakmaya gelir. Duvarlar onu da boğar.
        private void Shout()
        {
            if (Time.time < nextShoutTime) return;
            nextShoutTime = Time.time + stats.ShoutCooldown;
            GameEvents.RaiseNoise(enemy.Position, stats.ShoutRadius);
        }

        public void Tick()
        {
            enemy.Follower.MoveTo(squad.GetApproachPoint(enemy, enemy.Awareness.LastKnownPosition), stats.ChaseSpeed * GameSession.Difficulty.ChaseSpeed);
            enemy.LookAtPlayer(); // Yol dolansa bile gözü oyuncuda kalır.
        }

        public void Exit() => squad.Leave(enemy);
    }
}
