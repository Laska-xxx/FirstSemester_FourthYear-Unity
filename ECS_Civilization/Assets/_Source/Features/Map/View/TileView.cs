using Features.Map.Data;
using UnityEngine;

namespace Features.Map.View
{
    public class TileView : MonoBehaviour
    {
        [SerializeField] private Vector2Int coordinates;
        [SerializeField] private TerrainType terrain;
        [SerializeField] private bool isCityCenter;
        [SerializeField] private bool isWorked;
        [SerializeField] private SpriteRenderer selection;
        [SerializeField] private GameObject improvementMarker;

        public Vector2Int Coordinates => coordinates;

        public Tile CreateData()
        {
            return new Tile
            {
                Coordinates = coordinates,
                Terrain = terrain,
                IsCityCenter = isCityCenter,
                IsWorked = isWorked
            };
        }

        public void SetSelected(bool selected)
        {
            selection.enabled = selected;
        }

        public void SetImprovement(ImprovementType improvement)
        {
            if (improvementMarker != null)
                improvementMarker.SetActive(improvement != ImprovementType.None);
        }
    }
}
