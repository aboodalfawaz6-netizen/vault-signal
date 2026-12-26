using UnityEngine;

namespace VaultSignal
{
    /// <summary>SuspicionMap'i yere ısı haritası olarak çizer: her kare bir piksel, olasılık ne kadar yüksekse o kadar parlak.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class SuspicionHeatView : MonoBehaviour
    {
        [SerializeField] private SuspicionMap map;
        [SerializeField] private Color color = new Color(1f, 0.35f, 0.1f);
        [Tooltip("Olasılıklar çok küçük olduğu için görünür hale getiren çarpan.")]
        [SerializeField, Min(1f)] private float brightness = 2f;

        private Texture2D texture;
        private Color[] pixels;

        private void Start()
        {
            texture = new Texture2D(map.Size.x, map.Size.y) { filterMode = FilterMode.Point };
            pixels = new Color[map.Size.x * map.Size.y];
            // Piksel başına 1 birim: her piksel tam bir ızgara karesini kaplar.
            var area = new Rect(0f, 0f, map.Size.x, map.Size.y);
            GetComponent<SpriteRenderer>().sprite = Sprite.Create(texture, area, Vector2.zero, 1f);
        }

        private void LateUpdate()
        {
            for (int y = 0; y < map.Size.y; y++)
            {
                for (int x = 0; x < map.Size.x; x++)
                {
                    float alpha = Mathf.Clamp01(Mathf.Sqrt(map.GetChance(x, y)) * brightness) * 0.7f;
                    pixels[y * map.Size.x + x] = new Color(color.r, color.g, color.b, alpha);
                }
            }
            texture.SetPixels(pixels);
            texture.Apply();
        }

        private void OnDestroy() => Destroy(texture);
    }
}
