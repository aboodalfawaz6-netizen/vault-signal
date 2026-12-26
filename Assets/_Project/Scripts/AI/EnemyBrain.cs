using System;
using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// İki düşmanın ortak kısmı: state machine'i çalıştırır ve durumların kullandığı parçaları sunar.
    /// Hangi durumların olduğunu ve geçiş kurallarını alt sınıf (Warden, Sentinel) belirler.
    /// </summary>
    [RequireComponent(typeof(EnemyAwareness))]
    public abstract class EnemyBrain : MonoBehaviour, IDisruptable
    {
        [SerializeField] private EnemyAwareness awareness;
        [SerializeField] private VisionSensor vision;
        [SerializeField] private PathFollower follower;
        [SerializeField] private Health health;

        [Tooltip("Sahnedeki devriye rotası.")]
        [SerializeField] private PatrolRoute route;

        protected readonly StateMachine machine = new StateMachine();
        protected PatrolState patrol;
        protected SearchState search;
        protected StunnedState stunned;

        private AlertLevel announcedAlert = AlertLevel.Calm;
        private float disruptedUntil;

        /// <summary>Vuruş veya ateş anı. Animasyon bunu dinler.</summary>
        public event Action Attacked;

        // Durumların kullandığı parçalar
        public EnemyAwareness Awareness => awareness;
        public VisionSensor Vision => vision;
        public PathFollower Follower => follower;
        public Health Health => health;
        public Vector2 Position => transform.position;
        public float DistanceToPlayer => Vector2.Distance(Position, awareness.LastKnownPosition);

        /// <summary>F1 görünümünde düşmanın üstünde yazar.</summary>
        public string StateName => machine.Current == null ? "-" : machine.Current.GetType().Name.Replace("State", "");

        public bool IsDisrupted => Time.time < disruptedUntil;

        /// <summary>Oyuncudan habersiz veya sersemlemiş: sessizce etkisizleştirilebilir.</summary>
        public bool IsUnaware => machine.Current == patrol || machine.Current == stunned;

        public AlertLevel Alert
        {
            get
            {
                if (machine.Current == patrol) return AlertLevel.Calm;
                bool isUnsure = machine.Current == search || machine.Current == stunned;
                return isUnsure ? AlertLevel.Suspicious : AlertLevel.Hostile;
            }
        }

        protected abstract EnemyStatsSO Stats { get; }

        /// <summary>Alt sınıf kendi durumlarını oluşturur ve geçişleri ekler.</summary>
        protected abstract void BuildStateMachine();

        private void Awake()
        {
            health.Initialize(Stats.MaxHealth);
            awareness.Initialize(Stats);
            patrol = new PatrolState(this, Stats, route);
            search = new SearchState(this, Stats, FindFirstObjectByType<SuspicionMap>());
            stunned = new StunnedState(this);

            // İlk eklenen geçiş en önceliklidir: EMP her davranışı keser.
            machine.AddTransitionFromAny(stunned, () => IsDisrupted && machine.Current != stunned);
            machine.AddTransition(stunned, search, () => !IsDisrupted);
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
            machine.Current?.Exit(); // Ölen düşman haritadaki ve ekipteki yerini bırakır.
            AnnounceAlert(AlertLevel.Calm); // Ölen düşman alarmı açık bırakmasın.
        }

        private void Start() => machine.ChangeTo(patrol);

        // Sıra: önce algıla, sonra karar ver ve uygula.
        private void Update()
        {
            awareness.Tick();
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

        /// <summary>IDisruptable: EMP. Zırhlı muhafız drone'dan daha kısa süre etkilenir.</summary>
        public void Disrupt(float duration) => disruptedUntil = Time.time + duration * Stats.EmpSensitivity;

        public void LookAtPlayer() => vision.TurnTowards(awareness.LastKnownPosition - Position);

        public void LookAlongPath() => vision.TurnTowards(follower.Direction);

        // Arkadan vurulan düşman, darbenin geldiği yöne bakmaya gider.
        private void HandleDamaged(DamageInfo damage) => awareness.ReceiveAlert(Position - damage.Direction);

        private void HandleDied()
        {
            GameEvents.RaiseSoundAt(SoundId.EnemyDown, Position);
            Destroy(gameObject);
        }
    }
}
