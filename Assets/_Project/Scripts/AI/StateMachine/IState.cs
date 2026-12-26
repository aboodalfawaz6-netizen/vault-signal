namespace VaultSignal
{
    /// <summary>
    /// Bir düşman davranışı. Durum yalnızca "ne yapacağını" bilir;
    /// "ne zaman başka duruma geçileceğini" bilmez, o kurallar Brain'dedir.
    /// </summary>
    public interface IState
    {
        void Enter(); // Duruma girerken bir kez
        void Tick();  // Durumdayken her karede
        void Exit();  // Durumdan çıkarken bir kez
    }
}
