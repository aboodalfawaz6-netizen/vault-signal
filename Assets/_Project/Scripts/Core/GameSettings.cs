using System.Collections.Generic;
using UnityEngine;

namespace VaultSignal
{
    /// <summary>Ayar menüsündeki seçenekler.</summary>
    public enum SettingId
    {
        Quality,
        Resolution,
        Fullscreen,
        VSync,
        ScreenShake
    }

    /// <summary>Görüntü ayarlarını saklar (PlayerPrefs) ve uygular. Ses ayarları VolumeSettings'tedir.</summary>
    public static class GameSettings
    {
        private static readonly string[] OnOff = { "Kapalı", "Açık" };
        private static readonly string[] QualityNames = { "Düşük", "Orta", "Yüksek" };
        private static List<Vector2Int> resolutions;

        public static bool IsShakeOn => Get(SettingId.ScreenShake) == 1;

        /// <summary>Oyun açılınca, ilk sahneden önce kayıtlı ayarları uygular.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void ApplySaved()
        {
            resolutions = FindResolutions();
            QualitySettings.SetQualityLevel(Get(SettingId.Quality), true);
            QualitySettings.vSyncCount = Get(SettingId.VSync);
            // Çözünürlük seçilmediyse ekranın kendi çözünürlüğü kalır.
            if (PlayerPrefs.HasKey(SettingId.Resolution.ToString())) ApplyScreen();
        }

        public static string[] GetOptions(SettingId id)
        {
            switch (id)
            {
                case SettingId.Quality: return QualityNames;
                case SettingId.Resolution: return resolutions.ConvertAll(r => $"{r.x} x {r.y}").ToArray();
                default: return OnOff;
            }
        }

        /// <summary>Seçili seçeneğin sırası.</summary>
        public static int Get(SettingId id)
        {
            int saved = PlayerPrefs.GetInt(id.ToString(), GetDefault(id));
            return Mathf.Clamp(saved, 0, GetOptions(id).Length - 1); // Monitör değiştiyse liste kısalabilir.
        }

        public static void Set(SettingId id, int value)
        {
            PlayerPrefs.SetInt(id.ToString(), value);
            switch (id)
            {
                case SettingId.Quality: QualitySettings.SetQualityLevel(value, true); break;
                case SettingId.VSync: break;
                case SettingId.Resolution:
                case SettingId.Fullscreen: ApplyScreen(); break;
            }
            // Kalite düzeyi değişince Unity VSync'i kendi değerine döndürür; seçimi yeniden uygula.
            QualitySettings.vSyncCount = Get(SettingId.VSync);
        }

        private static int GetDefault(SettingId id)
        {
            switch (id)
            {
                case SettingId.Quality: return QualityNames.Length - 1;
                case SettingId.Resolution: return resolutions.Count - 1;
                default: return 1;
            }
        }

        private static void ApplyScreen()
        {
            Vector2Int size = resolutions[Get(SettingId.Resolution)];
            FullScreenMode mode = Get(SettingId.Fullscreen) == 1 ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
            Screen.SetResolution(size.x, size.y, mode);
        }

        // Aynı boyut farklı yenileme hızlarıyla birkaç kez gelir; her boyut bir kez alınır.
        private static List<Vector2Int> FindResolutions()
        {
            var result = new List<Vector2Int>();
            foreach (Resolution resolution in Screen.resolutions)
            {
                var size = new Vector2Int(resolution.width, resolution.height);
                if (size.y >= 720 && !result.Contains(size)) result.Add(size);
            }
            if (result.Count == 0) result.Add(new Vector2Int(Screen.width, Screen.height));
            return result;
        }
    }
}
