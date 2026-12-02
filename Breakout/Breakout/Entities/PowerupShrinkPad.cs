using TypeOEngine.Typedeaf.Basic2d.Engine.Graphics;
using TypeOEngine.Typedeaf.Core.Common;
using TypeOEngine.Typedeaf.Core.Engine.Graphics.Interfaces;

namespace Breakout.Entities
{
    partial class PowerupShrinkPad : Powerup
    {
        // Two arrows pointing at each other
        private static readonly Vec2[] LeftArrow =
        {
            new Vec2(0, 0.4), new Vec2(0.2, 0.4), new Vec2(0.2, 0.2), new Vec2(0.45, 0.5),
            new Vec2(0.2, 0.8), new Vec2(0.2, 0.6), new Vec2(0, 0.6)
        };

        public override void Draw(ICanvas canvas)
        {
            var left = LeftArrow.Select(p => p * Size).ToList();
            var right = LeftArrow.Select(p => new Vec2(1 - p.X, p.Y) * Size).ToList();
            foreach(var arrow in new[] { left, right })
            {
                canvas.DrawPolygon(Position, arrow, true, Color);
                canvas.DrawPolygon(Position, arrow, false, Color.White);
            }
        }

        public override void Pickup()
        {
            foreach(var pad in Scene.Entities.List<Pad>())
            {
                var blocks = Math.Max(pad.Blocks - 3, 3);
                var shrink = (pad.Blocks - blocks) * pad.BlockSize;
                pad.Blocks = blocks;
                pad.Position = pad.Position.SetX(pad.Position.X + shrink / 2.0);
            }
        }
    }
}
