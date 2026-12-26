using System;
using System.Collections.Generic;

namespace VaultSignal
{
    /// <summary>
    /// Aynı anda tek bir durum çalıştırır ve geçiş kurallarını uygular.
    /// Hangi durumların olduğunu bilmez; bu yüzden iki düşman da aynı sınıfı kullanır.
    /// </summary>
    public class StateMachine
    {
        private class Transition
        {
            public IState From; // null = hangi durumda olursa olsun
            public IState To;
            public Func<bool> Condition;
        }

        private readonly List<Transition> transitions = new List<Transition>();

        public IState Current { get; private set; }

        public void AddTransition(IState from, IState to, Func<bool> condition)
        {
            transitions.Add(new Transition { From = from, To = to, Condition = condition });
        }

        /// <summary>Her durumdan geçerli geçiş. Öncelikli olması için ilk eklenmelidir.</summary>
        public void AddTransitionFromAny(IState to, Func<bool> condition) => AddTransition(null, to, condition);

        public void ChangeTo(IState next)
        {
            Current?.Exit();
            Current = next;
            Current.Enter();
        }

        /// <summary>Her karede: önce koşulu sağlanan ilk geçişi uygula, sonra durumu çalıştır.</summary>
        public void Tick()
        {
            foreach (Transition transition in transitions)
            {
                bool isFromHere = transition.From == null || transition.From == Current;
                if (!isFromHere || !transition.Condition()) continue;

                ChangeTo(transition.To);
                break; // Karede en fazla bir geçiş.
            }

            Current.Tick();
        }
    }
}
