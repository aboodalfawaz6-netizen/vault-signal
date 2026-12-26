using UnityEngine;

namespace VaultSignal
{
    /// <summary>CameraRig'i oyuncunun peşinden yumuşakça götürür. Sarsıntı, alt nesnedeki kamerada ayrı çalışır.</summary>
    public class CameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [Tooltip("Büyük değer = daha sıkı takip.")]
        [SerializeField, Min(0.1f)] private float followSpeed = 6f;

        // Awake'te hedefe atla: sahne açılınca kamera uzaktan kaymasın.
        private void Awake() => transform.position = GetTargetPosition();

        // LateUpdate: oyuncu bu karedeki hareketini bitirdikten sonra.
        private void LateUpdate()
        {
            // Kare hızından bağımsız yumuşatma: her saniye kalan mesafenin aynı oranı kapanır.
            float t = 1f - Mathf.Exp(-followSpeed * Time.deltaTime);
            transform.position = Vector3.Lerp(transform.position, GetTargetPosition(), t);
        }

        // Z korunur: kamera sahnenin önünde (-10) kalmalı.
        private Vector3 GetTargetPosition()
        {
            return new Vector3(target.position.x, target.position.y, transform.position.z);
        }
    }
}
