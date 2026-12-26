using UnityEngine;

namespace VaultSignal
{
    /// <summary>Düşmanın üstündeki fark etme göstergesi. Dolunca ünleme döner. Düşmanla birlikte dönmez.</summary>
    public class DetectionIndicator : MonoBehaviour
    {
        [SerializeField] private EnemyBrain brain;
        [SerializeField] private GameObject content;
        [SerializeField] private SpriteRenderer icon;
        [Tooltip("Sola dayalı çubuk; x ölçeği doluluk oranıdır.")]
        [SerializeField] private Transform fill;
        [SerializeField] private SpriteRenderer fillView;
        [SerializeField] private Sprite eyeSprite;
        [SerializeField] private Sprite targetSprite;
        [SerializeField] private EnemyView enemyView;

        private void LateUpdate()
        {
            bool isHostile = brain.Alert == AlertLevel.Hostile;
            float amount = isHostile ? 1f : brain.Awareness.Detection;
            bool isShown = amount > 0.02f || brain.Alert == AlertLevel.Suspicious;
            if (content.activeSelf != isShown) content.SetActive(isShown);
            if (!isShown) return;

            icon.sprite = isHostile ? targetSprite : eyeSprite;
            icon.color = enemyView.CurrentColor;
            fillView.color = enemyView.CurrentColor;
            fill.localScale = new Vector3(amount, 1f, 1f);
        }
    }
}
