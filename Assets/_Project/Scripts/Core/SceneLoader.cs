using UnityEngine;
using UnityEngine.SceneManagement;

namespace VaultSignal
{
    /// <summary>Sahne yükler. Menü butonları OnClick üzerinden bu metotlara bağlanır.</summary>
    public class SceneLoader : MonoBehaviour
    {
        /// <summary>Adı verilen sahneyi açar. Sahne, Build Profiles listesinde olmalıdır.</summary>
        public void Load(string sceneName) => SceneManager.LoadScene(sceneName);

        /// <summary>Restart: aktif sahneyi baştan yükler, böylece her şey ilk haline döner.</summary>
        public void ReloadCurrent() => SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
