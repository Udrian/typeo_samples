using TypeOEngine.Typedeaf.Core.Attributes;
using TypeOEngine.Typedeaf.Basic2d.Engine.Graphics;
using TypeOEngine.Typedeaf.Core;
using TypeOEngine.Typedeaf.Core.Common;
using TypeOEngine.Typedeaf.Core.Engine.Graphics.Interfaces;
using TypeOEngine.Typedeaf.Core.Interfaces;
using TypeOEngine.Typedeaf.TypeOBasic2d.Entities;
using TypeOEngine.Typedeaf.Core.Engine.Events;

namespace Breakout.Entities
{
    partial class Brick : Entity2d
    {
        [TypeOInject]
        public Scene Scene { get; set; }

        public Random Random { get; set; } = new Random();

        private bool WasPierced = false;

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

        public void Hit(bool pierce)
        {
            Hidden = true;
            WasPierced = pierce;
            OnHit?.Emit(new TypeOEvent());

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

            Sound.OnComplete.Subscribe((TypeOEvent e) => Remove());
        }
    
        // Condition: OnBoom
        // TypeD method: ["condition","$condition-1df7e8c815b2424fadb4c4625152e562",""]
        private bool Condition_OnBoom()
        {
            return WasPierced;
        }

        // Condition: OnNormal
        // TypeD method: ["condition","$condition-e3580b7b2ff44109b05a242a2ac3418f",""]
        private bool Condition_OnNormal()
        {
            return !WasPierced;
        }
    
        partial void On_0eb0cf9cb0a942a4b0b60215557d4993_OnComplete_Self(global::TypeOEngine.Typedeaf.Core.Engine.Events.TypeOEvent e)
        {
        }
    }
}
