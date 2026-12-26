using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// F1: yapay zekânın "düşündüklerini" oyunun üstüne çizer. Sunumda algoritmaları canlı göstermek içindir.
    /// Kapalıyken hiçbir çizim yapmaz.
    /// </summary>
    public class AiDebugView : MonoBehaviour
    {
        [Tooltip("Şüphe haritası, yol çizgileri ve durum yazıları bunun altındadır.")]
        [SerializeField] private GameObject content;
        [SerializeField] private EnemyDebugLabel labelPrefab;

        private void OnEnable() => GameEvents.DebugViewToggled += Toggle;
        private void OnDisable() => GameEvents.DebugViewToggled -= Toggle;

        private void Start()
        {
            foreach (EnemyBrain enemy in FindObjectsByType<EnemyBrain>(FindObjectsSortMode.None))
            {
                Instantiate(labelPrefab, content.transform).Follow(enemy);
            }
            content.SetActive(false);
        }

        private void Toggle() => content.SetActive(!content.activeSelf);
    }
}
