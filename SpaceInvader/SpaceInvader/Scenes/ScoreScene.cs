using TypeOEngine.Typedeaf.Core.Attributes;
using TypeOEngine.Typedeaf.Basic2d.Engine.Graphics;
using TypeOEngine.Typedeaf.Core;
using TypeOEngine.Typedeaf.Core.Common;
using TypeOEngine.Typedeaf.Core.Engine.Contents;
using TypeOEngine.Typedeaf.Core.Engine.Graphics.Interfaces;
using TypeOEngine.Typedeaf.Desktop.Engine.Services;

namespace SpaceInvader.Scenes
{
    partial class ScoreScene : Scene
    {
        public static int Score { get; set; } = 0;
        [TypeOInject]
        public Game Game { get; set; }
        
        [TypeOInject]
        public KeyboardInputService KeyboardInputService { get; set; }
        public Font LoadedFont { get; set; }

        // Functions
        protected virtual void InternalInitialize()
        {
            LoadedFont = GameAssets.Font(Game, 54);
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
            canvas.DrawText($"Score: {Score}", LoadedFont, new Vec2(15, Window.Size.Y * 0.5 - 27), color: Color.Green);
        }
        
        protected override void Cleanup()
        {
        }
        
        public override void OnEnter(Scene from)
        {
        }
        
        public override void OnExit(Scene to)
        {
        }
    }
}
