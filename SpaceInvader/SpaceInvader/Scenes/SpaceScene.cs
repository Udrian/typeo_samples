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
        public Font LoadedFont { get; set; }
        public Player Player { get; set; }

        // Functions
        protected virtual void InternalInitialize()
        {
            
            LoadedFont = GameAssets.Font(Game, 24);

            Entities.Create<Space>();

            Player = Entities.Create<Player>();
        }

        protected virtual void InternalUpdate(double dt)
        {
            if(KeyboardInputService.IsDown("Quit"))
            {
                Game.Exit();
            }
        }

        protected virtual void InternalDraw(ICanvas canvas)
        {
            canvas.DrawText($"Score: {ScoreScene.Score}", LoadedFont, new Vec2(15, 45), color: Color.Green);

            for(int i = 0; i < Player.EntityData.Health; i++)
            {
                canvas.DrawImage(Player.HealthTexture, new Vec2(Window.Size.X - (((Player.HealthTexture.Size.X * 0.5 + 15) * i) + 15 + Player.HealthTexture.Size.X), 25), scale: new Vec2(0.5));
            }
        }
        
        protected override void Cleanup()
        {
            Entities.Clear();
            Entities.Update(0);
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
