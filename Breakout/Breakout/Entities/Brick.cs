using TypeOEngine.Typedeaf.Basic2d.Engine.Graphics;
using TypeOEngine.Typedeaf.Core;
using TypeOEngine.Typedeaf.Core.Common;
using TypeOEngine.Typedeaf.Core.Engine.Graphics.Interfaces;
using TypeOEngine.Typedeaf.Core.Interfaces;
using TypeOEngine.Typedeaf.TypeOBasic2d.Entities;

namespace Breakout.Entities
{
    partial class Brick : Entity2d, IHasScene
    {
        public Scene Scene { get; set; }

        public Random Random { get; set; } = new Random();

        // Functions
        protected virtual void InternalInitialize()
        {
            SizeMode = SizeMode.None;
        }
        
        protected override void Cleanup()
        {
        }
        
        public virtual void Draw(ICanvas canvas)
        {
            canvas.DrawRectangle(Position, Size, true, Color);
        }

        public void Hit()
        {
            Remove();

            (Scene as Scenes.GameScene)?.Shake(20);

            for(int i = 0; i < 30; i++)
            {
                var particle = Scene.Entities.Create<BrickParticle>();
                particle.Position = Position + new Vec2(Random.NextDouble() * Size.X, Random.NextDouble() * Size.Y);
                particle.Color = Color;
                particle.Life = particle.MaxLife = 0.4 + Random.NextDouble() * 0.5;
                var angle = Random.NextDouble() * Math.PI * 2;
                var speed = 100 + Random.NextDouble() * 300;
                particle.Velocity = new Vec2(Math.Cos(angle) * speed, Math.Sin(angle) * speed - 150);
            }

            var randSpawn = Random.NextDouble();

            if(randSpawn <= 0.25)
            {
                var spawnPosition = Position + new Vec2(Size.X / 3, 0);
                switch(Random.Next(7))
                {
                    case 0: Scene.Entities.Create<PowerupSpeedUp>().Position = spawnPosition; break;
                    case 1: Scene.Entities.Create<PowerupSpeedDown>().Position = spawnPosition; break;
                    case 2: Scene.Entities.Create<PowerupBalls>().Position = spawnPosition; break;
                    case 3: Scene.Entities.Create<PowerupWidePad>().Position = spawnPosition; break;
                    case 4: Scene.Entities.Create<PowerupShrinkPad>().Position = spawnPosition; break;
                    case 5: Scene.Entities.Create<PowerupSplit>().Position = spawnPosition; break;
                    default: Scene.Entities.Create<PowerupFireball>().Position = spawnPosition; break;
                }
            }
        }
    }
}
