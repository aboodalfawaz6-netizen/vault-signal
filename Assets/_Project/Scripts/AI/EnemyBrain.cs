using System;
using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// İki düşmanın ortak kısmı: oyuncu hakkında bildiklerini tutar ve state machine'i çalıştırır.
    /// Hangi durumların olduğunu ve geçiş kurallarını alt sınıf (Warden, Sentinel) belirler.
    /// </summary>
    public abstract class EnemyBrain : MonoBehaviour, IAlertable
    {
        [SerializeField] private VisionSensor vision;
        [SerializeField] private PathFollower follower;
        [SerializeField] private Health health;
        [Tooltip("Sahnedeki devriye rotası.")]
        [SerializeField] private PatrolRoute route;

        protected readonly StateMachine machine = new StateMachine();
        protected PatrolState patrol;
        protected SearchState search;

        private AlertLevel announcedAlert = AlertLevel.Calm;
        private float lastSeenTime = float.NegativeInfinity; // Hiç görmedi

        /// <summary>Vuruş veya ateş anı. Animasyon bunu dinler.</summary>
        public event Action Attacked;

        // Durumların kullandığı parçalar
        public VisionSensor Vision => vision;
        public PathFollower Follower => follower;
        public Health Health => health;
        public Vector2 Position => transform.position;

        // Oyuncu hakkında bilinenler
        public bool SeesPlayer { get; private set; }
        public bool IsAlerted { get; private set; }
        public Vector2 LastKnownPosition { get; private set; }
        public bool HasLostPlayer => Time.time - lastSeenTime > Stats.LoseSightTime;
        public float DistanceToPlayer => Vector2.Distance(Position, LastKnownPosition);

        public AlertLevel Alert
        {
            get
            {
                if (machine.Current == patrol) return AlertLevel.Calm;
                return machine.Current == search ? AlertLevel.Suspicious : AlertLevel.Hostile;
            }
        }

        protected abstract EnemyStatsSO Stats { get; }

        /// <summary>Alt sınıf kendi durumlarını oluşturur ve geçişleri ekler.</summary>
        protected abstract void BuildStateMachine();

        private void Awake()
        {
            health.Initialize(Stats.MaxHealth);
            patrol = new PatrolState(this, Stats, route);
            search = new SearchState(this, Stats);
            BuildStateMachine();
        }

        private void OnEnable()
        {
            health.Damaged += HandleDamaged;
            health.Died += HandleDied;
        }

        private void OnDisable()
        {
            health.Damaged -= HandleDamaged;
            health.Died -= HandleDied;
            AnnounceAlert(AlertLevel.Calm); // Ölen düşman alarmı açık bırakmasın.
        }

        private void Start() => machine.ChangeTo(patrol);

        // Sıra: önce algıla, sonra karar ver ve uygula.
        private void Update()
        {
            Sense();
            machine.Tick();
            AnnounceAlert(Alert);
        }

        // Yalnızca değişince duyurur; HUD her karede uyarılmaz.
        private void AnnounceAlert(AlertLevel level)
        {
            if (level == announcedAlert) return;

            announcedAlert = level;
            GameEvents.RaiseEnemyAlertChanged(this, level);
        }

        /// <summary>Saldırı durumları, vurdukları anda çağırır.</summary>
        public void NotifyAttacked() => Attacked?.Invoke();

        private void Sense()
        {
            SeesPlayer = vision.TrySeeTarget(out Vector2 position);
            if (!SeesPlayer) return;

            LastKnownPosition = position;
            lastSeenTime = Time.time;
        }

        /// <summary>IAlertable: alarm veya darbe, düşmana bakması gereken yeri söyler.</summary>
        public void ReceiveAlert(Vector2 lastKnownPosition)
        {
            if (SeesPlayer) return; // Kendi gözü daha güncel bilgi veriyor.

            LastKnownPosition = lastKnownPosition;
            IsAlerted = true;
        }

        public void ClearAlert() => IsAlerted = false;

        public void LookAtPlayer() => vision.TurnTowards(LastKnownPosition - Position);
        public void LookAlongPath() => vision.TurnTowards(follower.Direction);

        // Arkadan vurulan düşman, darbenin geldiği yöne bakmaya gider.
        private void HandleDamaged(DamageInfo damage) => ReceiveAlert(Position - damage.Direction);

        private void HandleDied()
        {
            GameEvents.RaiseSound(SoundId.EnemyDown);
            Destroy(gameObject);
        }

#if UNITY_EDITOR
        // Scene görünümünde düşmanın üstünde aktif durumun adı yazar. Build'e girmez.
        private void OnDrawGizmos()
        {
            if (machine.Current == null) return;
            UnityEditor.Handles.Label(transform.position + Vector3.up, machine.Current.GetType().Name);
        }
#endif
    }
}
