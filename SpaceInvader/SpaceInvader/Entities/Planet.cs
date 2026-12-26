using TypeOEngine.Typedeaf.Core.Attributes;
using SpaceInvader.Data.Entities;
using SpaceInvader.Scenes;
using TypeOEngine.Typedeaf.Core;
using TypeOEngine.Typedeaf.Core.Common;
using TypeOEngine.Typedeaf.Core.Entities.Interfaces;
using TypeOEngine.Typedeaf.Core.Interfaces;
using TypeOEngine.Typedeaf.TypeOBasic2d.Entities;

namespace SpaceInvader.Entities
{
    partial class Planet : Entity2d
    {
        public PlanetData EntityData => PlanetData;
        public SpaceScene Scene => Parent as SpaceScene;
        [TypeOInject]
        public Game Game { get; set; }

        private Random Random { get; set;} = new Random();

        // Functions
        protected virtual void InternalInitialize()
        {
            if(Scene == null)
                return;

            Position = new Vec2(Random.Next((int)(Scene.Window.Size.X - Size.X)), -Size.Y);
        }
        
        protected override void Cleanup()
        {
            base.Cleanup();
        }
        
        public virtual void Update(double dt)
        {
            Position = Position.TransformY(EntityData.Speed * dt);

            if(Scene == null)
                return;

            if(Position.X <= Scene.Player.Position.X + Scene.Player.Size.X && (Position.X + Size.X) >= Scene.Player.Position.X &&
                Position.Y <= Scene.Player.Position.Y + Scene.Player.Size.Y && (Position.Y + Size.Y) >= Scene.Player.Position.Y)
            {
                Remove();
                Scene.SpaceSpawnLogic.EntityData.PlanetSpawned = false;
                Scene.Scenes.SetScene<PlanetScene>();
            }

            if(Position.Y >= Scene.Window.Size.Y)
            {
                Remove();
                Scene.SpaceSpawnLogic.EntityData.PlanetSpawned = false;
            }
        }
    }
}
