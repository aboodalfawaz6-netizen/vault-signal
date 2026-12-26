using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Uyarı çizgisini gösterirken hedefe hamle yapar, vurur, sonra kısa süre durup toparlanır.
    /// Hamle sayesinde düz koşan oyuncu kurtulamaz; dash atan veya yön değiştiren kurtulur.
    /// </summary>
    public class AttackState : IState
    {
        private readonly EnemyBrain enemy;
        private readonly WardenStatsSO stats;
        private readonly MeleeStrike melee;
        private readonly TelegraphLine telegraph;
        private readonly SquadCoordinator squad;

        private const float LungeStopFactor = 0.7f; // Menzilin bu kadarına girince yürümeyi keser

        private float strikeTime; // Bir sonraki vuruşun anı

        public AttackState(EnemyBrain enemy, WardenStatsSO stats, MeleeStrike melee, TelegraphLine telegraph, SquadCoordinator squad)
        {
            this.enemy = enemy;
            this.stats = stats;
            this.melee = melee;
            this.telegraph = telegraph;
            this.squad = squad;
        }

        public void Enter()
        {
            squad.JoinAsLeader(enemy);
            enemy.Follower.Stop();
            strikeTime = Time.time + stats.AttackWindup; // İlk vuruş da uyarısız gelmez.
        }

        public void Tick()
        {
            enemy.LookAtPlayer();
            Vector2 direction = enemy.Vision.LookDirection;

            if (Time.time >= strikeTime)
            {
                melee.Strike(direction, stats.AttackReach, stats.AttackDamage);
                enemy.NotifyAttacked();
                GameEvents.RaiseSoundAt(SoundId.Swing, enemy.Position);
                strikeTime = Time.time + stats.AttackCooldown;
            }

            // Uyarı yalnızca vuruştan önceki son "windup" süresinde görünür.
            bool isWindingUp = strikeTime - Time.time <= stats.AttackWindup;
            if (isWindingUp) telegraph.Show(direction, stats.AttackReach);
            else telegraph.Hide();
            Lunge(isWindingUp);
        }

        private void Lunge(bool isWindingUp)
        {
            bool isFar = enemy.DistanceToPlayer > stats.AttackRange * LungeStopFactor;
            float speed = stats.ChaseSpeed * GameSession.Difficulty.ChaseSpeed;
            if (isWindingUp && isFar) enemy.Follower.MoveTo(enemy.Awareness.LastKnownPosition, speed);
            else enemy.Follower.Stop();
        }

        public void Exit()
        {
            squad.Leave(enemy);
            telegraph.Hide();
        }
    }
}
