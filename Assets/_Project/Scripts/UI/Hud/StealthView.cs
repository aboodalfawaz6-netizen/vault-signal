using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace VaultSignal
{
    /// <summary>Alarm düzeyini ve oyuncunun ne kadar görünür olduğunu (ışık göstergesi) gösterir.</summary>
    public class StealthView : MonoBehaviour
    {
        [SerializeField] private Image alertIcon;
        [SerializeField] private TMP_Text alertText;
        [SerializeField] private Image visibilityFill;
        [SerializeField] private Color calmColor = Color.green;
        [SerializeField] private Color suspiciousColor = Color.yellow;
        [SerializeField] private Color hostileColor = Color.red;

        private void OnEnable()
        {
            GameEvents.AlertLevelChanged += ShowAlert;
            GameEvents.VisibilityChanged += ShowVisibility;
            ShowAlert(AlertLevel.Calm);
        }

        private void OnDisable()
        {
            GameEvents.AlertLevelChanged -= ShowAlert;
            GameEvents.VisibilityChanged -= ShowVisibility;
        }

        private void ShowVisibility(float level) => visibilityFill.fillAmount = level;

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
    }
}
