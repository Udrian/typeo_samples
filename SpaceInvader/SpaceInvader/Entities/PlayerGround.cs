
using TypeOEngine.Typedeaf.Core.Common;
using TypeOEngine.Typedeaf.Core.Engine.Contents;

namespace SpaceInvader.Entities
{
    partial class PlayerGround : Player
    {
        // Functions
        protected override void InternalInitialize()
        {
            base.InternalInitialize();
            Drawable.Texture = GameAssets.Texture(Game, "player_ground.png");
        }
        
        protected override void Cleanup()
        {
            base.Cleanup();
        }
        
        public override void Shoot()
        {
            var bullet = Scene.Entities.Create<Bullet>();
            bullet.EntityData.Speed += EntityData.Speed;
            bullet.Position = new Vec2(Position.X + Size.X / 2 - 2, Position.Y);
        }
    }
}
