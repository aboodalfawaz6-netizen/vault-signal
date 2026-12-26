namespace VaultSignal
{
    /// <summary>Oyuncunun son görüldüğü yere koşar. Oyuncu görünürken bu konum her karede güncellenir.</summary>
    public class ChaseState : IState
    {
        private readonly EnemyBrain enemy;
        private readonly WardenStatsSO stats;

        public ChaseState(EnemyBrain enemy, WardenStatsSO stats)
        {
            this.enemy = enemy;
            this.stats = stats;
        }

        public void Enter() { }

        public void Tick()
        {
            enemy.Follower.MoveTo(enemy.LastKnownPosition, stats.ChaseSpeed);
            enemy.LookAtPlayer(); // Yol dolansa bile gözü oyuncuda kalır.
        }

        public void Exit() { }
    }
}
