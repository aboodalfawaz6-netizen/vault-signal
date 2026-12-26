using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Güvenlik kapısı. Kapalıyken yolu, görüşü ve mermiyi keser (Obstacle layer).
    /// Yalnızca açılır; kapanabilseydi üstünde duran karakteri sıkıştırabilirdi.
    /// </summary>
    public class Door : MonoBehaviour
    {
        [SerializeField] private GridObstacle obstacle;
        [SerializeField] private SpriteRenderer view;
        [SerializeField] private Sprite openSprite;

        private bool isOpen;

        /// <summary>Şalterin UnityEvent'i bunu çağırır.</summary>
        public void Open()
        {
            if (isOpen) return;

            isOpen = true;
            view.sprite = openSprite;
            obstacle.Clear();
            GameEvents.RaiseSound(SoundId.DoorOpen);
        }
    }
}
