using Features.Balls.Data;
using Features.Balls.Runtime;
using Features.Counters.Runtime;
using Leopotam.EcsProto;
using UnityEngine;

namespace Core
{
    public class GameStartup : MonoBehaviour
    {
        [SerializeField] private Transform ballPrefab;
        [SerializeField] private int ballCount = 1000;
        [SerializeField] private float forwardSpeed;
        [SerializeField] private float lateralAmplitude;
        [SerializeField] private float lateralFrequency;
        [SerializeField] private int counterValue;

        private GameAspect _aspect;
        private ProtoWorld _world;
        private IProtoSystems _systems;
        private ProtoEntity _counterEntity;
        private const float BallSpacing = 1.25f;

        private void Start()
        {
            _aspect = new GameAspect();
            _world = new ProtoWorld(_aspect);
            counterValue = _aspect.Counters.NewEntity(out _counterEntity).Value;

            if (ballPrefab != null && ballCount > 0)
                CreateBalls();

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

        private void CreateBalls()
        {
            int columns = Mathf.CeilToInt(Mathf.Sqrt(ballCount));
            int rows = (ballCount - 1) / columns + 1;
            var gridCenterOffset = new Vector3(columns - 1, rows - 1, 0f) * (BallSpacing * 0.5f);
            var firstPosition = transform.position - gridCenterOffset;

            for (int index = 0; index < ballCount; index++)
            {
                var offset = new Vector3(index % columns, index / columns, 0f) * BallSpacing;
                var ball = Instantiate(ballPrefab, firstPosition + offset, ballPrefab.rotation, transform);
                CreateBallEntity(ball);
            }
        }

        private void CreateBallEntity(Transform ball)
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
