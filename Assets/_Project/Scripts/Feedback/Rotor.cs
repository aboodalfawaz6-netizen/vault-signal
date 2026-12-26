using UnityEngine;

namespace VaultSignal
{
    /// <summary>Drone pervaneleri. EMP yiyince yavaşlayıp durur, sonra yeniden hızlanır.</summary>
    public class Rotor : MonoBehaviour
    {
        [SerializeField] private EnemyBrain brain;
        [SerializeField] private Transform[] blades;
        [SerializeField] private float degreesPerSecond = 1400f;
        [SerializeField] private float response = 3f;

        private float speed;

        private void Update()
        {
            float target = brain.IsDisrupted ? 0f : degreesPerSecond;
            speed = Mathf.Lerp(speed, target, response * Time.deltaTime);
            for (int i = 0; i < blades.Length; i++)
            {
                float direction = i % 2 == 0 ? 1f : -1f; // Yan yana pervaneler ters döner.
                blades[i].Rotate(0f, 0f, direction * speed * Time.deltaTime);
            }
        }
    }
}
