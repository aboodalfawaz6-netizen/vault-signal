using UnityEngine;

namespace VaultSignal
{
    /// <summary>Oyuncunun son bilinen yerine gider ve bir süre etrafa bakar. İki düşman da kullanır.</summary>
    public class SearchState : IState
    {
        private const float LookInterval = 0.7f; // Kaç saniyede bir başka yöne bakar
        private const float LookStep = 120f;     // Her seferinde kaç derece döner

        private readonly EnemyBrain enemy;
        private readonly EnemyStatsSO stats;

        private float searched;
        private float nextLookTime;
        private Vector2 lookDirection;

        public bool IsFinished => searched >= stats.SearchDuration;

        public SearchState(EnemyBrain enemy, EnemyStatsSO stats)
        {
            this.enemy = enemy;
            this.stats = stats;
        }

        public void Enter()
        {
            searched = 0f;
            nextLookTime = Time.time + LookInterval;
            lookDirection = enemy.LastKnownPosition - enemy.Position; // İlk bakış, şüpheli yöne.
        }

        public void Tick()
        {
            // Yeni alarm gelirse LastKnownPosition değişir ve düşman kendiliğinden oraya yönelir.
            enemy.Follower.MoveTo(enemy.LastKnownPosition, stats.MoveSpeed);

            if (enemy.Follower.IsMoving)
            {
                searched = 0f; // Süre, varınca başlar.
                lookDirection = enemy.Follower.Direction;
                nextLookTime = Time.time + LookInterval;
                enemy.LookAlongPath();
                return;
            }

            searched += Time.deltaTime;
            LookAround();
        }

        private void LookAround()
        {
            if (Time.time >= nextLookTime)
            {
                nextLookTime = Time.time + LookInterval;
                lookDirection = Quaternion.Euler(0f, 0f, LookStep) * lookDirection;
            }

            enemy.Vision.TurnTowards(lookDirection);
        }

        // Alarm değerlendirildi; silinmezse devriyeye döner dönmez yeniden aramaya başlardı.
        public void Exit() => enemy.ClearAlert();
    }
}
