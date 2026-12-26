using UnityEngine;

namespace VaultSignal
{
    /// <summary>Uyarı çizgisiyle nişan alır, sürenin sonunda tek mermi atar.</summary>
    public class TelegraphState : IState
    {
        private readonly EnemyBrain enemy;
        private readonly SentinelStatsSO stats;
        private readonly TelegraphLine telegraph;

        private float fireTime;

        public bool IsFinished { get; private set; }

        public TelegraphState(EnemyBrain enemy, SentinelStatsSO stats, TelegraphLine telegraph)
        {
            this.enemy = enemy;
            this.stats = stats;
            this.telegraph = telegraph;
        }

        public void Enter()
        {
            IsFinished = false;
            fireTime = Time.time + stats.TelegraphTime;
        }

        public void Tick()
        {
            // Son "aimLockTime" içinde nişan artık dönmez: oyuncunun kaçma penceresi budur.
            if (Time.time < fireTime - stats.AimLockTime) enemy.LookAtPlayer();

            Vector2 aim = enemy.Vision.LookDirection;
            telegraph.Show(aim, stats.ViewRange);

            if (Time.time < fireTime) return;

            Fire(aim);
            IsFinished = true; // Brain bir sonraki karede Engage'e geçirir.
        }

        private void Fire(Vector2 direction)
        {
            Projectile projectile = Object.Instantiate(stats.ProjectilePrefab, enemy.Position, Quaternion.identity);
            projectile.Launch(direction, stats.ProjectileSpeed, stats.ProjectileDamage);
            enemy.NotifyAttacked();
            GameEvents.RaiseSoundAt(SoundId.Shot, enemy.Position);
        }

        public void Exit() => telegraph.Hide();
    }
}
