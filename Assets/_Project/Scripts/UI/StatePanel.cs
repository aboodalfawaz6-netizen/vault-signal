using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace VaultSignal
{
    /// <summary>
    /// Yalnızca belirli bir oyun durumunda görünen panel. Ana menü, Pause, Game Over,
    /// Victory ve HUD aynı scripti kullanır; fark Inspector'daki durumdur.
    /// </summary>
    public class StatePanel : MonoBehaviour
    {
        [SerializeField] private GameState visibleIn;
        [Tooltip("Açılıp kapanan içerik. Bu nesnenin kendisi olamaz: kapanırsa event'leri duyamaz.")]
        [SerializeField] private GameObject content;
        [Tooltip("Panel açılınca seçilecek buton. HUD'da boş kalır.")]
        [SerializeField] private Selectable firstSelected;

        private void OnEnable() => GameEvents.StateChanged += HandleStateChanged;
        private void OnDisable() => GameEvents.StateChanged -= HandleStateChanged;

        private void HandleStateChanged(GameState state)
        {
            bool isVisible = state == visibleIn;
            content.SetActive(isVisible);

            // Klavye ve gamepad gezinmesi, seçili bir buton olmadan başlayamaz.
            if (isVisible && firstSelected != null)
            {
                EventSystem.current.SetSelectedGameObject(firstSelected.gameObject);
            }
        }
    }
}
