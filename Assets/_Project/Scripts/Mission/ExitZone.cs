using UnityEngine;
using UnityEngine.Rendering.Universal;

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

        [Header("Görünüm")]
        [SerializeField] private SpriteRenderer glow;
        [SerializeField] private Light2D padLight;
        [SerializeField] private ParticleSystem beacon;
        [SerializeField] private Color lockedColor = Color.red;
        [SerializeField] private Color unlockedColor = Color.green;

        private bool isUnlocked;
        private bool isUsed;

        private void OnEnable() => GameEvents.CoreCountChanged += HandleCoreCountChanged;
        private void OnDisable() => GameEvents.CoreCountChanged -= HandleCoreCountChanged;

        private void HandleCoreCountChanged(int collected, int total)
        {
            isUnlocked = collected >= total;
            Color color = isUnlocked ? unlockedColor : lockedColor;
            glow.color = color;
            padLight.color = color;
            if (isUnlocked) beacon.Play();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (isUsed) return;
            if (!isUnlocked)
            {
                GameEvents.RaiseMessage("Önce bütün çekirdekleri al");
                return;
            }
            isUsed = true;
            if (string.IsNullOrEmpty(nextScene)) GameEvents.RaiseMissionCompleted();
            else sceneLoader.Load(nextScene);
        }
    }
}
