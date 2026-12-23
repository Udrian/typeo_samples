using TypeOEngine.Typedeaf.Core.Attributes;
using SpaceInvader.Logics.Aliens;
using TypeOEngine.Typedeaf.Core;
using TypeOEngine.Typedeaf.Core.Common;
using TypeOEngine.Typedeaf.Core.Engine.Contents;
using TypeOEngine.Typedeaf.Core.Entities;
using TypeOEngine.Typedeaf.Core.Interfaces;

namespace SpaceInvader.Entities.Aliens
{
    class AlienGrunt : Stub<Alien>
    {
        [TypeOInject]
        public Game Game { get; set; }

        protected override void Cleanup()
        {
        }

        protected override void Initialize()
        {
        }


        protected override void InitializeEntity(Alien entity)
        {
            var alienSwayLogic = entity.AlienSwayLogic;
            alienSwayLogic.Pause = false;

            alienSwayLogic.SinTime = 0;
            alienSwayLogic.Amplitude = (entity.Scene.Window.Size.X / 2) * 0.8;
            alienSwayLogic.Frequency = 1;
            alienSwayLogic.Phase = 0;

            entity.EntityData.Speed = 100;
            entity.EntityData.Health = 5;

            entity.Drawable.Texture = GameAssets.Texture(Game, "alien.png");

            entity.Position = new Vec2(entity.Scene.Window.Size.X / 2, -entity.Size.Y);
        }
    }
}
