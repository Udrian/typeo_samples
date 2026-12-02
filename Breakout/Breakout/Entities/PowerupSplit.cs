using TypeOEngine.Typedeaf.Basic2d.Engine.Graphics;
using TypeOEngine.Typedeaf.Core.Common;
using TypeOEngine.Typedeaf.Core.Engine.Graphics.Interfaces;

namespace Breakout.Entities
{
    partial class PowerupSplit : Powerup
    {
        public override void Draw(ICanvas canvas)
        {
            // Three balls in a triangle to show that the ball is split in three
            var d = Size.X * 0.5;
            var offsets = new[] { new Vec2(Size.X * 0.25, 0), new Vec2(0, Size.Y * 0.5), new Vec2(Size.X * 0.5, Size.Y * 0.5) };
            foreach(var offset in offsets)
            {
                var bounds = new Rectangle(Position + offset, new Vec2(d, d));
                canvas.DrawCircle(bounds, true, Color);
                canvas.DrawCircle(bounds, false, Color.White);
            }
        }

        public override void Pickup()
        {
            const double spread = 0.4;
            foreach(var ball in Scene.Entities.List<Ball>().ToList())
            {
                foreach(var angle in new[] { -spread, spread })
                {
                    var split = Scene.Entities.Create<Ball>();
                    split.Position = ball.Position;
                    split.Speed = ball.Speed;
                    split.PierceTime = ball.PierceTime;
                    split.Direction = ball.Direction.Rotate(angle);
                }
            }
        }
    }
}
