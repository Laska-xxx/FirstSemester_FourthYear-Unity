using Leopotam.EcsProto;
using UnityEngine;

namespace Features.Counters.Runtime
{
    public class CounterStartup : MonoBehaviour
    {
        [SerializeField] private int counterValue;

        private CounterAspect _aspect;
        private ProtoWorld _world;
        private IProtoSystems _systems;
        private ProtoEntity _counterEntity;

        private void Start()
        {
            _aspect = new CounterAspect();
            _world = new ProtoWorld(_aspect);
            counterValue = _aspect.Counters.NewEntity(out _counterEntity).Value;

            _systems = new ProtoSystems(_world);
            _systems.AddSystem(new IncrementCounterSystem()).Init();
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
    }
}
