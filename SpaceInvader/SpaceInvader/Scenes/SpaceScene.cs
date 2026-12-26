using TypeOEngine.Typedeaf.Core.Attributes;
using SpaceInvader.Entities;
using TypeOEngine.Typedeaf.Basic2d.Engine.Graphics;
using TypeOEngine.Typedeaf.Core;
using TypeOEngine.Typedeaf.Core.Common;
using TypeOEngine.Typedeaf.Core.Engine.Contents;
using TypeOEngine.Typedeaf.Core.Engine.Graphics.Interfaces;
using TypeOEngine.Typedeaf.Desktop.Engine.Services;
using TypeOEngine.Typedeaf.TypeOBasic2d.Entities.Drawables;

namespace SpaceInvader.Scenes
{
    partial class SpaceScene : Scene
    {
        [TypeOInject]
        public KeyboardInputService KeyboardInputService { get; set; }
        [TypeOInject]
        public Game Game { get ; set; }

        // Functions
        protected virtual void InternalInitialize()
        {
        }

        protected virtual void InternalUpdate(double dt)
        {
            if(KeyboardInputService.IsDown("Quit"))
            {
                Game.Exit();
            }

            ScoreText.Text = $"Score: {ScoreScene.Score}";
        }

        protected virtual void InternalDraw(ICanvas canvas)
        {
            for(int i = 0; i < Player.EntityData.Health; i++)
            {
                canvas.DrawImage(Player.HealthTexture, new Vec2(Window.Size.X - (((Player.HealthTexture.Size.X * 0.5 + 15) * i) + 15 + Player.HealthTexture.Size.X), 25), scale: new Vec2(0.5));
            }
        }
        
        protected override void Cleanup()
        {
            Entities.Clear();
            Entities.Update(0);
            if (GruntTexture.Texture != null)
                ContentLoader.UnloadContent(GruntTexture.Texture);
            if (SpeederTexture.Texture != null)
                ContentLoader.UnloadContent(SpeederTexture.Texture);
            GruntTexture.Texture = null;
            SpeederTexture.Texture = null;
        }
        
        public override void OnEnter(Scene from)
        {
        }
        
        public override void OnExit(Scene to)
        {
            foreach(var bullet in Entities.List<Bullet>())
            {
                bullet.Remove();
            }
        }
    }
}
