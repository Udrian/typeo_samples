using Breakout.Entities;
using TypeOEngine.Typedeaf.Core;
using TypeOEngine.Typedeaf.Core.Common;
using TypeOEngine.Typedeaf.Core.Engine.Graphics.Interfaces;

namespace Breakout.Scenes
{
    partial class GameScene : Scene
    {
        public Random Random { get; set; } = new Random();
        
        // Functions
        protected virtual void InternalInitialize()
        {
            Entities.Create<Pad>();
            var ball = Entities.Create<Ball>();
            ball.Position = (Window.Size - ball.Size) / 2;
            ball.Direction = new Vec2(0, 1);

            for (int x = 1; x < 16; x++)
            {
                for (int y = 1; y < 14; y++)
                {
                    CreateBrick(new Vec2(x, y), new Color(Random.NextDouble(), Random.NextDouble(), Random.NextDouble()));
                }
            }
        }

        protected virtual void InternalUpdate(double dt)
        {
            if(Canvas == null) return;

            if(ShakeIntensity > 0.1)
            {
                Canvas.WorldTranslation = new Vec3((Random.NextDouble() * 2 - 1) * ShakeIntensity, (Random.NextDouble() * 2 - 1) * ShakeIntensity, 0);
                ShakeIntensity -= ShakeDecay * dt;
            }
            else
            {
                ShakeIntensity = 0;
                Canvas.WorldTranslation = Vec3.Zero;
            }
        }

        /// <summary>Shakes the camera, keeping the strongest shake that is currently active.</summary>
        public void Shake(double intensity)
        {
            ShakeIntensity = Math.Max(ShakeIntensity, intensity);
        }

        protected virtual void InternalDraw(ICanvas canvas)
        {
        }
        
        protected override void Cleanup()
        {
        }

        public void CreateBrick(Vec2 pos, Color color)
        {
            var brick = Entities.Create<Brick>();
            brick.Position = new Vec2(brick.Size * pos);
            brick.Color = color;
        }
        
        public override void OnEnter(Scene from)
        {
        }
        
        public override void OnExit(Scene to)
        {
        }
    }
}
