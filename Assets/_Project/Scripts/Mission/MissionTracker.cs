using UnityEngine;

namespace VaultSignal
{
    /// <summary>Bu sektördeki çekirdekleri sayar ve sayı değişince duyurur.</summary>
    public class MissionTracker : MonoBehaviour
    {
        private int collected;
        private int total;

        // Toplam elle yazılmaz: sahneye çekirdek eklenince sayı kendiliğinden doğru olur.
        private void Awake() => total = FindObjectsByType<SecurityCore>(FindObjectsSortMode.None).Length;

        private void OnEnable() => GameEvents.CoreCollected += HandleCoreCollected;
        private void OnDisable() => GameEvents.CoreCollected -= HandleCoreCollected;

        // İlk duyuru: HUD "0/3" yazabilsin.
        private void Start() => GameEvents.RaiseCoreCountChanged(collected, total);

        private void HandleCoreCollected()
        {
            collected++;
            GameEvents.RaiseCoreCountChanged(collected, total);
        }
    }
}
