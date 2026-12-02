using TypeOEngine.Typedeaf.Basic2d.Engine.Graphics;
using TypeOEngine.Typedeaf.Core.Common;
using TypeOEngine.Typedeaf.Core.Engine.Graphics.Interfaces;
using TypeOEngine.Typedeaf.TypeOBasic2d.Entities;

namespace Breakout.Entities
{
    partial class BrickParticle : Entity2d
    {
        private const double Gravity = 900;

        // Functions
        protected virtual void InternalInitialize()
        {
            SizeMode = SizeMode.None;
        }

        protected override void Cleanup()
        {
        }

        public virtual void Update(double dt)
        {
            Velocity = new Vec2(Velocity.X, Velocity.Y + Gravity * dt);
            Position += Velocity * dt;

            Life -= dt;
            if(Life <= 0)
            {
                Remove();
            }
        }

        public virtual void Draw(ICanvas canvas)
        {
            var fade = Math.Clamp(Life / MaxLife, 0, 1);
            canvas.DrawRectangle(Position, Size * fade, true, new Color((int)(Color.A * fade), Color.R, Color.G, Color.B));
        }
    }
}
