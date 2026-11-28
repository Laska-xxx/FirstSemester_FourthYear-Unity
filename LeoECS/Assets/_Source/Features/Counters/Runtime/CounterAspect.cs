using Features.Counters.Data;
using Leopotam.EcsProto;

namespace Features.Counters.Runtime
{
    public class CounterAspect : IProtoAspect
    {
        public ProtoPool<Counter> Counters { get; } = new ProtoPool<Counter>();

        public void Init(ProtoWorld world)
        {
            world.AddAspect(this);
            world.AddPool(Counters);
        }

        public void PostInit()
        {
        }

        public ProtoWorld World() => Counters.World();
    }
}
