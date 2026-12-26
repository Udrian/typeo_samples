using TypeOEngine.Typedeaf.Core;
using TypeOEngine.Typedeaf.Core.Common;
using TypeOEngine.Typedeaf.Core.Engine;
using TypeOEngine.Typedeaf.Core.Engine.Interfaces;
using TypeOEngine.Typedeaf.TypeOBasic2d.Entities;
using TypeOEngine.Typedeaf.TypeOBasic2d.Entities.Drawables;

namespace SpaceInvader.Scenes
{
    partial class MenuScreen : Entity2d
    {
        protected virtual void InternalInitialize()
        {
            UpdateLayout();
        }

        public void Update(double dt)
        {
            UpdateLayout();
        }

        private void UpdateLayout()
        {
            TypeOObject parent = Parent;
            while (parent is not Scene && parent is IHasParent child)
                parent = child.Parent;
            var scene = parent as Scene
                ?? throw new InvalidOperationException("MenuScreen must belong to a scene.");
            var size = scene.Canvas.Viewport.Size;
            var scale = Math.Max(0, Math.Min(size.X / 1024, size.Y / 768));
            Scale = new Vec2(scale);
            Position = (size - new Vec2(1024, 768) * scale) * 0.5;
        }

        protected override void Cleanup()
        {
            foreach (var text in Drawables.Get<DrawableFont>())
            {
                if (text.Font != null)
                {
                    ContentLoader.UnloadContent(text.Font);
                    text.Font = null;
                }
            }
            base.Cleanup();
        }
    }
}
