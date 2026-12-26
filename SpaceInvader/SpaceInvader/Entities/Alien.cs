using TypeOEngine.Typedeaf.Core.Attributes;
using SpaceInvader.Data.Entities;
using SpaceInvader.Logics.Aliens;
using TypeOEngine.Typedeaf.Core;
using TypeOEngine.Typedeaf.Core.Common;
using TypeOEngine.Typedeaf.Core.Entities.Interfaces;
using TypeOEngine.Typedeaf.Core.Interfaces;
using TypeOEngine.Typedeaf.TypeOBasic2d.Entities;

namespace SpaceInvader.Entities
{
    partial class Alien : Entity2d
    {
        public AlienData EntityData => AlienData;
        public Scene Scene => (Scene)Parent;

        public override Vec2 Size { get { return Drawable?.Size ?? Vec2.Zero; } set { Drawable?.Size = value; } }

        // Functions
        protected virtual void InternalInitialize()
        {
        }

        public void Explode()
        {
            if (WillBeDeleted) return;
            var bounds = ScreenBounds;
            ParticleEmitter.Burst(Scene, bounds.Pos + bounds.Size * 0.5, 40,
                Color.LightYellow, new Color(0, 255, 40, 0), size: 10);
            Remove();
        }
        
        protected override void Cleanup()
        {
            base.Cleanup();
        }
    }
}
