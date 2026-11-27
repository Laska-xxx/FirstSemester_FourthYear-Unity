using Unity.Entities;

namespace CircularMotion
{
    public struct CircularSpawnData : IComponentData
    {
        public Entity Prefab;
        public int ObjectCount;
        public int ColumnCount;
        public float Spacing;
        public bool UseParallelJob;
    }
}
