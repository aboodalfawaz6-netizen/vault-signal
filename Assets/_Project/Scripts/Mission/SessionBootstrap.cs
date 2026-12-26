using UnityEngine;
using UnityEngine.SceneManagement;

namespace VaultSignal
{
    /// <summary>Sektör açılınca oturumu hazırlar. Zorluğu okuyan her scriptten önce çalışması gerekir.</summary>
    [DefaultExecutionOrder(-100)]
    public class SessionBootstrap : MonoBehaviour
    {
        [Tooltip("Sahne menüden değil doğrudan açılırsa kullanılır.")]
        [SerializeField] private DifficultySO defaultDifficulty;

        private void Awake() => GameSession.EnterSector(SceneManager.GetActiveScene().name, defaultDifficulty);
    }
}
