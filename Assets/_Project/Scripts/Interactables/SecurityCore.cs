using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Çalınacak güvenlik çekirdeği. Dokunulunca toplanır.
    /// Kaç çekirdek kaldığını bilmez; onu MissionTracker sayar.
    /// </summary>
    public class SecurityCore : MonoBehaviour
    {
        [SerializeField] private ParticleSystem pickupEffect;

        // Interactable layer'ı yalnızca Player ile temas eder, bu yüzden "kim dokundu?" sorusu gereksiz.
        private void OnTriggerEnter2D(Collider2D other)
        {
            Instantiate(pickupEffect, transform.position, Quaternion.identity);
            GameEvents.RaiseSound(SoundId.CorePickup);
            GameEvents.RaiseCoreCollected();
            Destroy(gameObject);
        }
    }
}
