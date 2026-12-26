using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Animator parametrelerinin adları. Oyuncu ve düşmanlar aynı Animator Controller'ı kullanır.
    /// Hash: metin yerine sayı ile arama daha hızlıdır ve ad tek yerde yazılır.
    /// </summary>
    public static class AnimatorParameters
    {
        public static readonly int Speed = Animator.StringToHash("Speed");
        public static readonly int Stunned = Animator.StringToHash("Stunned");
        public static readonly int Attack = Animator.StringToHash("Attack");
        public static readonly int Takedown = Animator.StringToHash("Takedown");
        public static readonly int Interact = Animator.StringToHash("Interact");
        public static readonly int Dash = Animator.StringToHash("Dash");
        public static readonly int Hit = Animator.StringToHash("Hit");
        public static readonly int Victory = Animator.StringToHash("Victory");
        public static readonly int Death = Animator.StringToHash("Death");
    }
}
