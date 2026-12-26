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
        public static event Action<SoundId, Vector2> SoundRequestedAt; // dünyadaki bir noktadan gelen ses
        public static event Action<Vector2, float> NoiseMade;      // konum, duyulma yarıçapı
        public static event Action<Vector2, float, float> EmpFired; // merkez, yarıçap, süre
        public static event Action<float> VisibilityChanged;       // 0 = karanlıkta, 1 = tam ışıkta
        public static event Action<int> EmpChargesChanged;
        public static event Action<int> DecoyChargesChanged;
        public static event Action EmpCellCollected;
        public static event Action IntelCollected;
        public static event Action EnemyTakenDown;                 // arkadan, sessizce
        public static event Action LockdownStarted;
        public static event Action<float> LockdownTimeChanged;     // kalan saniye
        public static event Action<string> MissionFailed;          // kaybetme nedeni
        public static event Action<string> MessageShown;           // kısa bilgi yazısı
        public static event Action DebugViewToggled;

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
        public static void RaiseSoundAt(SoundId sound, Vector2 position) => SoundRequestedAt?.Invoke(sound, position);
        public static void RaiseNoise(Vector2 position, float radius) => NoiseMade?.Invoke(position, radius);
        public static void RaiseEmpFired(Vector2 center, float radius, float duration) => EmpFired?.Invoke(center, radius, duration);
        public static void RaiseVisibilityChanged(float visibility) => VisibilityChanged?.Invoke(visibility);
        public static void RaiseEmpChargesChanged(int charges) => EmpChargesChanged?.Invoke(charges);
        public static void RaiseDecoyChargesChanged(int charges) => DecoyChargesChanged?.Invoke(charges);
        public static void RaiseEmpCellCollected() => EmpCellCollected?.Invoke();
        public static void RaiseIntelCollected() => IntelCollected?.Invoke();
        public static void RaiseEnemyTakenDown() => EnemyTakenDown?.Invoke();
        public static void RaiseLockdownStarted() => LockdownStarted?.Invoke();
        public static void RaiseLockdownTimeChanged(float seconds) => LockdownTimeChanged?.Invoke(seconds);
        public static void RaiseMissionFailed(string reason) => MissionFailed?.Invoke(reason);
        public static void RaiseMessage(string text) => MessageShown?.Invoke(text);
        public static void RaiseDebugViewToggled() => DebugViewToggled?.Invoke();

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
            SoundRequestedAt = null;
            NoiseMade = null;
            EmpFired = null;
            VisibilityChanged = null;
            EmpChargesChanged = null;
            DecoyChargesChanged = null;
            EmpCellCollected = null;
            IntelCollected = null;
            EnemyTakenDown = null;
            LockdownStarted = null;
            LockdownTimeChanged = null;
            MissionFailed = null;
            MessageShown = null;
            DebugViewToggled = null;
        }
    }
}
