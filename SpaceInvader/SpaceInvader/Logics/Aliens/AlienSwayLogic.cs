using TypeOEngine.Typedeaf.Core.Attributes;
using SpaceInvader.Data;
using SpaceInvader.Entities;
using TypeOEngine.Typedeaf.Core;
using TypeOEngine.Typedeaf.Core.Common;

namespace SpaceInvader.Logics.Aliens
{
    partial class AlienSwayLogic : Logic
    {
        public IMovementData EntityData => Entity.EntityData;
        public Alien Entity { get => Parent as Alien; }
        public Scene Scene => Entity.Scene;

        public double SinTime { get; set; }
        public double Amplitude { get; set; }
        public double Frequency { get; set; }
        public double Phase { get; set; }

        public override void Update(double dt)
        {
            if(Entity == null) return;

            SinTime += dt;
            Entity.Position = new Vec2(Math.Sin((Frequency * SinTime) + Phase) * Amplitude + Scene.Window.Size.X / 2 - Entity.Size.X / 2, Entity.Position.Y + EntityData.Speed * dt);

            if(Entity.Position.Y >= Scene.Window.Size.Y)
                Entity.Remove();
        }

        protected override void Cleanup()
        {
        }

        protected virtual void InternalInitialize()
        {
        }

    }
}
