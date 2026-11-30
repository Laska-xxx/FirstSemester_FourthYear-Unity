using Features.Builders.Data;
using Features.Cities.Data;
using Features.Map.Data;
using Features.Turns.Data;
using Leopotam.EcsProto;

namespace Core
{
    public class GameAspect : IProtoAspect
    {
        public ProtoPool<Tile> Tiles { get; } = new ProtoPool<Tile>();
        public ProtoPool<Builder> Builders { get; } = new ProtoPool<Builder>();
        public ProtoPool<TurnState> Turns { get; } = new ProtoPool<TurnState>();
        public ProtoPool<City> Cities { get; } = new ProtoPool<City>();

        public void Init(ProtoWorld world)
        {
            world.AddAspect(this);
            world.AddPool(Tiles);
            world.AddPool(Builders);
            world.AddPool(Turns);
            world.AddPool(Cities);
        }

        public void PostInit()
        {
        }

        public ProtoWorld World() => Tiles.World();
    }
}
