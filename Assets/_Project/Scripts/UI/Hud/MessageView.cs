using System.Collections;
using TMPro;
using UnityEngine;

namespace VaultSignal
{
    /// <summary>Kısa bilgi yazıları: "Gizli veri ele geçirildi", "EMP hücresi yok". Belirir, bekler, solar.</summary>
    public class MessageView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup group;
        [SerializeField] private TMP_Text label;
        [SerializeField, Min(0.1f)] private float showTime = 2f;
        [SerializeField, Min(0.01f)] private float fadeTime = 0.35f;

        private void OnEnable()
        {
            GameEvents.MessageShown += Show;
            group.alpha = 0f;
        }

        private void OnDisable() => GameEvents.MessageShown -= Show;

        private void Show(string message)
        {
            StopAllCoroutines(); // Yeni yazı eskisinin yerini hemen alır.
            label.text = message;
            StartCoroutine(ShowRoutine());
        }

        private IEnumerator ShowRoutine()
        {
            group.alpha = 1f;
            yield return new WaitForSeconds(showTime);
            while (group.alpha > 0f)
            {
                group.alpha -= Time.deltaTime / fadeTime;
                yield return null;
            }
        }
    }
}
