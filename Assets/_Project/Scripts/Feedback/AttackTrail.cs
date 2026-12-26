using UnityEngine;

namespace VaultSignal
{
    /// <summary>Muhafız vurduğunda sopanın bıraktığı ışık izini oluşturur. İz kendi kendini siler.</summary>
    public class AttackTrail : MonoBehaviour
    {
        [SerializeField] private EnemyBrain enemy;
        [SerializeField] private GameObject trailPrefab;

        private void OnEnable() => enemy.Attacked += HandleAttacked;
        private void OnDisable() => enemy.Attacked -= HandleAttacked;

        private void HandleAttacked()
        {
            Quaternion rotation = Quaternion.LookRotation(Vector3.forward, enemy.Vision.LookDirection);
            Instantiate(trailPrefab, transform.position, rotation, transform);
        }
    }
}
