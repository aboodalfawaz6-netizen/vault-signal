using System;
using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Sistemlerin birbirini tanımadan haberleştiği merkez.
    /// Kural: OnEnable'da abone ol (+=), OnDisable'da çık (-=).
    /// </summary>
    public static class GameEvents
    {
        public static event Action<GameState> StateChanged;
        public static event Action PauseRequested;
        public static event Action PlayerDied;
        public static event Action MissionCompleted;
        public static event Action HitLanded;
        public static event Action CoreCollected;
        public static event Action<int, int> CoreCountChanged; // toplanan, toplam
        public static event Action<int, int> PlayerHealthChanged; // kalan, en fazla
        public static event Action<EnemyBrain, AlertLevel> EnemyAlertChanged; // tek düşman
        public static event Action<AlertLevel> AlertLevelChanged; // tüm düşmanların en yükseği
        public static event Action<string> PromptChanged; // boş metin = ipucunu gizle
        public static event Action<SoundId> SoundRequested;

        // Bir event'i yalnızca tanımlandığı sınıf tetikleyebilir; dışarıya bu metotları açıyoruz.
        // "?." : hiç abone yoksa event null'dır, bu durumda çağrı atlanır.
        public static void RaiseStateChanged(GameState state) => StateChanged?.Invoke(state);
        public static void RaisePauseRequested() => PauseRequested?.Invoke();
        public static void RaisePlayerDied() => PlayerDied?.Invoke();
        public static void RaiseMissionCompleted() => MissionCompleted?.Invoke();
        public static void RaiseHitLanded() => HitLanded?.Invoke();
        public static void RaiseCoreCollected() => CoreCollected?.Invoke();
        public static void RaiseCoreCountChanged(int collected, int total) => CoreCountChanged?.Invoke(collected, total);
        public static void RaisePlayerHealthChanged(int current, int max) => PlayerHealthChanged?.Invoke(current, max);
        public static void RaiseEnemyAlertChanged(EnemyBrain enemy, AlertLevel level) => EnemyAlertChanged?.Invoke(enemy, level);
        public static void RaiseAlertLevelChanged(AlertLevel level) => AlertLevelChanged?.Invoke(level);
        public static void RaisePromptChanged(string prompt) => PromptChanged?.Invoke(prompt);
        public static void RaiseSound(SoundId sound) => SoundRequested?.Invoke(sound);

        // Projede "domain reload" kapalı: statik alanlar Play'e her girişte sıfırlanmaz.
        // Önceki oturumdan kalan aboneleri bu yüzden kendimiz temizliyoruz.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ClearSubscribers()
        {
            StateChanged = null;
            PauseRequested = null;
            PlayerDied = null;
            MissionCompleted = null;
            HitLanded = null;
            CoreCollected = null;
            CoreCountChanged = null;
            PlayerHealthChanged = null;
            EnemyAlertChanged = null;
            AlertLevelChanged = null;
            PromptChanged = null;
            SoundRequested = null;
        }
    }
}
