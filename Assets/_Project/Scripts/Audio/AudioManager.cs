using UnityEngine;
using UnityEngine.Audio;

namespace VaultSignal
{
    /// <summary>
    /// İstenen ses efektlerini çalar. Sesi isteyen script bu sınıfı tanımaz,
    /// yalnızca GameEvents.RaiseSound çağırır. Müzik ayrı bir AudioSource'ta kendiliğinden döner.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        [SerializeField] private AudioMixer mixer;
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private SoundLibrarySO library;

        private void OnEnable()
        {
            GameEvents.SoundRequested += Play;
            GameEvents.HitLanded += HandleHitLanded;
            GameEvents.StateChanged += HandleStateChanged;
        }

        private void OnDisable()
        {
            GameEvents.SoundRequested -= Play;
            GameEvents.HitLanded -= HandleHitLanded;
            GameEvents.StateChanged -= HandleStateChanged;
        }

        // Awake değil Start: Unity, Awake'te verilen mixer değerlerini sahne açılırken ezebiliyor.
        private void Start()
        {
            ApplySaved(VolumeSettings.MusicParameter);
            ApplySaved(VolumeSettings.SfxParameter);
        }

        private void ApplySaved(string parameter)
        {
            VolumeSettings.Apply(mixer, parameter, VolumeSettings.GetSaved(parameter));
        }

        private void Play(SoundId id)
        {
            // PlayOneShot: sesler üst üste çalabilir, yenisi eskisini kesmez.
            if (library.TryGet(id, out SoundLibrarySO.Entry entry)) sfxSource.PlayOneShot(entry.clip, entry.volume);
        }

        private void HandleHitLanded() => Play(SoundId.Hit);

        private void HandleStateChanged(GameState state)
        {
            if (state == GameState.Victory) Play(SoundId.Victory);
            if (state == GameState.GameOver) Play(SoundId.GameOver);
        }
    }
}
