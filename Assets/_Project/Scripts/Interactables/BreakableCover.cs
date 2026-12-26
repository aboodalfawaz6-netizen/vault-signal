using UnityEngine;

namespace VaultSignal
{
    /// <summary>Kırılabilir siper. Oyuncunun vuruşu da drone'un mermisi de zarar verir.</summary>
    public class BreakableCover : MonoBehaviour
    {
        [SerializeField, Min(1)] private int hitPoints = 3;
        [SerializeField] private Health health;
        [SerializeField] private GridObstacle obstacle;
        [SerializeField] private SpriteRenderer view;
        [Tooltip("Canı azaldıkça bu renge yaklaşır.")]
        [SerializeField] private Color damagedColor = new Color(0.45f, 0.3f, 0.3f);

        private void Awake() => health.Initialize(hitPoints);

        private void OnEnable()
        {
            health.Damaged += HandleDamaged;
            health.Died += HandleDied;
        }

        private void OnDisable()
        {
            health.Damaged -= HandleDamaged;
            health.Died -= HandleDied;
        }

        private void HandleDamaged(DamageInfo damage)
        {
            view.color = Color.Lerp(damagedColor, Color.white, health.Fraction);
        }

        private void HandleDied()
        {
            obstacle.Clear(); // Yol ve görüş açılır.
            GameEvents.RaiseSound(SoundId.Break);
            Destroy(gameObject);
        }
    }
}
