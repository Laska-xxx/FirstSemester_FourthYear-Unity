using System.Collections.Generic;
using Core;
using Features.Map.View;
using Leopotam.EcsProto;
using UnityEngine;

namespace Features.Map.Runtime
{
    public class TileMap : MonoBehaviour
    {
        [SerializeField] private TileView[] tiles;

        private readonly Dictionary<Vector2Int, ProtoEntity> _entities = new();
        private readonly Dictionary<Vector2Int, TileView> _views = new();
        private TileView _selectedTile;

        public void Init(GameAspect aspect)
        {
            SetSelection(null);
            _entities.Clear();
            _views.Clear();

            foreach (var tile in tiles)
            {
                aspect.Tiles.NewEntity(out var entity) = tile.CreateData();
                _entities.Add(tile.Coordinates, entity);
                _views.Add(tile.Coordinates, tile);
                tile.SetImprovement(default);
            }
        }

        public bool TryGetEntity(Vector2Int coordinates, out ProtoEntity entity)
        {
            return _entities.TryGetValue(coordinates, out entity);
        }

        public ProtoEntity GetEntity(Vector2Int coordinates)
        {
            return _entities[coordinates];
        }

        public TileView GetView(Vector2Int coordinates)
        {
            return _views[coordinates];
        }

        public void SetSelection(TileView tile)
        {
            if (_selectedTile == tile)
                return;

            if (_selectedTile != null)
                _selectedTile.SetSelected(false);

            _selectedTile = tile;

            if (_selectedTile != null)
                _selectedTile.SetSelected(true);
        }

        public static int GetDistance(Vector2Int from, Vector2Int to)
        {
            var delta = to - from;
            return Mathf.Abs(delta.x) + Mathf.Abs(delta.y);
        }
    }
}
