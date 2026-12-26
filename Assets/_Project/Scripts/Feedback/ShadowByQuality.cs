using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace VaultSignal
{
    /// <summary>
    /// Düşük kalitede bu ışığın gölgesini kapatır. Ölçüm: en pahalı işlem ışık gölgeleridir.
    /// Oyun kuralını etkilemez; görünürlük, PlayerVisibility içinde ışınla hesaplanır.
    /// </summary>
    [RequireComponent(typeof(Light2D))]
    public class ShadowByQuality : MonoBehaviour
    {
        [Tooltip("Gölgenin açık olduğu en düşük kalite. 0 = Düşük, 1 = Orta, 2 = Yüksek.")]
        [SerializeField, Range(0, 2)] private int minimumLevel = 1;

        private Light2D source;

        private void Awake() => source = GetComponent<Light2D>();

        private void OnEnable()
        {
            QualitySettings.activeQualityLevelChanged += HandleLevelChanged;
            Apply();
        }

        private void OnDisable() => QualitySettings.activeQualityLevelChanged -= HandleLevelChanged;

        private void HandleLevelChanged(int previous, int current) => Apply();
        private void Apply() => source.shadowsEnabled = QualitySettings.GetQualityLevel() >= minimumLevel;
    }
}
