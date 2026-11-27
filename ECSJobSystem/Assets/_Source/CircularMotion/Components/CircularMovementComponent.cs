using Unity.Entities;
using Unity.Mathematics;

namespace CircularMotion
{
    public struct CircularMovementComponent : IComponentData
    {
        public float MoveSpeed;
        public float Radius;
        public float3 OrbitCenter;
    }
}
