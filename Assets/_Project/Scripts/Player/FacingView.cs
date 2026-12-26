using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Oyuncu görselini baktığı yöne çevirir. Görsel, ayrı bir alt nesnedir:
    /// collider dönmez, yalnızca resim döner.
    /// </summary>
    public class FacingView : MonoBehaviour
    {
        [SerializeField] private PlayerMotor motor;

        // Sprite yukarı bakacak şekilde çizildi. LookRotation: Z ekseni (forward) sabit kalır,
        // nesnenin "yukarı"sı bakış yönüne döner. Yani yalnızca 2D düzlemde dönüş olur.
        private void LateUpdate()
        {
            transform.rotation = Quaternion.LookRotation(Vector3.forward, motor.Facing);
        }
    }
}
