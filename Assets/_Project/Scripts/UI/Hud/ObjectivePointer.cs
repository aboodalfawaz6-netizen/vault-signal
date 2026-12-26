using UnityEngine;

namespace VaultSignal
{
    /// <summary>Çekirdekler bitince, ekran dışındaki tahliye noktasının yönünü ekran kenarında gösterir.</summary>
    public class ObjectivePointer : MonoBehaviour
    {
        [SerializeField] private RectTransform arrow;
        [Tooltip("Okun ekran kenarından uzaklığı (0-0.5 ekran oranı).")]
        [SerializeField, Range(0f, 0.3f)] private float margin = 0.09f;

        private Transform exit;
        private Camera view;
        private bool isActive;

        private void Awake()
        {
            exit = FindFirstObjectByType<ExitZone>().transform;
            view = Camera.main;
            arrow.gameObject.SetActive(false);
        }

        private void OnEnable() => GameEvents.CoreCountChanged += HandleCoreCountChanged;
        private void OnDisable() => GameEvents.CoreCountChanged -= HandleCoreCountChanged;
        private void HandleCoreCountChanged(int collected, int total) => isActive = collected >= total;

        private void LateUpdate()
        {
            // Viewport: ekranın sol altı (0,0), sağ üstü (1,1).
            Vector2 point = view.WorldToViewportPoint(exit.position);
            bool isOnScreen = point.x > 0f && point.x < 1f && point.y > 0f && point.y < 1f;
            bool isShown = isActive && !isOnScreen;
            if (arrow.gameObject.activeSelf != isShown) arrow.gameObject.SetActive(isShown);
            if (!isShown) return;

            Vector2 direction = point - Vector2.one * 0.5f;
            // Yönü koruyarak kenara oturt: büyük ekseni 0.5 - margin olana kadar ölçekle.
            float scale = (0.5f - margin) / Mathf.Max(Mathf.Abs(direction.x), Mathf.Abs(direction.y));
            Vector2 edge = Vector2.one * 0.5f + direction * scale;
            arrow.anchorMin = edge;
            arrow.anchorMax = edge;
            Vector2 screenDirection = new Vector2(direction.x * view.aspect, direction.y); // Ekran kare değildir.
            arrow.rotation = Quaternion.Euler(0f, 0f, Vector2.SignedAngle(Vector2.right, screenDirection));
        }
    }
}
