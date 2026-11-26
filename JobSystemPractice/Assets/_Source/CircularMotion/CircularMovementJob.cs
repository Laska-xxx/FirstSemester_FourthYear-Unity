using Unity.Burst;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

namespace CircularMotion
{
    [BurstCompile]
    public struct CircularMovementJob : IJobParallelForTransform
    {
        public Vector3 Center;
        public int ObjectCount;
        public int RingCount;
        public float Radius;
        public float RingSpacing;
        public float Angle;

        public void Execute(int index, TransformAccess transform)
        {
            transform.position = GetPosition(index);
        }

        public Vector3 GetPosition(int index)
        {
            int ringIndex = index % RingCount;
            int indexInRing = index / RingCount;
            int objectsInRing = (ObjectCount - 1 - ringIndex) / RingCount + 1;
            float radius = Radius + ringIndex * RingSpacing;
            float objectAngle = Angle + indexInRing * (2f * math.PI / objectsInRing);

            math.sincos(objectAngle, out float sin, out float cos);
            return Center + new Vector3(cos * radius, 0f, sin * radius);
        }
    }
}
