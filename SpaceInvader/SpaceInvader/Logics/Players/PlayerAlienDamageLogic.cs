using TypeOEngine.Typedeaf.Core.Attributes;
using SpaceInvader.Entities;
using SpaceInvader.Scenes;
using TypeOEngine.Typedeaf.Core;
using TypeOEngine.Typedeaf.Core.Interfaces;

namespace SpaceInvader.Logics.Players
{
    partial class PlayerAlienDamageLogic : Logic
    {
        [TypeOInject]
        public Player Entity { get; set; }
        public Scene Scene => Entity.Scene;

        public override void Update(double dt)
        {
            foreach(var alien in Scene.Entities.List<Alien>())
            {
                if(alien.WillBeDeleted) continue;
                if(alien.Position.X <= Entity.Position.X + Entity.Size.X && (alien.Position.X + alien.Size.X) >= Entity.Position.X &&
                    alien.Position.Y <= Entity.Position.Y + Entity.Size.Y && (alien.Position.Y + alien.Size.Y) >= Entity.Position.Y)
                {
                    alien.Remove();
                    Entity.EntityData.Health--;
                    if(Entity.EntityData.Health <= 0)
                    {
                        if(Scene is SpaceScene)
                            Scene.Scenes.SetScene<ScoreScene>();
                        else
                            Scene.Scenes.SetScene<SpaceScene>();
                    }
                }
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
