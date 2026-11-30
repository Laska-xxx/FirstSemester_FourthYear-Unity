using Core;
using Features.Builders.Runtime;
using Features.Cities.Data;
using Features.Map.Data;
using Features.Turns.Data;
using Leopotam.EcsProto;
using UnityEngine;

namespace Features.Cities.Runtime
{
    public class CityIncomeSystem : IProtoInitSystem, IProtoRunSystem
    {
        private readonly MapConfigSO _config;
        private readonly ProtoIt _tiles = new ProtoIt(new[] { typeof(Tile) });
        private readonly ProtoIt _cities = new ProtoIt(new[] { typeof(City) });
        private readonly ProtoEntity _turnEntity;
        private GameAspect _aspect;

        public CityIncomeSystem(MapConfigSO config, ProtoEntity turnEntity)
        {
            _config = config;
            _turnEntity = turnEntity;
        }

        public void Init(IProtoSystems systems)
        {
            var world = systems.World();
            _aspect = (GameAspect)world.Aspect(typeof(GameAspect));
            _tiles.Init(world);
            _cities.Init(world);
        }

        public void Run()
        {
            var income = Vector2Int.zero;
            bool hasImprovedTile = false;
            bool hasAvailableImprovement = false;
            foreach (var entity in _tiles)
            {
                ref var tile = ref _aspect.Tiles.Get(entity);
                if (!tile.IsWorked)
                    continue;

                income += _config.GetYield(tile);
                hasImprovedTile |= tile.Improvement != ImprovementType.None;
                hasAvailableImprovement |= TileImprovementSystem.GetAvailableImprovement(tile) != ImprovementType.None;
            }

            bool collectIncome = _aspect.Turns.Get(_turnEntity).Advanced;
            foreach (var entity in _cities)
            {
                ref var city = ref _aspect.Cities.Get(entity);
                city.IncomePerTurn = income;
                city.IsComplete = hasImprovedTile && !hasAvailableImprovement;
                if (collectIncome)
                    city.Stockpile += income;
            }
        }
    }
}
