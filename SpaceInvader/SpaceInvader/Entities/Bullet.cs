using TypeOEngine.Typedeaf.Core.Attributes;
using SpaceInvader.Data.Entities;
using TypeOEngine.Typedeaf.Core.Common;
using TypeOEngine.Typedeaf.Core.Entities.Interfaces;
using TypeOEngine.Typedeaf.TypeOBasic2d.Entities;

namespace SpaceInvader.Entities
{
    partial class Bullet : Entity2d
    {
        public BulletData EntityData => BulletData;

        public override Vec2 Size { get { return Drawable?.Size ?? new Vec2(0, 0); } set { Drawable?.Size = value; } }
        
        // Functions
        protected virtual void InternalInitialize()
        {
        }
        
        protected override void Cleanup()
        {
            base.Cleanup();
        }
        
        public virtual void Update(double dt)
        {
            Position = new Vec2(Position.X, Position.Y - EntityData.Speed * dt);

            if(Position.Y <= -Drawable.Size.Y)
                Remove();
        }
    }
}
