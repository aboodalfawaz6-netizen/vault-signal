using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace VaultSignal
{
    /// <summary>
    /// Sahne yükler ve geçişi karartarak yumuşatır. Menü butonları OnClick üzerinden bu metotlara bağlanır.
    /// </summary>
    public class SceneLoader : MonoBehaviour
    {
        [Tooltip("Bütün ekranı kaplayan siyah panel.")]
        [SerializeField] private CanvasGroup fade;
        [SerializeField, Min(0.01f)] private float fadeTime = 0.3f;

        private bool isLoading;

        private void Start() => StartCoroutine(FadeTo(0f)); // Sahne karanlıktan açılır.

        /// <summary>Adı verilen sahneyi açar. Sahne, Build Profiles listesinde olmalıdır.</summary>
        public void Load(string sceneName)
        {
            if (isLoading) return; // Çift tıklama sahneyi iki kez yüklemesin.
            isLoading = true;
            StopAllCoroutines();
            StartCoroutine(FadeAndLoad(sceneName));
        }

        /// <summary>Restart: aktif sahneyi baştan yükler, böylece her şey ilk haline döner.</summary>
        public void ReloadCurrent() => Load(SceneManager.GetActiveScene().name);

        private IEnumerator FadeAndLoad(string sceneName)
        {
            fade.blocksRaycasts = true;
            yield return FadeTo(1f);
            SceneManager.LoadScene(sceneName);
        }

        private IEnumerator FadeTo(float target)
        {
            // unscaled: oyun duraklamışken de menüden çıkılabilmeli.
            while (!Mathf.Approximately(fade.alpha, target))
            {
                fade.alpha = Mathf.MoveTowards(fade.alpha, target, Mathf.Min(Time.unscaledDeltaTime, 0.05f) / fadeTime);
                yield return null;
            }
            fade.blocksRaycasts = target > 0f;
        }
    }
}
