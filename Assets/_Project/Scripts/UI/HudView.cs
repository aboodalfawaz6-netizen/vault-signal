using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace VaultSignal
{
    /// <summary>
    /// Can, çekirdek, alarm ve etkileşim ipucunu gösterir.
    /// Update yok: ekran yalnızca ilgili event geldiğinde değişir.
    /// </summary>
    public class HudView : MonoBehaviour
    {
        [Header("Can")]
        [SerializeField] private Image healthFill;
        [SerializeField] private TMP_Text healthText;

        [Header("Çekirdek")]
        [SerializeField] private TMP_Text coreText;

        [Header("Alarm")]
        [SerializeField] private Image alertIcon;
        [SerializeField] private TMP_Text alertText;
        [SerializeField] private Color calmColor = Color.green;
        [SerializeField] private Color suspiciousColor = Color.yellow;
        [SerializeField] private Color hostileColor = Color.red;

        [Header("Etkileşim ipucu")]
        [SerializeField] private GameObject promptBox;
        [SerializeField] private TMP_Text promptText;

        private void OnEnable()
        {
            GameEvents.PlayerHealthChanged += ShowHealth;
            GameEvents.CoreCountChanged += ShowCores;
            GameEvents.AlertLevelChanged += ShowAlert;
            GameEvents.PromptChanged += ShowPrompt;

            // Başlangıç görünümü; can ve çekirdek sayısı kendi sahiplerinin Start'ında gelir.
            ShowAlert(AlertLevel.Calm);
            ShowPrompt(string.Empty);
        }

        private void OnDisable()
        {
            GameEvents.PlayerHealthChanged -= ShowHealth;
            GameEvents.CoreCountChanged -= ShowCores;
            GameEvents.AlertLevelChanged -= ShowAlert;
            GameEvents.PromptChanged -= ShowPrompt;
        }

        private void ShowHealth(int current, int max)
        {
            healthFill.fillAmount = (float)current / max;
            healthText.text = $"{current}/{max}";
        }

        private void ShowCores(int collected, int total) => coreText.text = $"{collected}/{total}";

        private void ShowAlert(AlertLevel level)
        {
            switch (level)
            {
                case AlertLevel.Calm: SetAlert("GİZLİ", calmColor); break;
                case AlertLevel.Suspicious: SetAlert("ARANIYORSUN", suspiciousColor); break;
                case AlertLevel.Hostile: SetAlert("ALARM", hostileColor); break;
            }
        }

        private void SetAlert(string label, Color color)
        {
            alertText.text = label;
            alertText.color = color;
            alertIcon.color = color;
        }

        private void ShowPrompt(string prompt)
        {
            promptBox.SetActive(!string.IsNullOrEmpty(prompt));
            promptText.text = $"[E / Y]  {prompt}";
        }
    }
}
