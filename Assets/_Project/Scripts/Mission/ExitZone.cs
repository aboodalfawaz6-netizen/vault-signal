using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Tahliye noktası. Tüm çekirdekler toplanınca açılır.
    /// Sıradaki sektörü yükler; son sektörde ise görevi bitirir.
    /// </summary>
    public class ExitZone : MonoBehaviour
    {
        [Tooltip("Sıradaki sahnenin adı. Boş bırakılırsa burası oyunun sonudur (Victory).")]
        [SerializeField] private string nextScene;
        [SerializeField] private SceneLoader sceneLoader;
        [SerializeField] private SpriteRenderer view;
        [SerializeField] private Color lockedColor = Color.red;
        [SerializeField] private Color unlockedColor = Color.green;

        private bool isUnlocked;

        private void OnEnable() => GameEvents.CoreCountChanged += HandleCoreCountChanged;
        private void OnDisable() => GameEvents.CoreCountChanged -= HandleCoreCountChanged;

        private void HandleCoreCountChanged(int collected, int total)
        {
            isUnlocked = collected >= total;
            view.color = isUnlocked ? unlockedColor : lockedColor;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!isUnlocked) return;

            if (string.IsNullOrEmpty(nextScene)) GameEvents.RaiseMissionCompleted();
            else sceneLoader.Load(nextScene);
        }
    }
}
