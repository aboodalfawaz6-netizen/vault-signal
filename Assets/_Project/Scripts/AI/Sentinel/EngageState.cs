using UnityEngine;

namespace VaultSignal
{
    /// <summary>Oyuncuyla arasındaki mesafeyi korur ve atışlar arasında bekler.</summary>
    public class EngageState : IState
    {
        private const float BackOffStep = 2f; // Geri çekilirken seçilen noktanın uzaklığı

        private readonly EnemyBrain enemy;
        private readonly SentinelStatsSO stats;

        private float fireTime;

        public bool IsReadyToFire => Time.time >= fireTime;

        public EngageState(EnemyBrain enemy, SentinelStatsSO stats)
        {
            this.enemy = enemy;
            this.stats = stats;
        }

        // Her atıştan sonra buraya dönülür, yani bekleme süresi de burada başlar.
        public void Enter() => fireTime = Time.time + stats.FireCooldown;

        public void Tick()
        {
            enemy.LookAtPlayer();

            float distance = enemy.DistanceToPlayer;
            Vector2 player = enemy.Awareness.LastKnownPosition;

            if (!enemy.Awareness.SeesPlayer || distance > stats.PreferredDistance + stats.DistanceTolerance)
            {
                enemy.Follower.MoveTo(player, stats.CombatSpeed); // Uzak veya görünmüyor: yaklaş.
            }
            else if (distance < stats.PreferredDistance - stats.DistanceTolerance)
            {
                Vector2 retreat = enemy.Follower.FindRetreatPoint(player, BackOffStep);
                enemy.Follower.MoveTo(retreat, stats.CombatSpeed); // Çok yakın: geri çekil.
            }
            else
            {
                enemy.Follower.Stop(); // Mesafe iyi.
            }
        }

        public void Exit() => enemy.Follower.Stop(); // Ateş ederken yürümez.
    }
}
