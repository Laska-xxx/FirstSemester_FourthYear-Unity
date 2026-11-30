using Features.Builders.Runtime;
using Features.Builders.View;
using Features.Cities.Runtime;
using Features.Map.Data;
using Features.Map.Runtime;
using Features.Map.View;
using Features.Turns.Data;
using Features.Turns.Runtime;
using Features.UI;
using Leopotam.EcsProto;
using UnityEngine;

namespace Core
{
    public class GameStartup : MonoBehaviour
    {
        [SerializeField] private TileMap tileMap;
        [SerializeField] private BuilderView builderView;
        [SerializeField] private MapConfigSO mapConfig;
        [SerializeField] private GameHud gameHud;

        private GameAspect _aspect;
        private ProtoWorld _world;
        private IProtoSystems _systems;
        private ProtoEntity _builderEntity;
        private ProtoEntity _turnEntity;
        private ProtoEntity _cityEntity;
        private TileView _selectedTile;
        private bool _updateRequested;
        private bool _focusBuilderRequested;

        private bool CanPlay => _aspect != null && !_aspect.Cities.Get(_cityEntity).IsComplete;

        private void Start()
        {
            InitGame();
            gameHud.ImprovementRequested += RequestImprovement;
            gameHud.EndTurnRequested += RequestEndTurn;
            gameHud.RestartRequested += Restart;
        }

        private void InitGame()
        {
            _aspect = new GameAspect();
            _world = new ProtoWorld(_aspect);
            tileMap.Init(_aspect);
            _aspect.Builders.NewEntity(out _builderEntity) = builderView.CreateData();
            _aspect.Turns.NewEntity(out _turnEntity) = new TurnState { Number = 1 };
            _aspect.Cities.NewEntity(out _cityEntity);

            _systems = new ProtoSystems(_world);
            _systems
                .AddSystem(new BuilderMovementSystem(tileMap))
                .AddSystem(new TileImprovementSystem(tileMap))
                .AddSystem(new TurnSystem())
                .AddSystem(new CityIncomeSystem(mapConfig, _turnEntity))
                .Init();

            var builder = _aspect.Builders.Get(_builderEntity);
            _selectedTile = tileMap.GetView(builder.Coordinates);
            _focusBuilderRequested = false;
            _updateRequested = true;
        }

        private void Update()
        {
            if (!_updateRequested)
                return;

            _updateRequested = false;
            _systems.Run();

            var builder = _aspect.Builders.Get(_builderEntity);
            var builderTileView = tileMap.GetView(builder.Coordinates);
            var builderTileEntity = tileMap.GetEntity(builder.Coordinates);
            var builderTile = _aspect.Tiles.Get(builderTileEntity);
            builderView.SetPosition(builderTileView.transform.position);
            builderTileView.SetImprovement(builderTile.Improvement);

            if (_focusBuilderRequested)
            {
                _focusBuilderRequested = false;
                _selectedTile = builderTileView;
            }

            tileMap.SetSelection(_selectedTile);
            var turn = _aspect.Turns.Get(_turnEntity);
            var city = _aspect.Cities.Get(_cityEntity);
            gameHud.Render(turn.Number, city, builder, TileImprovementSystem.GetAvailableImprovement(builderTile));

            var tile = _aspect.Tiles.Get(tileMap.GetEntity(_selectedTile.Coordinates));
            gameHud.ShowTile(tile, mapConfig.GetYield(tile));
        }

        private void OnDestroy()
        {
            gameHud.ImprovementRequested -= RequestImprovement;
            gameHud.EndTurnRequested -= RequestEndTurn;
            gameHud.RestartRequested -= Restart;
            DestroyGame();
        }

        private void DestroyGame()
        {
            _systems?.Destroy();
            _world?.Destroy();
        }

        public void SelectTile(TileView tile)
        {
            if (!CanPlay || tile == null)
                return;

            _selectedTile = tile;
            _updateRequested = true;

            ref var builder = ref _aspect.Builders.Get(_builderEntity);
            builder.ActionResult = default;
            builder.MoveTarget = tile.Coordinates != builder.Coordinates ? tile.Coordinates : null;
        }

        private void RequestEndTurn()
        {
            if (!CanPlay)
                return;

            _aspect.Turns.Get(_turnEntity).EndRequested = true;
            _updateRequested = true;
        }

        private void RequestImprovement()
        {
            if (!CanPlay)
                return;

            ref var builder = ref _aspect.Builders.Get(_builderEntity);
            builder.ImproveRequested = true;
            _focusBuilderRequested = true;
            _updateRequested = true;
        }

        private void Restart()
        {
            DestroyGame();
            InitGame();
        }
    }
}
