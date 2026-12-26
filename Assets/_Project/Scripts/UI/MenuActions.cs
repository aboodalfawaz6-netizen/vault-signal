using UnityEngine;

namespace VaultSignal
{
    /// <summary>Menü butonlarının OnClick ile çağırdığı komutlar. Sahne yükleme SceneLoader'dadır.</summary>
    public class MenuActions : MonoBehaviour
    {
        // Esc tuşuyla aynı event: devam etme kuralı tek yerde (GameStateManager) kalır.
        public void Resume() => GameEvents.RaisePauseRequested();

        public void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false; // Application.Quit editörde çalışmaz.
#else
            Application.Quit();
#endif
        }
    }
}
