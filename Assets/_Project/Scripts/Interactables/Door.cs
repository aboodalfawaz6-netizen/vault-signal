using System.Collections;
using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Çift kanatlı güvenlik kapısı. Kapalıyken yolu, görüşü ve mermiyi keser (Obstacle layer).
    /// Yalnızca açılır; kapanabilseydi üstünde duran karakteri sıkıştırabilirdi.
    /// </summary>
    public class Door : MonoBehaviour
    {
        [SerializeField] private GridObstacle obstacle;
        [Tooltip("Yukarı ve aşağı kayan iki kanat.")]
        [SerializeField] private Transform upperLeaf;
        [SerializeField] private Transform lowerLeaf;
        [SerializeField, Min(0f)] private float slideDistance = 0.94f;
        [SerializeField, Min(0.05f)] private float slideTime = 0.6f;
        [SerializeField] private SpriteRenderer[] lamps;
        [SerializeField] private Color openColor = Color.green;

        private bool isOpen;

        /// <summary>Şalterin UnityEvent'i bunu çağırır.</summary>
        public void Open()
        {
            if (isOpen) return;
            isOpen = true;
            foreach (SpriteRenderer lamp in lamps) lamp.color = openColor;
            GameEvents.RaiseSoundAt(SoundId.DoorOpen, transform.position);
            GameEvents.RaiseMessage("Kapı açıldı");
            obstacle.Clear();
            StartCoroutine(Slide());
        }

        // Oyuncu kilitli kapıya dokununca ne yapacağını öğrenir. Açılınca collider kapanır, burası çalışmaz.
        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.TryGetComponent(out PlayerMotor _)) GameEvents.RaiseMessage("Kapı kilitli. Şalteri bul");
        }

        private IEnumerator Slide()
        {
            Vector3 upperStart = upperLeaf.localPosition;
            Vector3 lowerStart = lowerLeaf.localPosition;
            for (float t = 0f; t < 1f; t += Time.deltaTime / slideTime)
            {
                Vector3 offset = Vector3.up * (Mathf.SmoothStep(0f, 1f, t) * slideDistance);
                upperLeaf.localPosition = upperStart + offset;
                lowerLeaf.localPosition = lowerStart - offset;
                yield return null;
            }
        }
    }
}
