namespace VaultSignal
{
    /// <summary>EMP yemiş düşman: durur ve hiçbir şey görmez. Süre bitince aramaya başlar.</summary>
    public class StunnedState : IState
    {
        private readonly EnemyBrain enemy;

        public StunnedState(EnemyBrain enemy) => this.enemy = enemy;

        public void Enter()
        {
            enemy.Follower.Stop();
            enemy.Awareness.IsBlinded = true;
        }

        public void Tick() { }

        public void Exit() => enemy.Awareness.IsBlinded = false;
    }
}
