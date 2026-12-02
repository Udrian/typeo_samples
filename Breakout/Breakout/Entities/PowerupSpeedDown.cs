using TypeOEngine.Typedeaf.Core.Common;
using TypeOEngine.Typedeaf.Core.Engine.Graphics.Interfaces;

namespace Breakout.Entities
{
    partial class PowerupSpeedDown : Powerup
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
            base.Draw(canvas);
        }

        protected override Vec2[] Shape => new[]
        {
            new Vec2(0.5, 1), new Vec2(1, 0.5), new Vec2(0.7, 0.5), new Vec2(0.7, 0),
            new Vec2(0.3, 0), new Vec2(0.3, 0.5), new Vec2(0, 0.5)
        };

        public override void Pickup()
        {
            foreach(var ball in Scene.Entities.List<Ball>())
            {
                ball.Speed *= 0.8;
            }
        }
    }
}
