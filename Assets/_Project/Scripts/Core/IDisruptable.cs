namespace VaultSignal
{
    /// <summary>EMP ile bir süre devre dışı kalabilen her şey: lamba, lazer, drone, muhafız vizörü.</summary>
    public interface IDisruptable
    {
        void Disrupt(float duration);
    }
}
