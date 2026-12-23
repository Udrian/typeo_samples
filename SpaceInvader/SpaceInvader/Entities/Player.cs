using TypeOEngine.Typedeaf.Core.Attributes;
using SpaceInvader.Data.Entities;
using SpaceInvader.Logics.Players;
using TypeOEngine.Typedeaf.Core;
using TypeOEngine.Typedeaf.Core.Common;
using TypeOEngine.Typedeaf.Core.Engine.Contents;
using TypeOEngine.Typedeaf.Core.Entities.Interfaces;
using TypeOEngine.Typedeaf.Core.Interfaces;
using TypeOEngine.Typedeaf.TypeOBasic2d.Entities;
using TypeOEngine.Typedeaf.TypeOBasic2d.Entities.Drawables;

namespace SpaceInvader.Entities
{
    partial class Player : Entity2d
    {
        public Scene Scene => (Scene)Parent;
        [TypeOInject]
        public Game Game { get; set; }
        public PlayerData EntityData => PlayerData;

        public DrawableTexture Drawable { get; set; }
        public Texture HealthTexture { get; set; }
        
        public Anchor2d LeftGunAnchor;
        public Anchor2d RightGunAnchor;

        public override Vec2 Size { get => Drawable.Size; set { } }
        // Functions
        protected virtual void InternalInitialize()
        {   
            Drawable = Drawables.Create<DrawableTexture>();
            Drawable.Texture = GameAssets.Texture(Game, "ship.png");
            HealthTexture = Drawable.Texture;

            Position = new Vec2(100, Scene.Window.Size.Y * 0.8f);

            LeftGunAnchor = CreateAnchor(new Vec2(25, 32), Orientation2d.UpperLeft);
            RightGunAnchor = CreateAnchor(new Vec2(35, 32), Orientation2d.UpperRight);
        }
        
        protected override void Cleanup()
        {
            HealthTexture = null;
            base.Cleanup();
        }

        public virtual void Shoot()
        {
            var bullet1 = Scene.Entities.Create<Bullet>();
            bullet1.Position = LeftGunAnchor.ScreenBounds.Pos;
            bullet1.EntityData.Speed += EntityData.Speed;
            var bullet2 = Scene.Entities.Create<Bullet>();
            bullet2.Position = RightGunAnchor.ScreenBounds.Pos;
            bullet2.EntityData.Speed += EntityData.Speed;
        }
    }
}
