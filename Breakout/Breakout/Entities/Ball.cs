using TypeOEngine.Typedeaf.Core.Attributes;
using TypeOEngine.Typedeaf.Basic2d.Engine.Graphics;
using TypeOEngine.Typedeaf.Core;
using TypeOEngine.Typedeaf.Core.Common;
using TypeOEngine.Typedeaf.Core.Engine.Graphics.Interfaces;
using TypeOEngine.Typedeaf.Core.Interfaces;
using TypeOEngine.Typedeaf.TypeOBasic2d.Entities;

namespace Breakout.Entities
{
    partial class Ball : Entity2d
    {
        [TypeOInject]
        public Scene Scene { get; set; }
        
        // Functions
        protected virtual void InternalInitialize()
        {
            SizeMode = SizeMode.None;
            Speed = Scene.Window.Size.Y / 4;
        }
        
        protected override void Cleanup()
        {
        }
        
        public virtual void Update(double dt)
        {
            if(PierceTime > 0) PierceTime -= dt;
            Position += Direction * Speed * dt;
            if(Position.Y <= 0)
            {
                Position = Position.SetY(0);
                Direction = Direction.SetY(-Direction.Y);
            }
            if(Position.X <= 0)
            {
                Position = Position.SetX(0);
                Direction = Direction.SetX(-Direction.X);
            }
            if(Position.X >= Scene.Window.Size.X - Size.X)
            {
                Position = Position.SetX(Scene.Window.Size.X - Size.X);
                Direction = Direction.SetX(-Direction.X);
            }
            if(Position.Y >= Scene.Window.Size.Y)
            {
                Remove();
            }

            foreach(var brick in Scene.Entities.List<Brick>())
            {
                if(brick.Hidden) continue;

                var w = 0.5 * (Size.X + brick.Size.X);
                var h = 0.5 * (Size.Y + brick.Size.Y);
                var dx = (Position + Size / 2).X - (brick.Position + brick.Size / 2).X;
                var dy = (Position + Size / 2).Y - (brick.Position + brick.Size / 2).Y;

                if(Math.Abs(dx) <= w && Math.Abs(dy) <= h)
                {
                    if(PierceTime > 0)
                    {
                        brick.Hit(true);
                        continue;
                    }

                    // Reflect on the axis with the smallest overlap and push the ball out of the brick
                    var overlapX = w - Math.Abs(dx);
                    var overlapY = h - Math.Abs(dy);

                    if(overlapX < overlapY)
                    {
                        var sign = dx < 0 ? -1 : 1;
                        Direction = Direction.SetX(sign * Math.Abs(Direction.X));
                        Position = Position.SetX(Position.X + sign * overlapX);
                    }
                    else
                    {
                        var sign = dy < 0 ? -1 : 1;
                        Direction = Direction.SetY(sign * Math.Abs(Direction.Y));
                        Position = Position.SetY(Position.Y + sign * overlapY);
                    }

                    brick.Hit(false);
                    break;
                }
            }
        }
        
        public virtual void Draw(ICanvas canvas)
        {
            canvas.DrawCircle(new Rectangle(Position, Size), true, PierceTime > 0 ? Color.Orange : Color.CapeHoney);
        }
    }
}
