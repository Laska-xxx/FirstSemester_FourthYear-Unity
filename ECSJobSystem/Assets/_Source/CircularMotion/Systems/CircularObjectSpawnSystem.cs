using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace CircularMotion
{
    public partial struct CircularObjectSpawnSystem : ISystem
    {
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<CircularSpawnData>();
        }

        public void OnUpdate(ref SystemState state)
        {
            CircularSpawnData spawnData = SystemAPI.GetSingleton<CircularSpawnData>();
            EntityManager entityManager = state.EntityManager;
            if (!entityManager.Exists(spawnData.Prefab))
                return;

            CircularMovementComponent movement = entityManager.GetComponentData<CircularMovementComponent>(spawnData.Prefab);
            LocalTransform transform = entityManager.GetComponentData<LocalTransform>(spawnData.Prefab);
            int columns = math.min(spawnData.ColumnCount, spawnData.ObjectCount);
            int rows = (spawnData.ObjectCount - 1) / columns + 1;
            float3 gridCenter = new float3(columns - 1, 0f, rows - 1) * (spawnData.Spacing * 0.5f);

            using NativeArray<Entity> objects = new NativeArray<Entity>(spawnData.ObjectCount, Allocator.Temp);
            entityManager.Instantiate(spawnData.Prefab, objects);

            for (int i = 0; i < objects.Length; i++)
            {
                movement.OrbitCenter = new float3(i % columns, 0f, i / columns) * spawnData.Spacing - gridCenter;
                transform.Position = CircularMovementJob.GetPosition(in movement, 0f);
                entityManager.SetComponentData(objects[i], movement);
                entityManager.SetComponentData(objects[i], transform);
            }

            state.Enabled = false;
        }
    }
}
