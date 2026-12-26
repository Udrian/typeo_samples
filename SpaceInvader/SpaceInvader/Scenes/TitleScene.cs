using TypeOEngine.Typedeaf.Core;
using TypeOEngine.Typedeaf.Core.Attributes;
using TypeOEngine.Typedeaf.Core.Engine.Graphics.Interfaces;
using TypeOEngine.Typedeaf.Desktop.Engine.Hardwares;
using TypeOEngine.Typedeaf.Desktop.Engine.Services;

namespace SpaceInvader.Scenes
{
    partial class TitleScene : Scene
    {
        [TypeOInject]
        private Game Game { get; set; }

        [TypeOInject]
        private KeyboardInputService KeyboardInputService { get; set; }

        protected virtual void InternalInitialize() { }

        protected virtual void InternalUpdate(double dt)
        {
            if (KeyboardInputService.IsDown("Quit"))
                Game.Exit();
            else if (KeyboardInputService.IsPressed(KeyboardKey.Enter))
            {
                ScoreScene.Score = 0;
                Scenes.SetScene<SpaceScene>();
            }
        }

        protected virtual void InternalDraw(ICanvas canvas)
        {
        }

        protected override void Cleanup() { }
        public override void OnEnter(Scene from) { }
        public override void OnExit(Scene to) { }
    }
}
