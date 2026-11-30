using Core;
using Features.Builders.Data;
using Features.Turns.Data;
using Leopotam.EcsProto;

namespace Features.Turns.Runtime
{
    public class TurnSystem : IProtoInitSystem, IProtoRunSystem
    {
        private readonly ProtoIt _builders = new ProtoIt(new[] { typeof(Builder) });
        private readonly ProtoIt _turns = new ProtoIt(new[] { typeof(TurnState) });
        private GameAspect _aspect;

        public void Init(IProtoSystems systems)
        {
            var world = systems.World();
            _aspect = (GameAspect)world.Aspect(typeof(GameAspect));
            _builders.Init(world);
            _turns.Init(world);
        }

        public void Run()
        {
            foreach (var entity in _turns)
            {
                ref var turn = ref _aspect.Turns.Get(entity);
                turn.Advanced = turn.EndRequested;
                if (!turn.EndRequested)
                    continue;

                turn.EndRequested = false;
                turn.Number++;
                RestoreBuilderResources();
            }
        }

        private void RestoreBuilderResources()
        {
            foreach (var entity in _builders)
            {
                ref var builder = ref _aspect.Builders.Get(entity);
                builder.MovementPoints = builder.MaxMovementPoints;
                if (builder.Charges < builder.MaxCharges)
                    builder.Charges++;

                builder.ActionResult = BuilderActionResult.None;
            }
        }
    }
}
