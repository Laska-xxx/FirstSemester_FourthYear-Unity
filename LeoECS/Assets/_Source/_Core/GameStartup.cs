using Features.Balls.Data;
using Features.Balls.Runtime;
using Features.Counters.Runtime;
using Leopotam.EcsProto;
using UnityEngine;

namespace Core
{
    public class GameStartup : MonoBehaviour
    {
        [SerializeField] private Transform ball;
        [SerializeField] private float forwardSpeed;
        [SerializeField] private float lateralAmplitude;
        [SerializeField] private float lateralFrequency;
        [SerializeField] private int counterValue;

        private GameAspect _aspect;
        private ProtoWorld _world;
        private IProtoSystems _systems;
        private ProtoEntity _counterEntity;

        private void Start()
        {
            _aspect = new GameAspect();
            _world = new ProtoWorld(_aspect);
            counterValue = _aspect.Counters.NewEntity(out _counterEntity).Value;

            if (ball != null)
                CreateBallEntity();

            _systems = new ProtoSystems(_world);
            _systems
                .AddSystem(new IncrementCounterSystem())
                .AddSystem(new BallMovementSystem())
                .Init();
        }

        private void Update()
        {
            _systems.Run();
            counterValue = _aspect.Counters.Get(_counterEntity).Value;
        }

        private void OnDestroy()
        {
            _systems?.Destroy();
            _world?.Destroy();

            _systems = null;
            _world = null;
            _aspect = null;
        }

        private void CreateBallEntity()
        {
            _aspect.BallMovements.NewEntity(out _) = new BallMovement
            {
                Transform = ball,
                StartPosition = ball.position,
                ForwardSpeed = forwardSpeed,
                Amplitude = lateralAmplitude,
                Frequency = lateralFrequency
            };
        }
    }
}
