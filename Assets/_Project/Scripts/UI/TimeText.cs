using UnityEngine;

namespace VaultSignal
{
    /// <summary>Saniyeyi "03:27" biçimine çevirir.</summary>
    public static class TimeText
    {
        public static string Format(float seconds)
        {
            int whole = Mathf.FloorToInt(seconds);
            return $"{whole / 60:00}:{whole % 60:00}";
        }
    }
}
