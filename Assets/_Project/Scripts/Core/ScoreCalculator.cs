using UnityEngine;

namespace VaultSignal
{
    /// <summary>İstatistikleri puana ve dereceye çevirir. Yalnızca hesap yapar.</summary>
    public static class ScoreCalculator
    {
        private const int MissionPoints = 5000;
        private const int IntelPoints = 400;
        private const int TakedownPoints = 150;
        private const int AlertPenalty = 350;
        private const int DamagePenalty = 150;
        private const int RetryPenalty = 500;
        private const float ParTime = 420f;      // Bu süreden hızlı bitirene bonus (sn)
        private const int PointsPerSecond = 8;

        public static int GetScore(RunStats stats, float difficultyMultiplier)
        {
            float timeBonus = Mathf.Max(0f, ParTime - stats.time) * PointsPerSecond;
            float score = MissionPoints + timeBonus
                + stats.intel * IntelPoints + stats.takedowns * TakedownPoints
                - stats.alerts * AlertPenalty - stats.damage * DamagePenalty - stats.retries * RetryPenalty;
            return Mathf.Max(0, Mathf.RoundToInt(score * difficultyMultiplier));
        }

        /// <summary>Hayalet unvanı için hiç alarm verdirmemek şart; diğerleri yalnız puana bakar.</summary>
        public static string GetRank(int score, RunStats stats)
        {
            if (stats.alerts == 0 && stats.retries == 0) return "S";
            if (score >= 7500) return "A";
            if (score >= 5500) return "B";
            return score >= 3500 ? "C" : "D";
        }

        public static string GetTitle(string rank)
        {
            switch (rank)
            {
                case "S": return "HAYALET";
                case "A": return "GÖLGE AJANI";
                case "B": return "SIZMA UZMANI";
                case "C": return "HIRSIZ";
                default: return "GÜRÜLTÜCÜ";
            }
        }
    }
}
