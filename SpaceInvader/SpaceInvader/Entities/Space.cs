using TypeOEngine.Typedeaf.Core.Attributes;
using SpaceInvader.Data.Entities;
using TypeOEngine.Typedeaf.Basic2d.Engine.Graphics;
using TypeOEngine.Typedeaf.Core;
using TypeOEngine.Typedeaf.Core.Common;
using TypeOEngine.Typedeaf.Core.Engine.Graphics.Interfaces;
using TypeOEngine.Typedeaf.Core.Entities.Interfaces;
using TypeOEngine.Typedeaf.Core.Interfaces;
using TypeOEngine.Typedeaf.TypeOBasic2d.Entities;

namespace SpaceInvader.Entities
{
    partial class Space : Entity2d
    {
        public SpaceData EntityData => SpaceData;
        public Scene Scene => (Scene)Parent;
        [TypeOInject]
        public Game Game { get; set; }
        public Random Random { get; set; } = new Random();
        private List<Vec2> Stars { get; set; }
        
        // Functions
        protected virtual void InternalInitialize()
        {
            Stars = new List<Vec2>();
            for(int i = 0; i < EntityData.NumberOfStars; i++)
            {
                Stars.Add(new Vec2(Random.Next((int)Scene.Window.Size.X), Random.Next(-(int)Scene.Window.Size.Y, (int)Scene.Window.Size.Y)));
            }
        }
        
        protected override void Cleanup()
        {
            base.Cleanup();
        }
        
        public virtual void Update(double dt)
        {
            for(int i = 0; i < Stars.Count; i++)
            {
                var star = Stars[i];
                star.Y += EntityData.Speed * dt;
                if(star.Y > Scene.Window.Size.Y)
                    star = new Vec2(Random.Next((int)Scene.Window.Size.X), Random.Next(-(int)Scene.Window.Size.Y, 0));

                Stars[i] = star;
            }
        }
        
        public virtual void Draw(ICanvas canvas)
        {
            foreach(var star in Stars)
            {
                var pulse = (Random.NextDouble() <= 0.0001);
                if(pulse)
                {
                    canvas.DrawRectangle(star - new Vec2(2, 2), new Vec2(4, 4), true, Color.White);
                }
                else
                {
                    canvas.DrawPixel(star, Color.LightYellow);
                }
            }
        }
    }
}
