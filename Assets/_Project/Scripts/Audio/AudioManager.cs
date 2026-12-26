using UnityEngine;
using UnityEngine.Audio;

namespace VaultSignal
{
    /// <summary>
    /// İstenen ses efektlerini çalar. Sesi isteyen script bu sınıfı tanımaz,
    /// yalnızca GameEvents.RaiseSound çağırır. Müzik AdaptiveMusic'tedir.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        private const float HearingDistance = 14f; // Bundan uzaktaki sesler duyulmaz
        private const float PanDistance = 9f;      // Bu kadar yandaki ses tamamen o hoparlörden gelir

        [SerializeField] private AudioMixer mixer;
        [Tooltip("Aynı anda çalabilen sesler. Sırayla kullanılırlar; hiçbir ses için nesne oluşturulmaz.")]
        [SerializeField] private AudioSource[] voices;
        [SerializeField] private SoundLibrarySO library;
        [Tooltip("Aynı sesin her çalışta ne kadar incelip kalınlaşacağı.")]
        [SerializeField, Range(0f, 0.3f)] private float pitchVariation = 0.06f;

        private Transform listener;
        private int nextVoice;

        private void OnEnable()
        {
            GameEvents.SoundRequested += Play;
            GameEvents.SoundRequestedAt += PlayAt;
            GameEvents.HitLanded += HandleHitLanded;
        }

        private void OnDisable()
        {
            GameEvents.SoundRequested -= Play;
            GameEvents.SoundRequestedAt -= PlayAt;
            GameEvents.HitLanded -= HandleHitLanded;
        }

        // Awake değil Start: Unity, Awake'te verilen mixer değerlerini sahne açılırken ezebiliyor.
        private void Start()
        {
            listener = Camera.main.transform;
            ApplySaved(VolumeSettings.MusicParameter);
            ApplySaved(VolumeSettings.SfxParameter);
        }

        private void ApplySaved(string parameter)
        {
            VolumeSettings.Apply(mixer, parameter, VolumeSettings.GetSaved(parameter));
        }

        private void Play(SoundId id) => PlayClip(id, 1f, 0f);

        // Uzaktaki ses kısılır, yandaki ses o taraftaki hoparlörden gelir.
        private void PlayAt(SoundId id, Vector2 position)
        {
            Vector2 offset = position - (Vector2)listener.position;
            float loudness = 1f - Mathf.Clamp01(offset.magnitude / HearingDistance);
            if (loudness > 0f) PlayClip(id, loudness, Mathf.Clamp(offset.x / PanDistance, -1f, 1f));
        }

        private void PlayClip(SoundId id, float loudness, float pan)
        {
            if (!library.TryGet(id, out SoundLibrarySO.Entry entry)) return;

            AudioSource voice = voices[nextVoice];
            nextVoice = (nextVoice + 1) % voices.Length; // Hepsi doluysa en eski ses kesilir.
            voice.clip = entry.clips[Random.Range(0, entry.clips.Length)];
            voice.volume = entry.volume * loudness;
            voice.panStereo = pan;
            voice.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
            voice.Play();
        }

        private void HandleHitLanded() => Play(SoundId.Hit);
    }
}
