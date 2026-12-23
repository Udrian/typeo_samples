using TypeOEngine.Typedeaf.Core.Attributes;
using SpaceInvader.Logics.Aliens;
using TypeOEngine.Typedeaf.Core;
using TypeOEngine.Typedeaf.Core.Common;
using TypeOEngine.Typedeaf.Core.Engine.Contents;
using TypeOEngine.Typedeaf.Core.Entities;
using TypeOEngine.Typedeaf.Core.Interfaces;

namespace SpaceInvader.Entities.Aliens
{
    class AlienSpeeder : Stub<Alien>
    {
        [TypeOInject]
        public Game Game { get; set; }
        public Random Random { get; set; } = new Random();

        protected override void Cleanup()
        {
        }

        protected override void Initialize()
        {
        }

        protected override void InitializeEntity(Alien entity)
        {
            entity.AlienStraightMoveLogic.Pause = false;

            entity.EntityData.Speed = 1000;
            entity.EntityData.Health = 2;

            entity.Drawable.Texture = GameAssets.Texture(Game, "alien_speeder.png");

            entity.Position = new Vec2(Random.Next((int)entity.Scene.Window.Size.X) - entity.Size.X, -entity.Size.Y);
        }
    }
}
