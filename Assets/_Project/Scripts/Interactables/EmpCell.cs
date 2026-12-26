using UnityEngine;

namespace VaultSignal
{
    /// <summary>EMP hücresi. Bir EMP hakkı kazandırır.</summary>
    public class EmpCell : MonoBehaviour
    {
        [SerializeField] private ParticleSystem pickupEffect;

        // Interactable layer'ı yalnızca Player ile temas eder; ayrıca kontrol gerekmez.
        private void OnTriggerEnter2D(Collider2D other)
        {
            Instantiate(pickupEffect, transform.position, Quaternion.identity);
            GameEvents.RaiseSound(SoundId.CellPickup);
            GameEvents.RaiseEmpCellCollected();
            Destroy(gameObject);
        }
    }
}
