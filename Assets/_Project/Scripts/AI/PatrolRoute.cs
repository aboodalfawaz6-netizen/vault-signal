using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Devriye rotası. Alt nesnelerin (child) konumları sırayla devriye noktalarıdır.
    /// Tek noktalı rota, sabit nöbetçi demektir.
    /// </summary>
    public class PatrolRoute : MonoBehaviour
    {
        public int Count => transform.childCount;

        public Vector2 GetPoint(int index) => transform.GetChild(index).position;

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.green;
            for (int i = 0; i < Count; i++)
            {
                Gizmos.DrawWireSphere(GetPoint(i), 0.2f);
                Gizmos.DrawLine(GetPoint(i), GetPoint((i + 1) % Count));
            }
        }
    }
}
