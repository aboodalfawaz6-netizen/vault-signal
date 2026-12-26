using UnityEngine;

namespace VaultSignal
{
    /// <summary>
    /// Düşmanın görüş konisini oyunda çizer. Koni duvarda kesilir; böylece oyuncu
    /// siperin ne işe yaradığını yazı okumadan görür. Yalnızca görseldir, algılama VisionSensor'dadır.
    /// </summary>
    [RequireComponent(typeof(MeshFilter))]
    public class VisionConeView : MonoBehaviour
    {
        private const float EdgeFade = 0.25f;
        private const int RayCount = 40; // Koni kaç ışınla taranır

        [SerializeField] private VisionSensor vision;
        [SerializeField] private EnemyView enemyView;
        [SerializeField, Range(0f, 1f)] private float alpha = 0.07f;

        private Mesh mesh;
        private readonly Vector3[] vertices = new Vector3[RayCount + 1]; // 0: göz, diğerleri: ışın uçları
        private readonly Color[] colors = new Color[RayCount + 1];

        private void Awake()
        {
            mesh = new Mesh { vertices = vertices, triangles = BuildTriangles() };
            GetComponent<MeshFilter>().mesh = mesh;
        }

        private void OnDestroy() => Destroy(mesh); // Kodla oluşturulan mesh kendiliğinden silinmez.

        private void LateUpdate()
        {
            Color color = enemyView.CurrentColor;
            float alpha = enemyView.IsDark ? 0f : this.alpha;
            color.a = alpha;
            colors[0] = color;
            Color edgeColor = color;
            edgeColor.a = alpha * EdgeFade; // Uca doğru solar; menzil sınırı yumuşak görünür.

            for (int i = 0; i < RayCount; i++)
            {
                // -yarım açıdan +yarım açıya eşit aralıklarla dön.
                float angle = Mathf.Lerp(-vision.ViewAngle / 2f, vision.ViewAngle / 2f, i / (RayCount - 1f));
                Vector2 direction = Quaternion.Euler(0f, 0f, angle) * vision.LookDirection;

                vertices[i + 1] = direction * vision.GetSightDistance(direction);
                colors[i + 1] = edgeColor;
            }

            mesh.vertices = vertices;
            mesh.colors = colors;
            mesh.RecalculateBounds(); // Yoksa kamera, mesh'i eski yerinde sanıp çizmeyebilir.
        }

        // Yelpaze: her üçgen göz noktası ve yan yana iki ışının ucundan oluşur.
        private static int[] BuildTriangles()
        {
            var triangles = new int[(RayCount - 1) * 3];
            for (int i = 0; i < RayCount - 1; i++)
            {
                triangles[i * 3] = 0;
                triangles[i * 3 + 1] = i + 1;
                triangles[i * 3 + 2] = i + 2;
            }

            return triangles;
        }
    }
}
