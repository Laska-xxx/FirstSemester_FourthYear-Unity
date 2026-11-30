using Core;
using Features.Builders.Data;
using Features.Map.Data;
using Features.Map.Runtime;
using Leopotam.EcsProto;

namespace Features.Builders.Runtime
{
    public class TileImprovementSystem : IProtoInitSystem, IProtoRunSystem
    {
        private readonly TileMap _map;
        private readonly ProtoIt _builders = new ProtoIt(new[] { typeof(Builder) });
        private GameAspect _aspect;

        public TileImprovementSystem(TileMap map)
        {
            _map = map;
        }

        public void Init(IProtoSystems systems)
        {
            var world = systems.World();
            _aspect = (GameAspect)world.Aspect(typeof(GameAspect));
            _builders.Init(world);
        }

        public void Run()
        {
            foreach (var entity in _builders)
            {
                ref var builder = ref _aspect.Builders.Get(entity);
                if (!builder.ImproveRequested)
                    continue;

                builder.ImproveRequested = false;
                builder.ActionResult = TryImprove(ref builder);
            }
        }

        public static ImprovementType GetAvailableImprovement(in Tile tile)
        {
            if (tile.Improvement != ImprovementType.None || !tile.IsWorked || tile.IsCityCenter)
                return ImprovementType.None;

            return tile.Terrain switch
            {
                TerrainType.Plains => ImprovementType.Farm,
                TerrainType.Hills => ImprovementType.Mine,
                _ => ImprovementType.None
            };
        }

        private BuilderActionResult TryImprove(ref Builder builder)
        {
            if (builder.Charges == 0)
                return BuilderActionResult.NoCharges;

            if (!_map.TryGetEntity(builder.Coordinates, out var entity))
                return BuilderActionResult.InvalidTerrain;

            ref var tile = ref _aspect.Tiles.Get(entity);
            if (tile.Improvement != ImprovementType.None)
                return BuilderActionResult.AlreadyImproved;

            var improvement = GetAvailableImprovement(tile);
            if (improvement == ImprovementType.None)
                return BuilderActionResult.InvalidTerrain;

            tile.Improvement = improvement;
            builder.Charges--;

            return improvement == ImprovementType.Farm ? BuilderActionResult.FarmBuilt : BuilderActionResult.MineBuilt;
        }
    }
}
