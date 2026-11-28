using UnityEngine;

namespace Features.Balls.Data
{
    public struct BallMovement
    {
        public Transform Transform;
        public Vector3 StartPosition;
        public float ForwardSpeed;
        public float Amplitude;
        public float Frequency;
        public float ElapsedTime;
    }
}
