using System.Collections.Generic;
using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Aynı anda kovalayan muhafızlara rol dağıtır. İlk gelen doğrudan üstüne koşar,
    /// diğerleri yanlardan dolaşır. Böylece oyuncu tek bir yöne kaçarak kurtulamaz.
    /// </summary>
    public class SquadCoordinator : MonoBehaviour
    {
        [SerializeField] private GridMap grid;
        [Tooltip("Kuşatan muhafız, oyuncunun bu kadar yanına/arkasına yönelir.")]
        [SerializeField, Min(0f)] private float flankDistance = 3f;
        [Tooltip("Oyuncuya bu kadar yaklaşan herkes dolaşmayı bırakıp saldırır.")]
        [SerializeField, Min(0f)] private float commitDistance = 2.5f;
        [SerializeField, Range(0f, 90f)] private float flankAngle = 60f;

        private readonly List<EnemyBrain> chasers = new List<EnemyBrain>();

        public void Join(EnemyBrain enemy) => chasers.Add(enemy);

        /// <summary>Vurmaya başlayan muhafız öncü olur; arkadan gelenler ona göre yana açılır.</summary>
        public void JoinAsLeader(EnemyBrain enemy) => chasers.Insert(0, enemy);

        public void Leave(EnemyBrain enemy) => chasers.Remove(enemy);

        /// <summary>Bu muhafızın gitmesi gereken nokta. Dolaşacak yer yoksa oyuncunun kendisi.</summary>
        public Vector2 GetApproachPoint(EnemyBrain enemy, Vector2 player)
        {
            int role = chasers.IndexOf(enemy);
            if (role <= 0 || Vector2.Distance(enemy.Position, player) < commitDistance) return player;

            // Öncünün geliş yönünü oyuncunun ötesine uzat; tek sıradakiler sola, çiftler sağa açılır.
            Vector2 leaderDirection = (player - chasers[0].Position).normalized;
            float angle = role % 2 == 1 ? flankAngle : -flankAngle;
            Vector2 point = player + (Vector2)(Quaternion.Euler(0f, 0f, angle) * leaderDirection) * flankDistance;

            bool isReachable = grid.IsWalkable(grid.WorldToCell(point)) && grid.IsLineClear(player, point);
            return isReachable ? point : player;
        }
    }
}
