using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace VaultSignal
{
    /// <summary>
    /// "◄ Yüksek ►" biçimindeki ayar satırı. Sol/sağ tuşu veya tıklama seçeneği değiştirir.
    /// Selectable'dan türediği için menü gezinmesine butonlar gibi katılır.
    /// </summary>
    public class OptionRow : Selectable, IPointerClickHandler, ISubmitHandler
    {
        [SerializeField] private SettingId setting;
        [SerializeField] private TMP_Text valueText;

        protected override void OnEnable()
        {
            base.OnEnable();
            if (Application.isPlaying) Show();
        }

        public override void OnMove(AxisEventData eventData)
        {
            if (eventData.moveDir == MoveDirection.Left) Step(-1);
            else if (eventData.moveDir == MoveDirection.Right) Step(1);
            else base.OnMove(eventData); // Yukarı/aşağı: sıradaki satıra geç.
        }

        // Satırın sol yarısına tıklamak geri, sağ yarısına tıklamak ileri alır.
        public void OnPointerClick(PointerEventData eventData)
        {
            Vector2 middle = RectTransformUtility.WorldToScreenPoint(eventData.pressEventCamera, valueText.transform.position);
            Step(eventData.position.x < middle.x ? -1 : 1);
        }

        public void OnSubmit(BaseEventData eventData) => Step(1);

        private void Step(int direction)
        {
            int count = GameSettings.GetOptions(setting).Length;
            GameSettings.Set(setting, (GameSettings.Get(setting) + direction + count) % count);
            GameEvents.RaiseSound(SoundId.UiMove);
            Show();
        }

        private void Show() => valueText.text = GameSettings.GetOptions(setting)[GameSettings.Get(setting)];
    }
}
