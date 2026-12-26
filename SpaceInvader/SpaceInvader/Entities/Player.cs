using SpaceInvader.Data.Entities;
using TypeOEngine.Typedeaf.Core;
using TypeOEngine.Typedeaf.Core.Common;
using TypeOEngine.Typedeaf.Core.Engine.Contents;
using TypeOEngine.Typedeaf.TypeOBasic2d.Entities;

namespace SpaceInvader.Entities
{
    partial class Player : Entity2d
    {
        public Scene Scene => (Scene)Parent;
        public PlayerData EntityData => PlayerData;

        public Texture HealthTexture { get; set; }
        
        public Anchor2d LeftGunAnchor;
        public Anchor2d RightGunAnchor;
        private ParticleEmitter? EngineExhaust;

        // Functions
        protected virtual void InternalInitialize()
        {   
            HealthTexture = Drawable.Texture;

            Position = new Vec2(100, Scene.Window.Size.Y * 0.8f);

            LeftGunAnchor = CreateAnchor(new Vec2(25, 32), Orientation2d.UpperLeft);
            RightGunAnchor = CreateAnchor(new Vec2(35, 32), Orientation2d.UpperRight);
            CreateEngineExhaust();
        }

        protected virtual void CreateEngineExhaust()
        {
            EngineExhaust = Scene.Entities.Create<ParticleEmitter>();
            EngineExhaust.FollowAnchor = CreateAnchor(new Vec2(0.5, 0.94), orientationType: OrientationType.Fraction);
            EngineExhaust.Direction = 90;
            EngineExhaust.Spread = 30;
            EngineExhaust.Speed = 150;
            EngineExhaust.Lifetime = 0.32;
            EngineExhaust.ParticleSize = 12;
            EngineExhaust.EmissionRate = 160;
            EngineExhaust.Emit(12);
        }

        public void SetEngineThrust(bool accelerating)
        {
            if (EngineExhaust == null) return;
            EngineExhaust.EmissionRate = accelerating ? 260 : 160;
            EngineExhaust.Speed = accelerating ? 230 : 150;
        }
        
        protected override void Cleanup()
        {
            EngineExhaust?.Remove();
            EngineExhaust = null;
            if (HealthTexture != null)
                ContentLoader.UnloadContent(HealthTexture);
            if (GroundTexture.Texture != null)
                ContentLoader.UnloadContent(GroundTexture.Texture);
            HealthTexture = null;
            Drawable.Texture = null;
            GroundTexture.Texture = null;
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
