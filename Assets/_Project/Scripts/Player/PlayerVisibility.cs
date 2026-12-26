using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Oyuncunun ne kadar kolay görüldüğünü hesaplar: lambaların ışığında yüksek, karanlıkta düşük.
    /// Düşmanların fark etme hızı bu sayıyla çarpılır, HUD da aynı sayıyı gösterir.
    /// </summary>
    public class PlayerVisibility : MonoBehaviour
    {
        private const float CheckInterval = 0.1f;
        private const float AnnounceStep = 0.03f; // Bundan küçük değişim HUD'a bildirilmez

        [SerializeField] private PlayerStatsSO stats;
        [SerializeField] private PlayerMotor motor;
        [Tooltip("Işığı kesen layer'lar: Wall ve Obstacle.")]
        [SerializeField] private LayerMask blockingLayers;

        private LampLight[] lamps;
        private float nextCheckTime;
        private float announced = -1f;

        /// <summary>0 = görünmez, 1 = tam ışıkta.</summary>
        public float Level { get; private set; } = 1f;

        private void Awake() => lamps = FindObjectsByType<LampLight>(FindObjectsSortMode.None);

        private void Update()
        {
            if (Time.time < nextCheckTime) return; // Saniyede 10 kez yeter; her karede raycast gereksiz.
            nextCheckTime = Time.time + CheckInterval;

            Level = Mathf.Lerp(stats.DarkVisibility, 1f, GetLight());
            if (motor.IsSneaking) Level *= stats.SneakVisibility;

            if (Mathf.Abs(Level - announced) < AnnounceStep) return;
            announced = Level;
            GameEvents.RaiseVisibilityChanged(Level);
        }

        // Oyuncuyu en çok aydınlatan lambanın gücü (0-1).
        private float GetLight()
        {
            Vector2 position = transform.position;
            float brightest = 0f;
            foreach (LampLight lamp in lamps)
            {
                float light = lamp.GetBrightnessAt(position);
                if (light <= brightest) continue;
                if (Physics2D.Linecast(lamp.transform.position, position, blockingLayers)) continue; // Gölgede.
                brightest = light;
            }
            return brightest;
        }
    }
}
