using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

namespace CircularMotion
{
    public class CircularPositionGizmos : MonoBehaviour
    {
        [SerializeField] private bool showPositions;
        [SerializeField, Min(1)] private int markerLimit = 100;
        [SerializeField, Min(0.01f)] private float markerRadius = 0.3f;

        private World _world;
        private EntityQuery _query;

        private void OnDrawGizmos()
        {
            if (!Application.isPlaying || !isActiveAndEnabled || !showPositions || markerLimit < 1)
                return;

            World world = World.DefaultGameObjectInjectionWorld;
            if (world == null || !world.IsCreated)
                return;

            if (_world != world)
            {
                ReleaseQuery();
                _world = world;
                _query = world.EntityManager.CreateEntityQuery(
                    ComponentType.ReadOnly<CircularMovementComponent>(), ComponentType.ReadOnly<LocalTransform>());
            }

            _query.CompleteDependency();
            ComponentTypeHandle<LocalTransform> transformHandle = world.EntityManager.GetComponentTypeHandle<LocalTransform>(true);
            using NativeArray<ArchetypeChunk> chunks = _query.ToArchetypeChunkArray(Allocator.Temp);

            Color previousColor = Gizmos.color;
            Gizmos.color = Color.yellow;
            int remaining = markerLimit;

            foreach (ArchetypeChunk chunk in chunks)
            {
                NativeArray<LocalTransform> transforms = chunk.GetNativeArray(ref transformHandle);
                int count = Mathf.Min(remaining, transforms.Length);
                for (int i = 0; i < count; i++)
                    Gizmos.DrawWireSphere(transforms[i].Position, markerRadius);

                remaining -= count;
                if (remaining == 0)
                    break;
            }

            Gizmos.color = previousColor;
        }

        private void OnDisable()
        {
            ReleaseQuery();
        }

        private void ReleaseQuery()
        {
            if (_world != null && _world.IsCreated)
                _query.Dispose();

            _world = null;
        }
    }
}
