using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Saldırıdan önce yönü gösteren uyarı çizgisi (telgraf).
    /// Oyuncuya kaçması için zaman ve bilgi verir.
    /// </summary>
    [RequireComponent(typeof(LineRenderer))]
    public class TelegraphLine : MonoBehaviour
    {
        private LineRenderer line;

        private void Awake()
        {
            line = GetComponent<LineRenderer>();
            Hide();
        }

        public void Show(Vector2 direction, float length)
        {
            Vector2 start = transform.position;
            line.SetPosition(0, start);
            line.SetPosition(1, start + direction * length);
            line.enabled = true;
        }

        public void Hide() => line.enabled = false;
    }
}
