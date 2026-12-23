using TypeOEngine.Typedeaf.Core.Attributes;
using SpaceInvader.Data;
using SpaceInvader.Entities;
using System;
using TypeOEngine.Typedeaf.Core;
using TypeOEngine.Typedeaf.Core.Common;
using TypeOEngine.Typedeaf.Core.Entities.Interfaces;
using TypeOEngine.Typedeaf.Core.Interfaces;
using TypeOEngine.Typedeaf.TypeOBasic2d.Entities;

namespace SpaceInvader.Logics.Aliens
{
    partial class AlienSwayLogic : Logic
    {
        public IMovementData EntityData => Entity.EntityData;
        [TypeOInject]
        public Alien Entity { get; set; }
        public Scene Scene => Entity.Scene;

        public double SinTime { get; set; }
        public double Amplitude { get; set; }
        public double Frequency { get; set; }
        public double Phase { get; set; }

        public override void Update(double dt)
        {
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
