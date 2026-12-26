using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Oyunun hangi durumda olduğunu bilen ve değiştirebilen tek sınıf.
    /// Her sahnede bir tane bulunur; sahne yenilenince oyun başlangıç durumuna döner.
    /// </summary>
    public class GameStateManager : MonoBehaviour
    {
        [Tooltip("Bu sahne hangi durumda başlar? Menü sahnesi: MainMenu, sektörler: Playing.")]
        [SerializeField] private GameState startingState = GameState.Playing;

        public GameState Current { get; private set; }

        private void OnEnable()
        {
            GameEvents.PauseRequested += TogglePause;
            GameEvents.PlayerDied += HandlePlayerDied;
            GameEvents.MissionFailed += HandleMissionFailed;
            GameEvents.MissionCompleted += HandleMissionCompleted;
        }

        private void OnDisable()
        {
            GameEvents.PauseRequested -= TogglePause;
            GameEvents.PlayerDied -= HandlePlayerDied;
            GameEvents.MissionFailed -= HandleMissionFailed;
            GameEvents.MissionCompleted -= HandleMissionCompleted;
        }

        // Start, sahnedeki tüm OnEnable'lardan sonra çalışır; böylece ilk duyuruyu herkes duyar.
        private void Start() => SetState(startingState);

        /// <summary>Esc/Start tuşu ve menüdeki "Devam" butonu bunu çağırır.</summary>
        public void TogglePause()
        {
            TryChangeState(Current == GameState.Paused ? GameState.Playing : GameState.Paused);
        }

        private void HandlePlayerDied() => TryChangeState(GameState.GameOver);
        private void HandleMissionFailed(string reason) => TryChangeState(GameState.GameOver);
        private void HandleMissionCompleted() => TryChangeState(GameState.Victory);

        private void TryChangeState(GameState next)
        {
            if (IsAllowed(Current, next)) SetState(next);
        }

        // İzin verilen geçişler. Örnek: GameOver iken Pause açılamaz, öldükten sonra kazanılamaz.
        // Menüye dönüş ve Restart burada yok, çünkü onlar yeni bir sahne yükler.
        private static bool IsAllowed(GameState from, GameState to)
        {
            switch (from)
            {
                case GameState.Playing:
                    return to == GameState.Paused || to == GameState.Victory || to == GameState.GameOver;
                case GameState.Paused:
                    return to == GameState.Playing;
                default:
                    return false;
            }
        }

        private void SetState(GameState next)
        {
            Current = next;
            GameEvents.RaiseStateChanged(next);
        }
    }
}
