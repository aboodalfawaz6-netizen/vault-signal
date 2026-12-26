using System;

namespace VaultSignal
{
    /// <summary>
    /// Bir oyunun istatistikleri. struct: atama kopya üretir. Sektör başındaki kopya bu sayede
    /// saklanır ve "Tekrar dene" yapılınca geri yüklenir.
    /// </summary>
    [Serializable]
    public struct RunStats
    {
        public float time;
        public int alerts;     // Kaç kez alarm verildi
        public int takedowns;  // Arkadan sessizce etkisizleştirilen muhafız
        public int damage;     // Alınan hasar
        public int intel;      // Bulunan gizli veri
        public int retries;
    }
}
