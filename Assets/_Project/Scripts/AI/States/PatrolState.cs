using UnityEngine;

namespace VaultSignal
{
    /// <summary>Rotadaki noktaları sırayla gezer, her noktada biraz bekler. İki düşman da kullanır.</summary>
    public class PatrolState : IState
    {
        private readonly EnemyBrain enemy;
        private readonly EnemyStatsSO stats;
        private readonly PatrolRoute route;

        private int pointIndex; // Sıfırlanmaz: takipten dönünce kaldığı noktadan devam eder.
        private float waited;

        public PatrolState(EnemyBrain enemy, EnemyStatsSO stats, PatrolRoute route)
        {
            this.enemy = enemy;
            this.stats = stats;
            this.route = route;
        }

        public void Enter() => waited = 0f;

        public void Tick()
        {
            enemy.Follower.MoveTo(route.GetPoint(pointIndex), stats.MoveSpeed);

            if (enemy.Follower.IsMoving)
            {
                enemy.LookAlongPath();
                return;
            }

            // Noktaya vardı: bekle, sonra sıradaki noktaya geç.
            waited += Time.deltaTime;
            if (waited < stats.PatrolWaitTime) return;

            waited = 0f;
            pointIndex = (pointIndex + 1) % route.Count; // Son noktadan sonra başa döner.
        }

        public void Exit() { }
    }
}
