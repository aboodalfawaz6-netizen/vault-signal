using System.Collections.Generic;
using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Düşmanların üst üste binmesini önler (boids algoritmasının "ayrılma" kuralı).
    /// Yalnızca itme yönünü hesaplar; hızı yine PathFollower yazar.
    /// </summary>
    public class CrowdSpacing : MonoBehaviour
    {
        private static readonly List<CrowdSpacing> All = new List<CrowdSpacing>();

        [Tooltip("İki düşman arasında korunmaya çalışılan mesafe.")]
        [SerializeField, Min(0.1f)] private float spacing = 1.1f;
        [Tooltip("Tam üst üsteyken uygulanan itme hızı.")]
        [SerializeField, Min(0f)] private float pushSpeed = 8f;

        private void OnEnable() => All.Add(this);
        private void OnDisable() => All.Remove(this);

        /// <summary>Yakındaki arkadaşlardan uzaklaştıran hız. Kimse yakın değilse sıfır.</summary>
        public Vector2 GetPush()
        {
            Vector2 push = Vector2.zero;
            foreach (CrowdSpacing other in All)
            {
                if (other == this) continue;
                Vector2 away = transform.position - other.transform.position;
                float distance = away.magnitude;
                if (distance >= spacing) continue;
                // Tam aynı noktadalarsa yön yoktur; rastgele bir yön seçilir.
                Vector2 direction = distance > 0.01f ? away / distance : Random.insideUnitCircle.normalized;
                push += direction * (1f - distance / spacing); // Yaklaştıkça güçlenir.
            }
            return Vector2.ClampMagnitude(push, 1f) * pushSpeed;
        }
    }
}
