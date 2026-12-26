using TypeOEngine.Typedeaf.Core.Attributes;
using SpaceInvader.Data;
using SpaceInvader.Entities;
using TypeOEngine.Typedeaf.Core;

namespace SpaceInvader.Logics.Aliens
{
    partial class AlienStraightMoveLogic : Logic
    {
        public IMovementData EntityData => Entity.EntityData;
        public Alien Entity { get => Parent as Alien; }
        public Scene Scene => Entity.Scene;

        public override void Update(double dt)
        {
            if(Entity == null) return;

            Entity.Position = Entity.Position.TransformY(EntityData.Speed * dt);

            if(Entity.Position.Y >= Scene.Window.Size.Y)
            {
                Entity.Remove();
            }
        }

        protected override void Cleanup()
        {
        }

        protected virtual void InternalInitialize()
        {
        }

    }
}
