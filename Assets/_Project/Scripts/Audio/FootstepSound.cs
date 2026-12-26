using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Koşu animasyonundaki Animation Event, ayağın yere bastığı karede bunu çağırır.
    /// Böylece ses ile görüntü her zaman aynı anda olur; ayrı bir zamanlayıcı gerekmez.
    /// </summary>
    public class FootstepSound : MonoBehaviour
    {
        public void PlayFootstep() => GameEvents.RaiseSound(SoundId.Footstep);
    }
}
