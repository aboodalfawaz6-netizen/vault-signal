using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace VaultSignal
{
    /// <summary>Bir zorluk seçeneği. Seçiliyken açıklamasını ve en iyi sonucu gösterir, basılınca oyunu başlatır.</summary>
    public class DifficultyButton : MonoBehaviour, ISelectHandler
    {
        [SerializeField] private DifficultySO difficulty;
        [SerializeField] private SceneLoader sceneLoader;
        [SerializeField] private string firstScene = "Sector_01";
        [SerializeField] private TMP_Text descriptionText;
        [SerializeField] private TMP_Text bestText;

        public void OnSelect(BaseEventData eventData)
        {
            descriptionText.text = difficulty.Description;
            BestScores.Record best = BestScores.Get(difficulty.DisplayName);
            bestText.text = best == null
                ? "Henüz tamamlanmadı"
                : $"En iyi: {best.score} puan   Derece {best.rank}   {TimeText.Format(best.time)}";
        }

        /// <summary>Butonun OnClick'i çağırır.</summary>
        public void StartGame()
        {
            GameSession.StartRun(difficulty);
            sceneLoader.Load(firstScene);
        }
    }
}
