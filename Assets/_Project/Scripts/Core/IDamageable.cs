namespace VaultSignal
{
    /// <summary>Hasar alabilen her şey: oyuncu, düşman, kırılabilir siper.</summary>
    public interface IDamageable
    {
        void TakeDamage(DamageInfo damage);
    }
}
