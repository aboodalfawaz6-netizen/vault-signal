using UnityEngine;

namespace VaultSignal
{
    /// <summary>Toplanabilir nesneleri yavaşça döndürüp büyütür küçültür; göze çarpmalarını sağlar.</summary>
    public class Bob : MonoBehaviour
    {
        [SerializeField] private float degreesPerSecond = 40f;
        [SerializeField] private float pulseAmount = 0.06f;
        [SerializeField] private float pulseSpeed = 3f;

        private void Update()
        {
            transform.Rotate(0f, 0f, degreesPerSecond * Time.deltaTime);
            transform.localScale = Vector3.one * (1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount);
        }
    }
}
