using TMPro;
using UnityEngine;

namespace VaultSignal
{
    /// <summary>Etkileşim ipucu: yakında kullanılabilir bir şey varsa tuşu ve ne yapacağını yazar.</summary>
    public class PromptView : MonoBehaviour
    {
        [SerializeField] private GameObject box;
        [SerializeField] private TMP_Text label;

        private void OnEnable()
        {
            GameEvents.PromptChanged += Show;
            Show(string.Empty);
        }

        private void OnDisable() => GameEvents.PromptChanged -= Show;

        private void Show(string prompt)
        {
            box.SetActive(!string.IsNullOrEmpty(prompt));
            label.text = prompt;
        }
    }
}
