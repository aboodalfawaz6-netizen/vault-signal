using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Oyuncuyu hareket ettirir. Rigidbody2D'nin hızını yazan TEK sınıf budur;
    /// dash de hızı kendisi yazmaz, buradan ister.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMotor : MonoBehaviour
    {
        [SerializeField] private PlayerStatsSO stats;
        [SerializeField] private PlayerInputReader input;

        private Rigidbody2D body;
        private float ramp; // 0 = duruyor, 1 = tam hız
        private float currentMaxSpeed;
        private bool isOverridden;
        private Vector2 overrideVelocity;

        /// <summary>Son hareket yönü (uzunluğu 1). Oyuncu dursa da korunur.</summary>
        public Vector2 Facing { get; private set; } = Vector2.down;

        /// <summary>Sızma tuşu basılı ve dash atmıyor: yavaş, sessiz ve daha zor görünür.</summary>
        public bool IsSneaking => input.IsSneakHeld && !isOverridden;

        /// <summary>Gerçek hız. Duvara yaslanınca tuş basılı olsa da 0'a yaklaşır.</summary>
        public float CurrentSpeed => body.linearVelocity.magnitude;

        private void Awake() => body = GetComponent<Rigidbody2D>();

        // Yön her karede okunur, çünkü girdi kare hızında gelir.
        private void Update()
        {
            Vector2 move = input.Move;
            if (move != Vector2.zero) Facing = move.normalized;
        }

        // Hız fizik adımında yazılır, böylece hareket kare hızından bağımsız olur.
        private void FixedUpdate()
        {
            body.linearVelocity = isOverridden ? overrideVelocity : CalculateMoveVelocity();
        }

        private Vector2 CalculateMoveVelocity()
        {
            // Analog çubuk yarım itilirse hedef 0.5 olur ve oyuncu yavaş yürür.
            float target = Mathf.Min(input.Move.magnitude, 1f);
            float time = target > ramp ? stats.AccelerationTime : stats.DecelerationTime;

            // ramp'i hedefe sabit adımla yaklaştır: 0'dan 1'e tam "time" saniyede ulaşır.
            ramp = Mathf.MoveTowards(ramp, target, Time.fixedDeltaTime / time);

            // Koşu ile sızma arasında hız sıçramasın diye üst sınır da yumuşak değişir.
            float limit = IsSneaking ? stats.SneakSpeed : stats.MaxSpeed;
            currentMaxSpeed = Mathf.MoveTowards(currentMaxSpeed, limit, stats.MaxSpeed * Time.fixedDeltaTime / stats.AccelerationTime);

            // Eğri, doğrusal ramp'i yumuşak kalkış ve duruşa çevirir.
            return Facing * (stats.SpeedCurve.Evaluate(ramp) * currentMaxSpeed);
        }

        /// <summary>Yürümeden bir yöne döner. Etkisizleştirme, hedefe bakmak için kullanır.</summary>
        public void Face(Vector2 direction) => Facing = direction.normalized;

        /// <summary>Normal hareketi geçici olarak devre dışı bırakıp sabit hız uygular.</summary>
        public void SetVelocityOverride(Vector2 velocity)
        {
            isOverridden = true;
            overrideVelocity = velocity;
        }

        public void ClearVelocityOverride() => isOverridden = false;
    }
}
