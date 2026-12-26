using UnityEngine;

namespace VaultSignal
{
    /// <summary>EMP: çevredeki lambaları, lazerleri ve düşman vizörlerini kısa süre kapatır. Hakkı sınırlıdır.</summary>
    public class EmpGadget : MonoBehaviour
    {
        [SerializeField] private GadgetStatsSO stats;
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private GameObject wavePrefab;

        private int charges;
        private float nextUseTime;

        private void Awake() => charges = GameSession.Difficulty.EmpCharges;

        private void OnEnable()
        {
            input.EmpPressed += HandleEmpPressed;
            GameEvents.EmpCellCollected += HandleCellCollected;
        }

        private void OnDisable()
        {
            input.EmpPressed -= HandleEmpPressed;
            GameEvents.EmpCellCollected -= HandleCellCollected;
        }

        private void Start() => GameEvents.RaiseEmpChargesChanged(charges); // HUD ilk değeri buradan alır.

        private void HandleEmpPressed()
        {
            if (Time.time < nextUseTime) return;
            if (charges <= 0)
            {
                GameEvents.RaiseMessage("EMP hücresi yok");
                return;
            }
            nextUseTime = Time.time + stats.EmpCooldown;
            SetCharges(charges - 1);

            Instantiate(wavePrefab, transform.position, Quaternion.identity);
            GameEvents.RaiseSound(SoundId.Emp);
            // Kimin etkileneceğini bilmez; her cihazdaki EmpReceiver uzaklığına kendisi bakar.
            GameEvents.RaiseEmpFired(transform.position, stats.EmpRadius, stats.EmpDuration);
        }

        private void HandleCellCollected() => SetCharges(charges + 1);

        private void SetCharges(int value)
        {
            charges = value;
            GameEvents.RaiseEmpChargesChanged(charges);
        }
    }
}
