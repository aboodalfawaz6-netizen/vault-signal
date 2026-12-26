using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Önce oyuncunun son bilinen yerine gider. Orada yoksa SuspicionMap'e "en olası yer neresi?"
    /// diye sorar ve süre bitene kadar oraları gezer. İki düşman da kullanır.
    /// </summary>
    public class SearchState : IState
    {
        private const float LookTime = 0.8f;  // Varınca etrafa bakma süresi
        private const float LookStep = 110f;  // Bakarken dönülen açı

        private readonly EnemyBrain enemy;
        private readonly EnemyStatsSO stats;
        private readonly SuspicionMap map;
        private Vector2 clue;        // Peşinde olunan son ipucu
        private Vector2 destination;
        private float searched;
        private float lookUntil;
        private bool hasReachedClue;
        private bool hasArrived;
        private Vector2 lookDirection;

        public bool IsFinished => searched >= stats.SearchDuration;

        public SearchState(EnemyBrain enemy, EnemyStatsSO stats, SuspicionMap map)
        {
            this.enemy = enemy;
            this.stats = stats;
            this.map = map;
        }

        public void Enter() => FollowClue();

        public void Tick()
        {
            // Yeni ses veya alarm: aramaya oradan baştan başla.
            if (enemy.Awareness.LastKnownPosition != clue) FollowClue();

            map.ClearSeenCells(enemy.Vision);
            if (hasReachedClue) searched += Time.deltaTime; // Süre, ipucuna ilk varışta işlemeye başlar.
            enemy.Follower.MoveTo(destination, stats.SearchSpeed);
            if (enemy.Follower.IsMoving)
            {
                enemy.LookAlongPath();
                return;
            }
            hasReachedClue = true;
            LookAround();
        }

        private void FollowClue()
        {
            clue = enemy.Awareness.LastKnownPosition;
            destination = clue;
            searched = 0f;
            hasReachedClue = false;
            hasArrived = false;
            map.Report(clue);
        }

        private void LookAround()
        {
            if (!hasArrived)
            {
                hasArrived = true;
                lookUntil = Time.time + LookTime;
                lookDirection = Quaternion.Euler(0f, 0f, LookStep) * enemy.Vision.LookDirection;
            }
            enemy.Vision.TurnTowards(lookDirection);
            if (Time.time < lookUntil) return;

            hasArrived = false;
            // Harita, başka bir muhafızın gittiği yeri vermez: ekip alanı paylaşarak tarar.
            if (map.TryClaimBestCell(enemy, out Vector2 next)) destination = next;
        }

        public void Exit()
        {
            map.ReleaseClaim(enemy);
            // Alarm değerlendirildi; silinmezse devriyeye döner dönmez yeniden aramaya başlardı.
            enemy.Awareness.ClearAlert();
        }
    }
}
