using UnityEngine;

namespace Features.Builders.Data
{
    public enum BuilderActionResult
    {
        None,
        Moved,
        OutOfRange,
        NoMovement,
        Blocked,
        FarmBuilt,
        MineBuilt,
        NoCharges,
        AlreadyImproved,
        InvalidTerrain
    }

    public struct Builder
    {
        public Vector2Int Coordinates;
        public int MovementPoints;
        public int MaxMovementPoints;
        public int Charges;
        public int MaxCharges;
        public Vector2Int? MoveTarget;
        public bool ImproveRequested;
        public BuilderActionResult ActionResult;
    }
}
