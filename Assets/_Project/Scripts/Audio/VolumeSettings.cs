using UnityEngine;
using UnityEngine.Audio;

namespace VaultSignal
{
    /// <summary>Ses düzeylerini AudioMixer'a uygular ve PlayerPrefs'e kaydeder.</summary>
    public static class VolumeSettings
    {
        // AudioMixer'da "Expose" edilmiş parametrelerin adları
        public const string MusicParameter = "MusicVolume";
        public const string SfxParameter = "SfxVolume";

        private const float DefaultVolume = 0.8f;
        private const float MinVolume = 0.0001f; // Log10(0) sonsuzdur; bu değer -80 dB yani sessiz.

        public static float GetSaved(string parameter) => PlayerPrefs.GetFloat(parameter, DefaultVolume);

        public static void Set(AudioMixer mixer, string parameter, float volume)
        {
            PlayerPrefs.SetFloat(parameter, volume);
            Apply(mixer, parameter, volume);
        }

        public static void Apply(AudioMixer mixer, string parameter, float volume)
        {
            // Mixer desibel ister, slider ise 0-1 verir. Kulak logaritmik duyduğu için
            // dönüşüm de logaritmiktir: 1 → 0 dB, 0.5 → -6 dB, 0.1 → -20 dB.
            mixer.SetFloat(parameter, Mathf.Log10(Mathf.Max(volume, MinVolume)) * 20f);
        }
    }
}
