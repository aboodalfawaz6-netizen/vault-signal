using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Düşmanın oyuncu hakkında bildikleri: görüyor mu, ne kadar şüpheli, en son nerede gördü?
    /// Göz (VisionSensor), kulak (NoiseMade) ve telsizden (ReceiveAlert) gelen bilgiyi birleştirir.
    /// Ne yapılacağına karar vermez; o iş EnemyBrain'indir.
    /// </summary>
    public class EnemyAwareness : MonoBehaviour, IAlertable
    {
        private const float WallHearingFactor = 0.55f; // Duvar arkasından ses bu kadar uzağa gider
        private const float BodyCheckInterval = 0.3f;

        [SerializeField] private VisionSensor vision;
        [Tooltip("Sesi boğan layer: Wall.")]
        [SerializeField] private LayerMask wallLayers;

        private EnemyStatsSO stats;
        private PlayerVisibility player;
        private float lastSeenTime = float.NegativeInfinity; // Hiç görmedi
        private float nextBodyCheck;

        /// <summary>Fark etme göstergesi: 0 = habersiz, 1 = gördü.</summary>
        public float Detection { get; private set; }

        /// <summary>Oyuncu görüş alanında ve gösterge dolu.</summary>
        public bool SeesPlayer { get; private set; }

        public bool IsAlerted { get; private set; }
        public Vector2 LastKnownPosition { get; private set; }
        public bool HasLostPlayer => Time.time - lastSeenTime > stats.LoseSightTime;

        /// <summary>EMP sırasında true: vizör kapalıdır, hiçbir şey görmez.</summary>
        public bool IsBlinded { get; set; }

        public void Initialize(EnemyStatsSO enemyStats)
        {
            stats = enemyStats;
            player = FindFirstObjectByType<PlayerVisibility>(); // Sahne başında bir kez.
        }

        private void OnEnable() => GameEvents.NoiseMade += HandleNoise;
        private void OnDisable() => GameEvents.NoiseMade -= HandleNoise;

        /// <summary>EnemyBrain her karede, karar vermeden önce çağırır.</summary>
        public void Tick()
        {
            Vector2 position = Vector2.zero;
            bool isVisible = !IsBlinded && vision.TrySeeTarget(out position);
            UpdateDetection(isVisible, position);

            SeesPlayer = isVisible && Detection >= 1f;
            if (SeesPlayer)
            {
                LastKnownPosition = position;
                lastSeenTime = Time.time;
                return;
            }
            // Bir şey gördü ama emin değil: gidip baksın.
            if (isVisible && Detection >= stats.SuspicionThreshold) ReceiveAlert(position);
            if (!IsBlinded) LookForBodies();
        }

        // Gösterge yakında, aydınlıkta ve ayaktayken hızlı; uzakta, karanlıkta ve sızarken yavaş dolar.
        private void UpdateDetection(bool isVisible, Vector2 position)
        {
            if (!isVisible)
            {
                Detection = Mathf.MoveTowards(Detection, 0f, stats.DetectionDecay * Time.deltaTime);
                return;
            }
            float distance = Vector2.Distance(transform.position, position) / stats.ViewRange;
            float timeToDetect = Mathf.Lerp(stats.NearDetectionTime, stats.FarDetectionTime, distance);
            float speed = player.Level * GameSession.Difficulty.DetectionSpeed / timeToDetect;
            Detection = Mathf.MoveTowards(Detection, 1f, speed * Time.deltaTime);
        }

        private void HandleNoise(Vector2 position, float radius)
        {
            if (IsBlinded) return;
            bool isMuffled = Physics2D.Linecast(transform.position, position, wallLayers);
            float hearingRadius = isMuffled ? radius * WallHearingFactor : radius;
            if (Vector2.Distance(transform.position, position) <= hearingRadius) ReceiveAlert(position);
        }

        // Yerde yatan bir arkadaşını gören muhafız şüphelenir. Bu yüzden iz bırakmamak önemlidir.
        private void LookForBodies()
        {
            if (Time.time < nextBodyCheck) return;
            nextBodyCheck = Time.time + BodyCheckInterval;

            foreach (FallenBody body in FallenBody.Undiscovered)
            {
                if (!vision.CanSee(body.transform.position)) continue;
                body.MarkDiscovered();
                GameEvents.RaiseSoundAt(SoundId.Alarm, transform.position);
                ReceiveAlert(body.transform.position);
                return; // Liste değişti; bu turda devam edilmez.
            }
        }

        /// <summary>IAlertable: telsiz, ses veya darbe, bakılması gereken yeri söyler.</summary>
        public void ReceiveAlert(Vector2 lastKnownPosition)
        {
            if (SeesPlayer) return; // Kendi gözü daha güncel bilgi veriyor.
            LastKnownPosition = lastKnownPosition;
            IsAlerted = true;
        }

        public void ClearAlert() => IsAlerted = false;
    }
}
