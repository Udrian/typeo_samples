using TypeOEngine.Typedeaf.Core.Common;

namespace Breakout.Entities
{
    partial class PowerupWidePad : Powerup
    {
        protected override Vec2[] Shape => new[]
        {
            new Vec2(0, 0.5), new Vec2(0.25, 0.2), new Vec2(0.25, 0.4), new Vec2(0.75, 0.4), new Vec2(0.75, 0.2),
            new Vec2(1, 0.5), new Vec2(0.75, 0.8), new Vec2(0.75, 0.6), new Vec2(0.25, 0.6), new Vec2(0.25, 0.8)
        };

        public override void Pickup()
        {
            foreach(var pad in Scene.Entities.List<Pad>())
            {
                var blocks = Math.Min(pad.Blocks + 4, 20);
                var grow = (blocks - pad.Blocks) * pad.BlockSize;
                pad.Blocks = blocks;
                pad.Position = pad.Position.SetX(pad.Position.X - grow / 2.0);
            }
        }
    }
}
