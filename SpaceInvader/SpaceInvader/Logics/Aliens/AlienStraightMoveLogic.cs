using TypeOEngine.Typedeaf.Core.Attributes;
using SpaceInvader.Data;
using SpaceInvader.Entities;
using TypeOEngine.Typedeaf.Core;
using TypeOEngine.Typedeaf.Core.Entities.Interfaces;
using TypeOEngine.Typedeaf.Core.Interfaces;
using TypeOEngine.Typedeaf.TypeOBasic2d.Entities;

namespace SpaceInvader.Logics.Aliens
{
    partial class AlienStraightMoveLogic : Logic
    {
        public IMovementData EntityData => Entity.EntityData;
        [TypeOInject]
        public Alien Entity { get; set; }
        public Scene Scene => Entity.Scene;


        public override void Update(double dt)
        {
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
