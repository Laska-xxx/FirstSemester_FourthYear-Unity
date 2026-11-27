using Unity.Entities;
using UnityEngine;

namespace CircularMotion
{
    public class CircularObjectAuthoring : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 1f;
        [SerializeField] private float radius = 0.55f;

        private class CircularObjectBaker : Baker<CircularObjectAuthoring>
        {
            public override void Bake(CircularObjectAuthoring authoring)
            {
                Entity entity = GetEntity(TransformUsageFlags.Dynamic);
                AddComponent(entity, new CircularMovementComponent
                {
                    MoveSpeed = authoring.moveSpeed,
                    Radius = Mathf.Max(0f, authoring.radius)
                });
            }
        }
    }
}
