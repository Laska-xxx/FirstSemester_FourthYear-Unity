using UnityEngine;

namespace Features.Map.Data
{
    [CreateAssetMenu(fileName = "MapConfigSO", menuName = "Map/Map Config")]
    public class MapConfigSO : ScriptableObject
    {
        [field: SerializeField, Min(0)] public int PlainsFood { get; private set; } = 2;
        [field: SerializeField, Min(0)] public int HillsProduction { get; private set; } = 2;
        [field: SerializeField, Min(0)] public int ForestFood { get; private set; } = 1;
        [field: SerializeField, Min(0)] public int ForestProduction { get; private set; } = 1;
        [field: SerializeField, Min(0)] public int WaterFood { get; private set; } = 1;
        [field: SerializeField, Min(1)] public int FarmFood { get; private set; } = 2;
        [field: SerializeField, Min(1)] public int MineProduction { get; private set; } = 2;

        public Vector2Int GetYield(in Tile tile)
        {
            var income = tile.Terrain switch
            {
                TerrainType.Plains => new Vector2Int(PlainsFood, 0),
                TerrainType.Hills => new Vector2Int(0, HillsProduction),
                TerrainType.Forest => new Vector2Int(ForestFood, ForestProduction),
                TerrainType.Water => new Vector2Int(WaterFood, 0),
                _ => Vector2Int.zero
            };

            if (tile.Improvement == ImprovementType.Farm)
                income.x += FarmFood;

            if (tile.Improvement == ImprovementType.Mine)
                income.y += MineProduction;

            return income;
        }
    }
}
