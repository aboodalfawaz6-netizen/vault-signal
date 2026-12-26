using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

namespace VaultSignal
{
    /// <summary>Bir ses kanalını slider'a bağlar. Müzik ve efekt için aynı script kullanılır.</summary>
    [RequireComponent(typeof(Slider))]
    public class VolumeSlider : MonoBehaviour
    {
        [SerializeField] private AudioMixer mixer;
        [Tooltip("AudioMixer'daki parametre: MusicVolume veya SfxVolume.")]
        [SerializeField] private string parameter = VolumeSettings.MusicParameter;

        private Slider slider;

        private void Awake() => slider = GetComponent<Slider>();

        private void OnEnable()
        {
            // Önce değeri göster, sonra dinle; yoksa gösterirken gereksiz yere yeniden kaydederdik.
            slider.SetValueWithoutNotify(VolumeSettings.GetSaved(parameter));
            slider.onValueChanged.AddListener(HandleValueChanged);
        }

        private void OnDisable() => slider.onValueChanged.RemoveListener(HandleValueChanged);

        private void HandleValueChanged(float value) => VolumeSettings.Set(mixer, parameter, value);
    }
}
