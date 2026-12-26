using UnityEngine;
using UnityEngine.UI;

namespace VaultSignal
{
    /// <summary>Canı hücreler halinde gösterir. Hücre sayısı zorluğa göre değişir.</summary>
    public class HealthView : MonoBehaviour
    {
        [Tooltip("En fazla olabilecek hücreler, soldan sağa.")]
        [SerializeField] private Image[] cells;
        [SerializeField] private Color fullColor = Color.cyan;
        [SerializeField] private Color lowColor = Color.red;
        [SerializeField] private Color emptyColor = Color.gray;

        private void OnEnable() => GameEvents.PlayerHealthChanged += Show;
        private void OnDisable() => GameEvents.PlayerHealthChanged -= Show;

        private void Show(int current, int max)
        {
            Color filled = current <= 1 ? lowColor : fullColor;
            for (int i = 0; i < cells.Length; i++)
            {
                cells[i].gameObject.SetActive(i < max);
                cells[i].color = i < current ? filled : emptyColor;
            }
        }
    }
}
