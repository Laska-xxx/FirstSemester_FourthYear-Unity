using UnityEngine;

namespace Features.Map.Data
{
    public enum TerrainType
    {
        Plains,
        Hills,
        Forest,
        Water
    }

    public enum ImprovementType
    {
        None,
        Farm,
        Mine
    }

    public struct Tile
    {
        public Vector2Int Coordinates;
        public TerrainType Terrain;
        public ImprovementType Improvement;
        public bool IsCityCenter;
        public bool IsWorked;
    }
}
