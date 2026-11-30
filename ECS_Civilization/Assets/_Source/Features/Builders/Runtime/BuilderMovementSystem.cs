using Core;
using Features.Builders.Data;
using Features.Map.Data;
using Features.Map.Runtime;
using Leopotam.EcsProto;
using UnityEngine;

namespace Features.Builders.Runtime
{
    public class BuilderMovementSystem : IProtoInitSystem, IProtoRunSystem
    {
        private readonly TileMap _map;
        private readonly ProtoIt _builders = new ProtoIt(new[] { typeof(Builder) });
        private GameAspect _aspect;

        public BuilderMovementSystem(TileMap map)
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
                if (!builder.MoveTarget.HasValue)
                    continue;

                var target = builder.MoveTarget.Value;
                builder.MoveTarget = null;
                builder.ActionResult = TryMove(ref builder, target);
            }
        }

        private BuilderActionResult TryMove(ref Builder builder, Vector2Int target)
        {
            if (TileMap.GetDistance(builder.Coordinates, target) != 1)
                return BuilderActionResult.OutOfRange;

            if (!_map.TryGetEntity(target, out var tile) || _aspect.Tiles.Get(tile).Terrain == TerrainType.Water)
                return BuilderActionResult.Blocked;

            if (builder.MovementPoints == 0)
                return BuilderActionResult.NoMovement;

            builder.Coordinates = target;
            builder.MovementPoints--;
            return BuilderActionResult.Moved;
        }
    }
}
