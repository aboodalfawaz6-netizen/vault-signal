using UnityEngine;

namespace VaultSignal
{
    /// <summary>Her gürültüde, sesin duyulduğu alanı yere genişleyen bir halka olarak çizer.</summary>
    public class NoiseRings : MonoBehaviour
    {
        [SerializeField] private FadeOut ringPrefab;

        private void OnEnable() => GameEvents.NoiseMade += HandleNoise;
        private void OnDisable() => GameEvents.NoiseMade -= HandleNoise;

        // Halka sprite'ının çapı 0.88 birimdir; istenen yarıçapa ulaşması için ölçek buna bölünür.
        private void HandleNoise(Vector2 position, float radius)
        {
            Instantiate(ringPrefab, position, Quaternion.identity).SetEndScale(radius * 2f / 0.88f);
        }
    }
}
