namespace VaultSignal
{
    /// <summary>Oyuncunun Interact tuşuyla kullanabildiği nesneler: şalter, kapı paneli.</summary>
    public interface IInteractable
    {
        /// <summary>Ekranda gösterilecek kısa ipucu, örneğin "Kapıyı aç".</summary>
        string Prompt { get; }

        void Interact();
    }
}
