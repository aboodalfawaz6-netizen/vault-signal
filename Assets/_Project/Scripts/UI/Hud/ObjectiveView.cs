using TMPro;
using UnityEngine;

namespace VaultSignal
{
    /// <summary>Çekirdek sayısını ve o anki hedefi yazar.</summary>
    public class ObjectiveView : MonoBehaviour
    {
        [SerializeField] private TMP_Text countText;
        [SerializeField] private TMP_Text objectiveText;

        private void OnEnable() => GameEvents.CoreCountChanged += Show;
        private void OnDisable() => GameEvents.CoreCountChanged -= Show;

        private void Show(int collected, int total)
        {
            countText.text = $"{collected}/{total}";
            objectiveText.text = collected < total ? "Güvenlik çekirdeklerini çal" : "Tahliye noktasına ulaş";
        }
    }
}
