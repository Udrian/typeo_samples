using TypeOEngine.Typedeaf.Core.Common;

namespace Breakout.Entities
{
    partial class PowerupFireball : Powerup
    {
        protected override Vec2[] Shape => new[]
        {
            new Vec2(0.5, 0), new Vec2(0.85, 0.45), new Vec2(0.85, 0.8), new Vec2(0.5, 1), new Vec2(0.15, 0.8), new Vec2(0.15, 0.45)
        };

        public override void Pickup()
        {
            foreach(var ball in Scene.Entities.List<Ball>())
            {
                ball.PierceTime = 6;
            }
        }
    }
}
