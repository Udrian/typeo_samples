using TypeOEngine.Typedeaf.Core.Attributes;
using TypeOEngine.Typedeaf.Basic2d.Engine.Graphics;
using TypeOEngine.Typedeaf.Core;
using TypeOEngine.Typedeaf.Core.Common;
using TypeOEngine.Typedeaf.Core.Engine.Graphics.Interfaces;
using TypeOEngine.Typedeaf.Core.Interfaces;
using TypeOEngine.Typedeaf.Desktop.Engine.Services;
using TypeOEngine.Typedeaf.TypeOBasic2d.Entities;

namespace Breakout.Entities
{
    partial class Pad : Entity2d
    {
        [TypeOInject]
        public Scene Scene { get; set; }
        [TypeOInject]
        public Game Game { get; set; }
        [TypeOInject]
        public KeyboardInputService KeyboardInputService { get; set; }

        public int Blocks { get { return (int)(Size.X / BlockSize); } set { Size = new Vec2(value * BlockSize, BlockSize); } }

        // Functions
        protected virtual void InternalInitialize()
        {
            SizeMode = SizeMode.None;
            Blocks = 10;
            Position = new Vec2((Scene.Window.Size.X - Size.X) / 2, Scene.Window.Size.Y - (Size.Y * 2));
            Speed = Scene.Window.Size.X;
        }
        
        protected override void Cleanup()
        {
        }
        
        public virtual void Update(double dt)
        {
            var ballcount = Scene.Entities.List<Ball>().Count;
            if(KeyboardInputService.IsDown("Quit") || ballcount == 0)
            {
                Game.Exit();
            }
            var previousX = Position.X;
            if (KeyboardInputService.IsDown("Left") && Position.X > 0)
            {
                Position = Position.TransformX(-Speed * dt);
            }
            else if (KeyboardInputService.IsDown("Right") && Position.X + Size.X < Scene.Window.Size.X)
            {
                Position = Position.TransformX(Speed * dt);
            }

            if(Position.X < 0) Position = Position.SetX(0);
            if(Position.X > Scene.Window.Size.X - Size.X) Position = Position.SetX(Scene.Window.Size.X - Size.X);

            foreach(var ball in Scene.Entities.List<Ball>())
            {
                var r1x = Position.X;
                var r1y = Position.Y;
                var r1w = Size.X;
                var r1h = Size.Y;

                var r2x = ball.Position.X;
                var r2y = ball.Position.Y;
                var r2w = ball.Size.X;
                var r2h = ball.Size.Y;

                if (r1x + r1w >= r2x &&
                    r1x <= r2x + r2w &&
                    r1y + r1h >= r2y &&
                    r1y <= r2y + r2h)
                {
                    if(ball.Direction.Y <= 0) continue;

                    var centerX = ball.Position.X + ball.Size.X / 2;
                    var dir = ball.Direction;
                    if(centerX < Position.X)
                    {
                        // Corner hit: send the ball back the way it came
                        dir = new Vec2(-Math.Max(Math.Abs(dir.X), 0.5), -Math.Abs(dir.Y));
                    }
                    else if(centerX > Position.X + Size.X)
                    {
                        dir = new Vec2(Math.Max(Math.Abs(dir.X), 0.5), -Math.Abs(dir.Y));
                    }
                    else
                    {
                        dir = new Vec2(dir.X, -Math.Abs(dir.Y));
                    }

                    // A moving pad adds to or reduces the angle
                    var padVelocity = dt > 0 ? (Position.X - previousX) / dt : 0;
                    dir = dir.SetX(dir.X + padVelocity / Math.Max(ball.Speed, 1) * 0.15);

                    // Keep the ball moving upwards at a minimum angle
                    dir = dir.SetY(Math.Min(dir.Y, -0.3));
                    ball.Direction = dir.Normalize();
                    ball.Speed *= 1.03;
                    (Scene as Scenes.GameScene)?.Shake(8);
                    ball.Position = ball.Position.SetY(Position.Y - ball.Size.Y - 1);
                    SoundBounce.Play();
                }
            }

            foreach(var entity in Scene.Entities.ListAll())
            {
                if(!(entity is Powerup)) continue;
                var powerup = entity as Powerup;

                var r1x = Position.X;
                var r1y = Position.Y;
                var r1w = Size.X;
                var r1h = Size.Y;

                var r2x = powerup.Position.X;
                var r2y = powerup.Position.Y;
                var r2w = powerup.Size.X;
                var r2h = powerup.Size.Y;

                if (r1x + r1w >= r2x &&
                    r1x <= r2x + r2w &&
                    r1y + r1h >= r2y &&
                    r1y <= r2y + r2h)
                {
                    SoundPowerup.Play();
                    powerup.Pickup();
                    powerup.Remove();
                }
            }
        }
        
        public virtual void Draw(ICanvas canvas)
        {
            canvas.DrawRectangle(Position, Size, true, Color.CapeHoney);
        }
    }
}
