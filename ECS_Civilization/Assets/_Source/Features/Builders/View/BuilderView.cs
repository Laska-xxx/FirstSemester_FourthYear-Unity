using Features.Builders.Data;
using UnityEngine;

namespace Features.Builders.View
{
    public class BuilderView : MonoBehaviour
    {
        [SerializeField] private Vector2Int startingTile = new Vector2Int(1, 3);
        [SerializeField, Min(1)] private int movementPoints = 2;
        [SerializeField, Min(1)] private int charges = 3;
        [SerializeField] private Vector2 tileOffset = new Vector2(0f, 0.18f);

        public Builder CreateData()
        {
            return new Builder
            {
                Coordinates = startingTile,
                MovementPoints = movementPoints,
                MaxMovementPoints = movementPoints,
                Charges = charges,
                MaxCharges = charges
            };
        }

        public void SetPosition(Vector3 tilePosition)
        {
            transform.position = tilePosition + (Vector3)tileOffset;
        }
    }
}
