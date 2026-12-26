using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace VaultSignal
{
    /// <summary>Alarm lambası. Kilitlenme başlayınca yanar ve döner; öncesinde kapalıdır.</summary>
    public class LockdownLight : MonoBehaviour
    {
        [SerializeField] private Light2D beam;
        [SerializeField] private float degreesPerSecond = 220f;

        private void Awake() => beam.enabled = false;
        private void OnEnable() => GameEvents.LockdownStarted += HandleLockdownStarted;
        private void OnDisable() => GameEvents.LockdownStarted -= HandleLockdownStarted;
        private void HandleLockdownStarted() => beam.enabled = true;

        private void Update()
        {
            if (beam.enabled) beam.transform.Rotate(0f, 0f, degreesPerSecond * Time.deltaTime);
        }
    }
}
