using System;
using UnityEngine;

namespace VaultSignal
{
    /// <summary>Hangi olayda hangi sesin, ne kadar yüksek çalınacağını tutar.</summary>
    [CreateAssetMenu(menuName = "Vault Signal/Sound Library", fileName = "SoundLibrary")]
    public class SoundLibrarySO : ScriptableObject
    {
        [Serializable]
        public struct Entry
        {
            public SoundId id;
            [Tooltip("Birden fazlaysa her seferinde rastgele biri çalar; tekrar hissi azalır.")]
            public AudioClip[] clips;
            [Range(0f, 1f)] public float volume;
        }

        [SerializeField] private Entry[] entries;

        public bool TryGet(SoundId id, out Entry result)
        {
            foreach (Entry entry in entries)
            {
                if (entry.id != id) continue;

                result = entry;
                return true;
            }

            result = default;
            return false;
        }
    }
}
