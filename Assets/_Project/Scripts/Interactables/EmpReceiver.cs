using UnityEngine;

namespace VaultSignal
{
    /// <summary>EMP dalgasını dinler; yarıçapın içindeyse aynı nesnedeki IDisruptable'ı kapatır.</summary>
    public class EmpReceiver : MonoBehaviour
    {
        private IDisruptable device;

        private void Awake() => device = GetComponent<IDisruptable>();
        private void OnEnable() => GameEvents.EmpFired += HandleEmpFired;
        private void OnDisable() => GameEvents.EmpFired -= HandleEmpFired;

        private void HandleEmpFired(Vector2 center, float radius, float duration)
        {
            if (Vector2.Distance(center, transform.position) <= radius) device.Disrupt(duration);
        }
    }
}
