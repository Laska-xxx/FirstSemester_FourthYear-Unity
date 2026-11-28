using Core;
using Features.Balls.Data;
using Leopotam.EcsProto;
using Unity.Profiling;
using UnityEngine;

namespace Features.Balls.Runtime
{
    public class BallMovementSystem : IProtoInitSystem, IProtoRunSystem
    {
        private static readonly ProfilerMarker MovementMarker = new ProfilerMarker("BallMovementSystem.Run");

        private readonly ProtoIt _balls = new ProtoIt(new[] { typeof(BallMovement) });
        private ProtoPool<BallMovement> _ballMovementPool;

        public void Init(IProtoSystems systems)
        {
            var world = systems.World();
            var aspect = (GameAspect)world.Aspect(typeof(GameAspect));

            _ballMovementPool = aspect.BallMovements;
            _balls.Init(world);
        }

        public void Run()
        {
            using (MovementMarker.Auto())
            {
                float deltaTime = Time.deltaTime;

                foreach (var entity in _balls)
                {
                    ref var movement = ref _ballMovementPool.Get(entity);
                    movement.ElapsedTime += deltaTime;

                    float phase = 0.5f + movement.ElapsedTime * movement.Frequency * 2f;
                    float lateralOffset = (Mathf.PingPong(phase, 1f) * 2f - 1f) * movement.Amplitude;

                    var position = movement.StartPosition;
                    position.x += lateralOffset;
                    position.z += movement.ElapsedTime * movement.ForwardSpeed;
                    movement.Transform.position = position;
                }
            }
        }
    }
}
