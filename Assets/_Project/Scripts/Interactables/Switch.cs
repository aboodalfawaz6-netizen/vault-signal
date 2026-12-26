using UnityEngine;
using UnityEngine.Events;

namespace VaultSignal
{
    /// <summary>
    /// Tek kullanımlık konsol. Neyi çalıştırdığını bilmez: bağlantı Inspector'daki
    /// UnityEvent ile kurulur, bu yüzden aynı script kapı da açar lazer de kapatır.
    /// </summary>
    public class Switch : MonoBehaviour, IInteractable
    {
        [SerializeField] private string prompt = "Kapıyı aç";
        [Tooltip("Konsolun ekranı; kullanılınca renk değiştirir.")]
        [SerializeField] private SpriteRenderer screen;
        [SerializeField] private Color usedColor = Color.green;
        [SerializeField] private UnityEvent activated;

        private bool isUsed;

        // Kullanılmış konsol ipucu göstermez.
        public string Prompt => isUsed ? string.Empty : prompt;

        public void Interact()
        {
            if (isUsed) return;
            isUsed = true;
            screen.color = usedColor;
            GameEvents.RaiseSound(SoundId.Interact);
            activated.Invoke();
        }
    }
}
