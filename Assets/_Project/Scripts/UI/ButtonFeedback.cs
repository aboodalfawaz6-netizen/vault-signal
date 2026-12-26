using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace VaultSignal
{
    /// <summary>
    /// Seçilen butonu büyütür, yanındaki çizgiyi yakar ve ses çalar.
    /// Fare üzerine gelince de "seçili" sayılır; böylece fare, klavye ve gamepad aynı görünür.
    /// </summary>
    public class ButtonFeedback : MonoBehaviour,
        ISelectHandler, IDeselectHandler, IPointerEnterHandler, ISubmitHandler, IPointerClickHandler
    {
        private const float Speed = 14f;

        [SerializeField] private RectTransform content;
        [SerializeField] private Image accent;
        [SerializeField] private float selectedScale = 1.04f;

        private bool isSelected;
        private float amount; // 0 = normal, 1 = seçili

        private void OnEnable()
        {
            isSelected = EventSystem.current != null && EventSystem.current.currentSelectedGameObject == gameObject;
            amount = 0f;
        }

        public void OnPointerEnter(PointerEventData eventData) => EventSystem.current.SetSelectedGameObject(gameObject);
        public void OnDeselect(BaseEventData eventData) => isSelected = false;
        public void OnSubmit(BaseEventData eventData) => GameEvents.RaiseSound(SoundId.UiSelect);
        public void OnPointerClick(PointerEventData eventData) => GameEvents.RaiseSound(SoundId.UiSelect);

        public void OnSelect(BaseEventData eventData)
        {
            isSelected = true;
            GameEvents.RaiseSound(SoundId.UiMove);
        }

        private void Update()
        {
            amount = Mathf.Lerp(amount, isSelected ? 1f : 0f, 1f - Mathf.Exp(-Speed * Time.unscaledDeltaTime));
            content.localScale = Vector3.one * Mathf.Lerp(1f, selectedScale, amount);
            Color color = accent.color;
            color.a = amount;
            accent.color = color;
        }
    }
}
