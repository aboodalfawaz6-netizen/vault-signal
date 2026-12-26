namespace VaultSignal
{
    /// <summary>Oyundaki ses efektleri. Hangi dosyanın çalınacağı SoundLibrarySO'da seçilir.</summary>
    public enum SoundId
    {
        Footstep,
        Dash,
        Swing,
        Hit,
        PlayerHurt,
        Shot,
        CorePickup,
        Spotted,
        Alarm,
        DoorOpen,
        Break,
        Victory,
        GameOver,
        EnemyDown // Sona eklendi: araya eklemek SoundLibrary'deki kayıtları kaydırırdı.
    }
}
