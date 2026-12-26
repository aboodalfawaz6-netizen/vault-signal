using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Sahneler arasında yaşayan bilgi: seçilen zorluk ve oyunun istatistikleri.
    /// Sahne yenilenince nesneler silinir ama statik alanlar kalır.
    /// </summary>
    public static class GameSession
    {
        private static RunStats sectorStart; // Sektöre girerkenki değerler
        private static string sectorName;

        public static DifficultySO Difficulty { get; private set; }
        public static RunStats Stats;

        /// <summary>Menüde zorluk seçilince: temiz bir oyun başlar.</summary>
        public static void StartRun(DifficultySO difficulty)
        {
            Difficulty = difficulty;
            Stats = default;
            sectorName = null;
        }

        /// <summary>Her sektör açılışında çağrılır. Aynı sektör yeniden açıldıysa sayaçlar sektör başına döner.</summary>
        public static void EnterSector(string scene, DifficultySO fallback)
        {
            // Sahne menüden değil doğrudan editörden açıldıysa zorluk seçilmemiştir.
            if (Difficulty == null) Difficulty = fallback;

            if (scene == sectorName)
            {
                int retries = sectorStart.retries + 1;
                sectorStart.retries = retries;
                Stats = sectorStart;
                return;
            }
            sectorName = scene;
            sectorStart = Stats;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => StartRun(null);
    }
}
