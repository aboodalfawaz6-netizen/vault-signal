using System.Collections.Generic;
using UnityEngine;

namespace VaultSignal
{
    /// <summary>Etkisiz hale gelmiş düşman. Bulunmamış olanlar listede durur; muhafızlar onları arar.</summary>
    public class FallenBody : MonoBehaviour
    {
        private static readonly List<FallenBody> undiscovered = new List<FallenBody>();
        public static IReadOnlyList<FallenBody> Undiscovered => undiscovered;

        private void OnEnable() => undiscovered.Add(this);
        private void OnDisable() => undiscovered.Remove(this);

        /// <summary>Her beden yalnızca bir kez alarm sebebi olur.</summary>
        public void MarkDiscovered() => undiscovered.Remove(this);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => undiscovered.Clear();
    }
}
