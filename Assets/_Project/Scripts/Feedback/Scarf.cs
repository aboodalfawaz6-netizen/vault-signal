using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Oyuncunun atkısı. Bir ip gibi davranır: her nokta öncekini izler ama ondan
    /// en fazla bir "halka boyu" uzakta kalır. Animasyon çizmeden doğal bir savrulma verir.
    /// </summary>
    [RequireComponent(typeof(LineRenderer))]
    public class Scarf : MonoBehaviour
    {
        private const int PointCount = 9;

        [Tooltip("Atkının bağlandığı nokta: ense.")]
        [SerializeField] private Transform anchor;
        [SerializeField, Min(0.01f)] private float segmentLength = 0.075f;
        [SerializeField, Min(0f)] private float swayAmount = 0.02f;

        private readonly Vector3[] points = new Vector3[PointCount];
        private LineRenderer line;

        private void Awake()
        {
            line = GetComponent<LineRenderer>();
            line.positionCount = PointCount;
            for (int i = 0; i < PointCount; i++) points[i] = anchor.position;
        }

        private void LateUpdate()
        {
            points[0] = anchor.position;
            for (int i = 1; i < PointCount; i++)
            {
                // Uca doğru büyüyen hafif dalga: dururken de canlı görünür.
                float wave = Mathf.Sin(Time.time * 3f - i * 0.7f) * swayAmount * i / PointCount;
                points[i] += anchor.right * wave - anchor.up * (0.25f * Time.deltaTime);

                Vector3 fromPrevious = points[i] - points[i - 1];
                points[i] = points[i - 1] + Vector3.ClampMagnitude(fromPrevious, segmentLength);
            }
            line.SetPositions(points);
        }
    }
}
