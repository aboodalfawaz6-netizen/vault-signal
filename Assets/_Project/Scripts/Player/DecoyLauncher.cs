using UnityEngine;

namespace VaultSignal
{
    /// <summary>Baktığı yöne ses yemi atar. Yem düştüğü yerde öter ve düşmanları oraya çeker.</summary>
    public class DecoyLauncher : MonoBehaviour
    {
        [SerializeField] private GadgetStatsSO stats;
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private PlayerMotor motor;
        [SerializeField] private Decoy decoyPrefab;
        [Tooltip("Yemi durduran layer'lar: Wall ve Obstacle.")]
        [SerializeField] private LayerMask blockingLayers;

        private int charges;

        private void Awake() => charges = GameSession.Difficulty.DecoyCharges;
        private void OnEnable() => input.DecoyPressed += HandleDecoyPressed;
        private void OnDisable() => input.DecoyPressed -= HandleDecoyPressed;
        private void Start() => GameEvents.RaiseDecoyChargesChanged(charges);

        private void HandleDecoyPressed()
        {
            if (charges <= 0)
            {
                GameEvents.RaiseMessage("Ses yemi kalmadı");
                return;
            }
            charges--;
            GameEvents.RaiseDecoyChargesChanged(charges);
            GameEvents.RaiseSound(SoundId.Throw);
            Decoy decoy = Instantiate(decoyPrefab, transform.position, Quaternion.identity);
            decoy.Launch(GetLandingPoint(), stats.DecoySpeed, stats.DecoyNoiseRadius);
        }

        // Duvara çarpacaksa hemen önünde durur.
        private Vector2 GetLandingPoint()
        {
            Vector2 origin = transform.position;
            RaycastHit2D wall = Physics2D.Raycast(origin, motor.Facing, stats.DecoyRange, blockingLayers);
            float distance = wall.collider != null ? Mathf.Max(0f, wall.distance - 0.35f) : stats.DecoyRange;
            return origin + motor.Facing * distance;
        }
    }
}
