using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Nesneyi her oyunda olası yerlerden birine koyar. Çekirdeklerin yeri ezberlenemez;
    /// tekrar oynamak yeniden keşif gerektirir.
    /// </summary>
    public class RandomSpot : MonoBehaviour
    {
        [Tooltip("Olası yerler. Nesnenin sahnedeki yeri de kendiliğinden adaydır.")]
        [SerializeField] private Vector2[] otherSpots;

        private void Awake()
        {
            int choice = Random.Range(0, otherSpots.Length + 1);
            if (choice < otherSpots.Length) transform.position = otherSpots[choice];
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            foreach (Vector2 spot in otherSpots) Gizmos.DrawWireSphere(spot, 0.4f);
        }
    }
}
