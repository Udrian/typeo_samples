using TypeOEngine.Typedeaf.Basic2d.Engine.Graphics;
using TypeOEngine.Typedeaf.Core.Common;
using TypeOEngine.Typedeaf.Core.Engine.Graphics.Interfaces;

namespace Breakout.Entities
{
    partial class PowerupBalls : Powerup
    {
        // Functions
        protected override void InternalInitialize()
        {
            base.InternalInitialize();
        }
        
        protected override void Cleanup()
        {
            base.Cleanup();
        }
        
        public override void Update(double dt)
        {
            base.Update(dt);
        }
        
        public override void Draw(ICanvas canvas)
        {
            // A single ball to show that one more ball is coming
            var bounds = new Rectangle(Position + Size * 0.1, Size * 0.8);
            canvas.DrawCircle(bounds, true, Color);
            canvas.DrawCircle(bounds, false, Color.White);
        }

        public override void Pickup()
        {
            var ball = Scene.Entities.Create<Ball>();
            ball.Position = Position;
            ball.Direction = new Vec2(0, -1);
        }
    }
}
