using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Vuruşta kamerayı kısa süre sallar. Kamera, CameraRig'in alt nesnesidir:
    /// Rig konumu belirler, sarsıntı yalnızca yerel konumu oynatır; ikisi çakışmaz.
    /// </summary>
    public class CameraShake : MonoBehaviour
    {
        [SerializeField] private FeedbackSettingsSO feedback;

        private Vector3 restPosition;
        private float remaining; // Sarsıntının kalan süresi

        private void Awake() => restPosition = transform.localPosition;

        private void OnEnable() => GameEvents.HitLanded += StartShake;
        private void OnDisable() => GameEvents.HitLanded -= StartShake;

        // Sarsıntı bazı oyuncuları rahatsız eder; ayarlardan kapatılabilir.
        private void StartShake()
        {
            if (GameSettings.IsShakeOn) remaining = feedback.ShakeDuration;
        }

        private void LateUpdate()
        {
            if (remaining <= 0f) return;

            // unscaled: hitstop sırasında timeScale 0'dır ama sarsıntı sürmelidir.
            remaining = Mathf.Max(0f, remaining - Time.unscaledDeltaTime);

            // Süre azaldıkça sarsıntı zayıflar; süre bitince ofset tam 0 olur.
            float strength = feedback.ShakeStrength * (remaining / feedback.ShakeDuration);
            transform.localPosition = restPosition + (Vector3)(Random.insideUnitCircle * strength);
        }
    }
}
