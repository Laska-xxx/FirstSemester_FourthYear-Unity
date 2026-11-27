using Unity.Burst;
using Unity.Entities;
using Unity.Profiling;
using Unity.Transforms;

namespace CircularMotion
{
    [BurstCompile]
    [UpdateAfter(typeof(CircularObjectSpawnSystem))]
    [UpdateBefore(typeof(TransformSystemGroup))]
    public partial struct CircularMovementSystem : ISystem
    {
        private static readonly ProfilerMarker ScheduleMarker = new ProfilerMarker("CircularMotion.Schedule");
        private static readonly ProfilerMarker MainThreadMarker = new ProfilerMarker("CircularMotion.MainThread");

        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<CircularSpawnData>();
            state.RequireForUpdate<CircularMovementComponent>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            float elapsedTime = (float)SystemAPI.Time.ElapsedTime;
            CircularSpawnData spawnData = SystemAPI.GetSingleton<CircularSpawnData>();

            if (spawnData.UseParallelJob)
            {
                using (ScheduleMarker.Auto())
                {
                    CircularMovementJob job = new CircularMovementJob { ElapsedTime = elapsedTime };
                    state.Dependency = job.ScheduleParallel(state.Dependency);
                }

                return;
            }

            using (MainThreadMarker.Auto())
            {
                foreach (var (transform, movement) in SystemAPI.Query<RefRW<LocalTransform>, RefRO<CircularMovementComponent>>())
                {
                    transform.ValueRW.Position = CircularMovementJob.GetPosition(in movement.ValueRO, elapsedTime);
                }
            }
        }
    }
}
