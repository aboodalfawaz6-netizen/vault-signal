using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Kameranın yakınlığını duruma göre değiştirir: savaşta uzaklaşır (çevreyi görmek gerekir),
    /// oyun bitince oyuncuya yaklaşır (sinematik son).
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class CameraZoom : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float calmSize = 5.1f;
        [SerializeField, Min(1f)] private float hostileSize = 5.9f;
        [SerializeField, Min(1f)] private float endingSize = 2.9f;
        [SerializeField, Min(0.1f)] private float speed = 1.8f;

        private Camera view;
        private float targetSize;
        private bool isEnding;

        private void Awake()
        {
            view = GetComponent<Camera>();
            targetSize = calmSize;
            view.orthographicSize = calmSize;
        }

        private void OnEnable()
        {
            GameEvents.AlertLevelChanged += HandleAlertLevelChanged;
            GameEvents.StateChanged += HandleStateChanged;
        }

        private void OnDisable()
        {
            GameEvents.AlertLevelChanged -= HandleAlertLevelChanged;
            GameEvents.StateChanged -= HandleStateChanged;
        }

        private void HandleAlertLevelChanged(AlertLevel level)
        {
            if (!isEnding) targetSize = level == AlertLevel.Hostile ? hostileSize : calmSize;
        }

        private void HandleStateChanged(GameState state)
        {
            isEnding = state == GameState.Victory || state == GameState.GameOver;
            if (isEnding) targetSize = endingSize;
        }

        // unscaled: bitişte zaman yavaşlarken kamera yaklaşmayı sürdürür.
        private void LateUpdate()
        {
            float t = 1f - Mathf.Exp(-speed * Time.unscaledDeltaTime);
            view.orthographicSize = Mathf.Lerp(view.orthographicSize, targetSize, t);
        }
    }
}
