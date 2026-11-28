using Core;
using Features.Counters.Data;
using Leopotam.EcsProto;

namespace Features.Counters.Runtime
{
    public class IncrementCounterSystem : IProtoInitSystem, IProtoRunSystem
    {
        private readonly ProtoIt _counters = new ProtoIt(new[] { typeof(Counter) });
        private ProtoPool<Counter> _counterPool;

        public void Init(IProtoSystems systems)
        {
            var world = systems.World();
            var aspect = (GameAspect)world.Aspect(typeof(GameAspect));

            _counterPool = aspect.Counters;
            _counters.Init(world);
        }

        public void Run()
        {
            foreach (var entity in _counters)
            {
                ref var counter = ref _counterPool.Get(entity);
                counter.Value++;
            }
        }
    }
}
