using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Yakındaki düşmanlara oyuncunun yerini bildirir.
    /// Onların Warden mı Drone mu olduğunu bilmez; IAlertable olmaları yeterlidir.
    /// </summary>
    public class AlarmEmitter : MonoBehaviour
    {
        [Tooltip("Alarmı duyabilecek layer: Enemy.")]
        [SerializeField] private LayerMask alertLayers;

        /// <summary>
        /// Alarmı verir. Duyanlardan, oyuncuya benden daha uzak olan en yakın müttefiki bulursa
        /// true döner: yanına kaçılabilecek güvenli müttefik odur.
        /// </summary>
        public bool Raise(Vector2 playerPosition, float radius, out Vector2 allyPosition)
        {
            Vector2 origin = transform.position;
            float ownDistance = Vector2.Distance(origin, playerPosition);
            float bestDistance = float.MaxValue;
            allyPosition = origin;
            GameEvents.RaiseSoundAt(SoundId.Alarm, origin);

            // Ses gibi yayılır: duvarlar alarmı kesmez, bu yüzden raycast yok.
            foreach (Collider2D other in Physics2D.OverlapCircleAll(origin, radius, alertLayers))
            {
                if (other.gameObject == gameObject) continue;
                if (!other.TryGetComponent(out IAlertable ally)) continue;

                ally.ReceiveAlert(playerPosition);

                Vector2 position = other.transform.position;
                float distance = Vector2.Distance(origin, position);
                bool isSafe = Vector2.Distance(position, playerPosition) > ownDistance;
                if (!isSafe || distance >= bestDistance) continue;

                bestDistance = distance;
                allyPosition = position;
            }

            return bestDistance < float.MaxValue;
        }
    }
}
