using UnityEngine;
using UnityEngine.Tilemaps;

namespace VaultSignal
{
    /// <summary>
    /// Zemin karosu. Büyük bir deseni karelere böler ve konuma göre doğru parçayı koyar.
    /// Böylece desen 1 değil 8 birimde bir tekrar eder ve göze batmaz.
    /// </summary>
    [CreateAssetMenu(menuName = "Vault Signal/Pattern Tile", fileName = "PatternTile")]
    public class PatternTile : TileBase
    {
        [SerializeField, Min(1)] private int patternSize = 8;
        [Tooltip("Sol alttan başlayarak satır satır.")]
        [SerializeField] private Sprite[] sprites;

        public override void GetTileData(Vector3Int position, ITilemap tilemap, ref TileData tileData)
        {
            int x = Wrap(position.x);
            int y = Wrap(position.y);
            tileData.sprite = sprites[y * patternSize + x];
            tileData.colliderType = Tile.ColliderType.None;
        }

        // C#'ta -1 % 8 = -1'dir; negatif konumlarda da 0-7 arası kalmak için.
        private int Wrap(int value) => (value % patternSize + patternSize) % patternSize;
    }
}
