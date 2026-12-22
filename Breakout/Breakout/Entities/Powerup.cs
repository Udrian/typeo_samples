using TypeOEngine.Typedeaf.Core.Attributes;
using TypeOEngine.Typedeaf.Basic2d.Engine.Graphics;
using TypeOEngine.Typedeaf.Core;
using TypeOEngine.Typedeaf.Core.Common;
using TypeOEngine.Typedeaf.Core.Engine.Graphics.Interfaces;
using TypeOEngine.Typedeaf.Core.Interfaces;
using TypeOEngine.Typedeaf.TypeOBasic2d.Entities;

namespace Breakout.Entities
{
    abstract partial class Powerup : Entity2d
    {
        [TypeOInject]
        public Scene Scene { get; set; }

        // Functions
        protected virtual void InternalInitialize()
        {
            SizeMode = SizeMode.None;
            Size = new Vec2(30, 30);
            Speed = Scene.Window.Size.Y / 2;
        }
        
        protected override void Cleanup()
        {
        }
        
        public virtual void Update(double dt)
        {
            Position = Position.TransformY(Speed * dt);

            if(Position.Y >= Scene.Window.Size.Y)
            {
                Remove();
            }
        }
        
        public virtual void Draw(ICanvas canvas)
        {
            var points = Shape.Select(p => p * Size).ToList();
            canvas.DrawPolygon(Position, points, true, Color);
            canvas.DrawPolygon(Position, points, false, TypeOEngine.Typedeaf.Core.Common.Color.White);
        }

        /// <summary>The outline of the powerup as points between 0 and 1 relative to its size.</summary>
        protected virtual Vec2[] Shape => new[] { new Vec2(0, 0), new Vec2(1, 0), new Vec2(1, 1), new Vec2(0, 1) };

        public abstract void Pickup();
    }
}
