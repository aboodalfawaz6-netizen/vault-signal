using System;
using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Can tutar ve hasar alır. Oyuncu da düşman da aynı scripti kullanır;
    /// ölünce ne olacağına Died event'ini dinleyen sınıf karar verir.
    /// </summary>
    public class Health : MonoBehaviour, IDamageable
    {
        public event Action<DamageInfo> Damaged;
        public event Action Died;

        public int Current { get; private set; }
        public int Max { get; private set; }

        /// <summary>Kalan canın oranı: 1 = tam, 0 = ölü.</summary>
        public float Fraction => (float)Current / Max;

        /// <summary>Sahibi, Awake içinde kendi ScriptableObject'indeki değeri verir.</summary>
        public void Initialize(int max)
        {
            Max = max;
            Current = max;
        }

        public void TakeDamage(DamageInfo damage)
        {
            if (Current <= 0) return; // Ölüye tekrar vurmak Died'ı ikinci kez tetiklemesin.

            Current = Mathf.Max(0, Current - damage.Amount);
            GameEvents.RaiseHitLanded(); // Hitstop ve ekran sarsıntısı bunu dinler.
            Damaged?.Invoke(damage);

            if (Current == 0) Died?.Invoke();
        }
    }
}
