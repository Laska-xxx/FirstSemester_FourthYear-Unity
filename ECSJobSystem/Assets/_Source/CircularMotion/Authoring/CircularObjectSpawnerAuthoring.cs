using Unity.Entities;
using UnityEngine;

namespace CircularMotion
{
    public class CircularObjectSpawnerAuthoring : MonoBehaviour
    {
        [SerializeField] private GameObject objectPrefab;
        [SerializeField] private int objectCount;
        [SerializeField] private int columnCount;
        [SerializeField] private float spacing;
        [SerializeField] private bool useParallelJob = true;

        private class CircularObjectSpawnerBaker : Baker<CircularObjectSpawnerAuthoring>
        {
            public override void Bake(CircularObjectSpawnerAuthoring authoring)
            {
                if (authoring.objectPrefab == null)
                    return;

                Entity entity = GetEntity(TransformUsageFlags.None);
                AddComponent(entity, new CircularSpawnData
                {
                    Prefab = GetEntity(authoring.objectPrefab, TransformUsageFlags.Dynamic),
                    ObjectCount = Mathf.Max(1, authoring.objectCount),
                    ColumnCount = Mathf.Max(1, authoring.columnCount),
                    Spacing = Mathf.Max(0.01f, authoring.spacing),
                    UseParallelJob = authoring.useParallelJob
                });
            }
        }
    }
}
