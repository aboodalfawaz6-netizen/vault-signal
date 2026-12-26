using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Yakındaki etkileşimli nesneyi hatırlar, tuşa basılınca kullanır.
    /// Nesnenin şalter mi başka bir şey mi olduğunu bilmez; IInteractable yeterlidir.
    /// </summary>
    public class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader input;

        private IInteractable nearby;

        private void OnEnable() => input.InteractPressed += HandleInteractPressed;
        private void OnDisable() => input.InteractPressed -= HandleInteractPressed;

        private void HandleInteractPressed()
        {
            nearby?.Interact();
            AnnouncePrompt(); // Şalter kullanıldıysa ipucu kaybolmalı.
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.TryGetComponent(out IInteractable interactable)) return;

            nearby = interactable;
            AnnouncePrompt();
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            // Karşılaştırma şart: başka bir nesneden çıkarken yakındakini unutmayalım.
            if (!other.TryGetComponent(out IInteractable interactable) || interactable != nearby) return;

            nearby = null;
            AnnouncePrompt();
        }

        private void AnnouncePrompt()
        {
            GameEvents.RaisePromptChanged(nearby != null ? nearby.Prompt : string.Empty);
        }
    }
}
