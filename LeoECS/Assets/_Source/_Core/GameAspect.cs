using Features.Balls.Data;
using Features.Counters.Data;
using Leopotam.EcsProto;

namespace Core
{
    public class GameAspect : IProtoAspect
    {
        public ProtoPool<Counter> Counters { get; } = new ProtoPool<Counter>();
        public ProtoPool<BallMovement> BallMovements { get; } = new ProtoPool<BallMovement>();

        public void Init(ProtoWorld world)
        {
            world.AddAspect(this);
            world.AddPool(Counters);
            world.AddPool(BallMovements);
        }

        public void PostInit()
        {
        }

        public ProtoWorld World() => Counters.World();
    }
}
