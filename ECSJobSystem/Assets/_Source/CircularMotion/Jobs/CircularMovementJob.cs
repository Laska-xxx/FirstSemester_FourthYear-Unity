using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace CircularMotion
{
    [BurstCompile]
    public partial struct CircularMovementJob : IJobEntity
    {
        public float ElapsedTime;

        public void Execute(ref LocalTransform transform, in CircularMovementComponent movement)
        {
            transform.Position = GetPosition(in movement, ElapsedTime);
        }

        public static float3 GetPosition(in CircularMovementComponent movement, float elapsedTime)
        {
            float angle = elapsedTime * movement.MoveSpeed;
            math.sincos(angle, out float sin, out float cos);
            return movement.OrbitCenter + new float3(cos, 0f, sin) * movement.Radius;
        }
    }
}
