using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace VaultSignal
{
    /// <summary>Her zorluğun en iyi sonucunu JSON dosyasında saklar.</summary>
    public static class BestScores
    {
        [Serializable]
        public class Record
        {
            public string difficulty;
            public int score;
            public float time;
            public string rank;
        }

        // JsonUtility bir listeyi tek başına yazamaz, bu yüzden bir sınıfın içinde durur.
        [Serializable]
        private class SaveFile
        {
            public List<Record> records = new List<Record>();
        }

        private static string FilePath => Path.Combine(Application.persistentDataPath, "best_scores.json");

        /// <summary>Kayıt yoksa null döner.</summary>
        public static Record Get(string difficulty) => Load().records.Find(r => r.difficulty == difficulty);

        /// <summary>Yeni sonuç daha iyiyse kaydeder ve true döner.</summary>
        public static bool TrySave(Record candidate)
        {
            SaveFile file = Load();
            Record old = file.records.Find(r => r.difficulty == candidate.difficulty);
            if (old != null && old.score >= candidate.score) return false;
            if (old != null) file.records.Remove(old);
            file.records.Add(candidate);
            File.WriteAllText(FilePath, JsonUtility.ToJson(file, true));
            return true;
        }

        private static SaveFile Load()
        {
            if (!File.Exists(FilePath)) return new SaveFile();
            try
            {
                return JsonUtility.FromJson<SaveFile>(File.ReadAllText(FilePath)) ?? new SaveFile();
            }
            catch (Exception) // Bozuk veya okunamayan kayıt oyunu durdurmasın; yenisi üzerine yazılır.
            {
                return new SaveFile();
            }
        }
    }
}
