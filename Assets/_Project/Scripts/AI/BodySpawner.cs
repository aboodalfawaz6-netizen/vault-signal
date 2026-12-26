using UnityEngine;

namespace VaultSignal
{
    /// <summary>Düşman ölünce yerine, aynı yöne bakan yıkılmış halini bırakır.</summary>
    public class BodySpawner : MonoBehaviour
    {
        [SerializeField] private Health health;
        [SerializeField] private Transform view;
        [SerializeField] private GameObject fallenPrefab;

        private void OnEnable() => health.Died += HandleDied;
        private void OnDisable() => health.Died -= HandleDied;

        private void HandleDied() => Instantiate(fallenPrefab, transform.position, view.rotation);
    }
}
