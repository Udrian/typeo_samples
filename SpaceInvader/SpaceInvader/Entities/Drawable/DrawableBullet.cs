using TypeOEngine.Typedeaf.Basic2d.Engine.Graphics;
using TypeOEngine.Typedeaf.Core.Engine.Graphics.Interfaces;
using TypeOEngine.Typedeaf.TypeOBasic2d.Entities;
using TypeOEngine.Typedeaf.TypeOBasic2d.Entities.Drawables;

namespace SpaceInvader.Entities.Drawable
{
    partial class DrawableBullet : Drawable2d
    {
        // Functions
        protected virtual void InternalInitialize()
        {
        }
        
        public override void Draw(ICanvas canvas)
        {
            canvas.DrawRectangle(Position, Size, true, Color, Parent as Entity2d);
        }
        
        protected override void Cleanup()
        {
        }
    }
}
