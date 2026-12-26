using System.Collections;
using TMPro;
using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Zafer ekranı: istatistikleri yazar, puanı sayarak yükseltir, sonra dereceyi damga gibi basar.
    /// Puan önceki rekordan iyiyse kaydeder.
    /// </summary>
    public class ResultsView : MonoBehaviour
    {
        [SerializeField] private TMP_Text statsText;
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private TMP_Text rankText;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private GameObject newRecord;
        [SerializeField, Min(0f)] private float startDelay = 1.2f;
        [SerializeField, Min(0.1f)] private float countTime = 1.4f;
        [SerializeField, Min(0.05f)] private float stampTime = 0.22f;

        // Panel açılınca (zafer) çalışır.
        private void OnEnable()
        {
            RunStats stats = GameSession.Stats;
            DifficultySO difficulty = GameSession.Difficulty;
            int score = ScoreCalculator.GetScore(stats, difficulty.ScoreMultiplier);
            string rank = ScoreCalculator.GetRank(score, stats);
            bool isRecord = BestScores.TrySave(new BestScores.Record
            {
                difficulty = difficulty.DisplayName, score = score, time = stats.time, rank = rank
            });

            statsText.text = $"{TimeText.Format(stats.time)}\n{stats.alerts}\n{stats.takedowns}\n{stats.intel}\n{stats.damage}\n{difficulty.DisplayName}";
            rankText.text = rank;
            titleText.text = ScoreCalculator.GetTitle(rank);
            newRecord.SetActive(false);
            StartCoroutine(Reveal(score, isRecord));
        }

        private IEnumerator Reveal(int score, bool isRecord)
        {
            rankText.alpha = 0f;
            titleText.alpha = 0f;
            scoreText.text = "0";
            yield return new WaitForSecondsRealtime(startDelay);

            for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / countTime)
            {
                float eased = 1f - (1f - t) * (1f - t); // Sona yaklaştıkça yavaşlar.
                scoreText.text = Mathf.RoundToInt(score * eased).ToString();
                yield return null;
            }
            scoreText.text = score.ToString();

            GameEvents.RaiseSound(SoundId.Stamp);
            for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / stampTime)
            {
                rankText.alpha = t;
                rankText.transform.localScale = Vector3.one * Mathf.Lerp(3f, 1f, t); // Büyükten küçülerek "basılır".
                yield return null;
            }
            rankText.alpha = 1f;
            rankText.transform.localScale = Vector3.one;
            titleText.alpha = 1f;
            newRecord.SetActive(isRecord);
        }
    }
}
