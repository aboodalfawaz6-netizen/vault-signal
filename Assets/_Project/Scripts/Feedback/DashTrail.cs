using UnityEngine;

namespace VaultSignal
{
    /// <summary>Dash başlayınca oyuncunun arkasında kısa bir iz bırakır.</summary>
    public class DashTrail : MonoBehaviour
    {
        [SerializeField] private PlayerDash dash;
        [SerializeField] private ParticleSystem trail;

        private void OnEnable() => dash.Dashed += HandleDashed;
        private void OnDisable() => dash.Dashed -= HandleDashed;

        private void HandleDashed() => trail.Play();
    }
}
