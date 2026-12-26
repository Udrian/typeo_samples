using TypeOEngine.Typedeaf.Core.Attributes;
using SpaceInvader.Entities;
using SpaceInvader.Scenes;
using TypeOEngine.Typedeaf.Core;
using TypeOEngine.Typedeaf.Core.Common;
using TypeOEngine.Typedeaf.Core.Interfaces;

namespace SpaceInvader.Logics.Aliens
{
    partial class AlienBulletDamageLogic : Logic
    {
        public Alien Entity { get => Parent as Alien; }
        public Scene Scene => Entity.Scene;


        public override void Update(double dt)
        {
            if(Entity == null) return;
            
            foreach(var bullet in Scene.Entities.List<Bullet>())
            {
                if(bullet.WillBeDeleted) continue;

                var r1x = Entity.Position.X;
                var r1y = Entity.Position.Y;
                var r1w = Entity.Size.X;
                var r1h = Entity.Size.Y;

                var r2x = bullet.Position.X;
                var r2y = bullet.Position.Y;
                var r2w = bullet.Size.X;
                var r2h = bullet.Size.Y;

                if (r1x + r1w >= r2x &&
                    r1x <= r2x + r2w &&
                    r1y + r1h >= r2y &&
                    r1y <= r2y + r2h)
                {
                    bullet.Remove();
                    Entity.EntityData.Health--;
                    if(Entity.EntityData.Health <= 0)
                    {
                        Entity.Explode();
                        ScoreScene.Score++;
                        break;
                    }
                    ParticleEmitter.Burst(Scene, bullet.Position + bullet.Size * 0.5, 8,
                        Color.CapeHoney, new Color(0, 255, 140, 0), speed: 85, lifetime: 0.22, size: 4);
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
