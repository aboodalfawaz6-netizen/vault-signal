using UnityEngine;

namespace VaultSignal
{
    /// <summary>Alarm duyabilen düşmanlar. Konum, oyuncunun son görüldüğü yerdir.</summary>
    public interface IAlertable
    {
        void ReceiveAlert(Vector2 lastKnownPosition);
    }
}
