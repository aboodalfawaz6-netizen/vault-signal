using UnityEngine;
using UnityEngine.Events;

namespace VaultSignal
{
    /// <summary>
    /// Tek kullanımlık şalter. Neyi çalıştırdığını bilmez: bağlantı Inspector'daki
    /// UnityEvent ile kurulur, bu yüzden aynı script kapı da açar lazer de kapatır.
    /// </summary>
    public class Switch : MonoBehaviour, IInteractable
    {
        [SerializeField] private string prompt = "Kapıyı aç";
        [SerializeField] private SpriteRenderer view;
        [SerializeField] private Sprite usedSprite;
        [SerializeField] private UnityEvent activated;

        private bool isUsed;

        // Kullanılmış şalter ipucu göstermez.
        public string Prompt => isUsed ? string.Empty : prompt;

        public void Interact()
        {
            if (isUsed) return;

            isUsed = true;
            view.sprite = usedSprite;
            activated.Invoke();
        }
    }
}
