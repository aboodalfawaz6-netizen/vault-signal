using UnityEngine;
using UnityEngine.Tilemaps;

namespace VaultSignal
{
    /// <summary>
    /// Duvar karosu. 8 komşusuna bakıp kendine uyan parçayı seçer; köşe ve kenarlar kendiliğinden birleşir.
    /// Her komşu bir bittir: 1 K, 2 KD, 4 D, 8 GD, 16 G, 32 GB, 64 B, 128 KB. Toplam, 0-255 arası bir maskedir.
    /// </summary>
    [CreateAssetMenu(menuName = "Vault Signal/Blob Tile", fileName = "BlobTile")]
    public class BlobTile : TileBase
    {
        private static readonly Vector3Int[] Neighbours =
        {
            new Vector3Int(0, 1, 0), new Vector3Int(1, 1, 0), new Vector3Int(1, 0, 0), new Vector3Int(1, -1, 0),
            new Vector3Int(0, -1, 0), new Vector3Int(-1, -1, 0), new Vector3Int(-1, 0, 0), new Vector3Int(-1, 1, 0)
        };

        [Tooltip("Sprite'ların maskeleri, küçükten büyüğe. sprites ile aynı sırada.")]
        [SerializeField] private int[] masks;
        [Tooltip("Çeşitler art arda: önce düz duvarın 47 parçası, sonra havalandırmalı 47 parça...")]
        [SerializeField] private Sprite[] sprites;

        // Bir karo değişince komşularının da görünümü değişebilir.
        public override void RefreshTile(Vector3Int position, ITilemap tilemap)
        {
            tilemap.RefreshTile(position);
            foreach (Vector3Int offset in Neighbours) tilemap.RefreshTile(position + offset);
        }

        public override void GetTileData(Vector3Int position, ITilemap tilemap, ref TileData tileData)
        {
            int index = System.Array.IndexOf(masks, GetMask(position, tilemap));
            int variantCount = sprites.Length / masks.Length;
            tileData.sprite = sprites[index + masks.Length * GetVariant(position, variantCount)];
            tileData.colliderType = Tile.ColliderType.Grid;
        }

        private int GetMask(Vector3Int position, ITilemap tilemap)
        {
            int mask = 0;
            for (int i = 0; i < Neighbours.Length; i++)
            {
                if (tilemap.GetTile(position + Neighbours[i]) == this) mask |= 1 << i;
            }

            // Köşegen komşu, yalnızca iki yanındaki kenar da doluysa görünüşü etkiler.
            // Bu sadeleştirme 256 olasılığı 47 farklı parçaya indirir.
            for (int corner = 1; corner < 8; corner += 2)
            {
                bool hasBothSides = (mask & (1 << (corner - 1))) != 0 && (mask & (1 << ((corner + 1) % 8))) != 0;
                if (!hasBothSides) mask &= ~(1 << corner);
            }
            return mask;
        }

        // Konumdan üretilen sabit "rastgelelik": aynı karo her açılışta aynı görünür.
        private static int GetVariant(Vector3Int position, int count)
        {
            return Mathf.Abs(position.x * 7 + position.y * 13) % count;
        }
    }
}
