
using TypeOEngine.Typedeaf.Core.Common;

namespace SpaceInvader.Entities
{
    partial class PlayerGround : Player
    {
        // Functions
        protected override void InternalInitialize()
        {
            base.InternalInitialize();
            Drawable.Texture = GroundTexture.Texture;
            Position = new Vec2(100, Scene.Window.Size.Y * 0.8f);
        }
        
        protected override void Cleanup()
        {
            base.Cleanup();
        }

        protected override void CreateEngineExhaust()
        {
        }
        
        public override void Shoot()
        {
            var bullet = Scene.Entities.Create<Bullet>();
            bullet.EntityData.Speed += EntityData.Speed;
            bullet.Position = new Vec2(Position.X + Size.X / 2 - 2, Position.Y);
        }
    }
}
