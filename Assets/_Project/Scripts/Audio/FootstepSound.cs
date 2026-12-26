using System;
using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Yürüme animasyonundaki Animation Event, ayağın yere bastığı karede PlayFootstep'i çağırır.
    /// Böylece ses ile görüntü her zaman aynı anda olur; ayrı bir zamanlayıcı gerekmez.
    /// </summary>
    public class FootstepSound : MonoBehaviour
    {
        public event Action Stepped;

        // Koşu ve sızma klipleri harmanlanırken ikisinin de event'i gelir; yalnızca baskın olanı say.
        public void PlayFootstep(AnimationEvent step)
        {
            if (step.animatorClipInfo.weight > 0.5f) Stepped?.Invoke();
        }
    }
}
