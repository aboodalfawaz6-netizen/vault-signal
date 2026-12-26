using TMPro;
using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Kaybetme ekranının nedenini ve bir ipucunu yazar. Panel kapalıyken de event'i duymalı,
    /// bu yüzden panelin içinde değil, üst nesnesinde durur.
    /// </summary>
    public class GameOverView : MonoBehaviour
    {
        [SerializeField] private TMP_Text reasonText;
        [SerializeField] private TMP_Text tipText;
        [SerializeField, TextArea] private string[] tips;

        private void OnEnable()
        {
            GameEvents.PlayerDied += HandlePlayerDied;
            GameEvents.MissionFailed += Show;
        }

        private void OnDisable()
        {
            GameEvents.PlayerDied -= HandlePlayerDied;
            GameEvents.MissionFailed -= Show;
        }

        private void HandlePlayerDied() => Show("Etkisiz hale getirildin");

        private void Show(string reason)
        {
            reasonText.text = reason;
            tipText.text = tips[Random.Range(0, tips.Length)];
        }
    }
}
