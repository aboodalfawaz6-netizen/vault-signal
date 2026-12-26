using UnityEngine;

namespace VaultSignal
{
    /// <summary>Durur, uyarı çizgisini gösterir ve vurur. Menzilde kaldıkça tekrarlar.</summary>
    public class AttackState : IState
    {
        private readonly EnemyBrain enemy;
        private readonly WardenStatsSO stats;
        private readonly MeleeStrike melee;
        private readonly TelegraphLine telegraph;

        private float strikeTime; // Bir sonraki vuruşun anı

        public AttackState(EnemyBrain enemy, WardenStatsSO stats, MeleeStrike melee, TelegraphLine telegraph)
        {
            this.enemy = enemy;
            this.stats = stats;
            this.melee = melee;
            this.telegraph = telegraph;
        }

        public void Enter()
        {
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
                GameEvents.RaiseSound(SoundId.Swing);
                strikeTime = Time.time + stats.AttackCooldown;
            }

            // Uyarı yalnızca vuruştan önceki son "windup" süresinde görünür.
            bool isWindingUp = strikeTime - Time.time <= stats.AttackWindup;
            if (isWindingUp) telegraph.Show(direction, stats.AttackReach);
            else telegraph.Hide();
        }

        public void Exit() => telegraph.Hide();
    }
}
