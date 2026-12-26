using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// CameraRig'i oyuncunun peşinden yumuşakça götürür ve gittiği yöne biraz önden bakar.
    /// Sarsıntı, alt nesnedeki kamerada ayrı çalışır.
    /// </summary>
    public class CameraFollow : MonoBehaviour
    {
        [SerializeField] private PlayerMotor target;
        [Tooltip("Büyük değer = daha sıkı takip.")]
        [SerializeField, Min(0.1f)] private float followSpeed = 6f;
        [Tooltip("Tam hızda koşarken kameranın ne kadar öne kayacağı.")]
        [SerializeField, Min(0f)] private float lookAhead = 1.4f;
        [SerializeField, Min(0.1f)] private float lookAheadSpeed = 2.5f;

        private Vector2 offset;

        // Start'ta hedefe atla: sahne açılınca kamera uzaktan kaymasın.
        private void Start() => transform.position = GetTargetPosition();

        // LateUpdate: oyuncu bu karedeki hareketini bitirdikten sonra.
        private void LateUpdate()
        {
            Vector2 wantedOffset = target.CurrentSpeed > 0.5f ? target.Facing * lookAhead : Vector2.zero;
            offset = Vector2.Lerp(offset, wantedOffset, Smooth(lookAheadSpeed));
            transform.position = Vector3.Lerp(transform.position, GetTargetPosition(), Smooth(followSpeed));
        }

        // Kare hızından bağımsız yumuşatma: her saniye kalan mesafenin aynı oranı kapanır.
        private static float Smooth(float speed) => 1f - Mathf.Exp(-speed * Time.deltaTime);

        // Z korunur: kamera sahnenin önünde (-10) kalmalı.
        private Vector3 GetTargetPosition()
        {
            Vector2 position = (Vector2)target.transform.position + offset;
            return new Vector3(position.x, position.y, transform.position.z);
        }
    }
}
