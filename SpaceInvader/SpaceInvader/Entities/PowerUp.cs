using TypeOEngine.Typedeaf.Core.Attributes;
using SpaceInvader.Logics.Players;
using TypeOEngine.Typedeaf.Core;
using TypeOEngine.Typedeaf.Core.Common;
using TypeOEngine.Typedeaf.Core.Engine.Contents;
using TypeOEngine.Typedeaf.Core.Interfaces;
using TypeOEngine.Typedeaf.TypeOBasic2d.Entities;
using TypeOEngine.Typedeaf.TypeOBasic2d.Entities.Drawables;

namespace SpaceInvader.Entities
{
    partial class PowerUp : Entity2d
    {
        public Scene Scene => (Scene)Parent;
        [TypeOInject]
        public Game Game { get; set; }
        public Random Random { get; set; } = new Random();

        public DrawableTexture Drawable { get; set; }
        public override Vec2 Size { get => Drawable.Size; set { } }

        public double Speed { get; set; } = 200;

        // Functions
        protected virtual void InternalInitialize()
        {
            Drawable = Drawables.Create(option: new DrawableTextureOption() { Texture = GameAssets.Texture(Game, "powerup.png") });
            Position = new Vec2(Random.Next(0, (int)(Scene.Window.Size.X - Size.X)), -Size.Y);
        }
        
        protected override void Cleanup()
        {
        }
        
        public virtual void Update(double dt)
        {
            Position = Position.TransformY(Speed * dt);

            var player = Scene.Entities.List<Player>().FirstOrDefault();

            var r1x = Position.X;
            var r1y = Position.Y;
            var r1w = Size.X;
            var r1h = Size.Y;

            var r2x = player.Position.X;
            var r2y = player.Position.Y;
            var r2w = player.Size.X;
            var r2h = player.Size.Y;

            if (r1x + r1w >= r2x &&
                r1x <= r2x + r2w &&
                r1y + r1h >= r2y &&
                r1y <= r2y + r2h)
            {
                player.PlayerPowerUpLogic.Activate();
                Remove();
            }
        }
    }
}
