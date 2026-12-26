using TypeOEngine.Typedeaf.Core.Attributes;
using TypeOEngine.Typedeaf.Basic2d.Engine.Services;
using TypeOEngine.Typedeaf.Core;
using TypeOEngine.Typedeaf.Core.Common;
using TypeOEngine.Typedeaf.Desktop.Engine.Hardwares;
using TypeOEngine.Typedeaf.Desktop.Engine.Services;

namespace SpaceInvader
{
    partial class SpaceInvaderGame : Game
    {
        [TypeOInject]
        private WindowService WindowService { get; set; }
        [TypeOInject]
        private KeyboardInputService KeyboardInputService { get; set; }
        [TypeOInject]
        private BasicCamera2dService Camera { get; set; }

        // Functions
        protected void InternalInitialize()
        {
            KeyboardInputService.SetKeyAlias("Quit",  KeyboardKey.Escape);
            KeyboardInputService.SetKeyAlias("Left",  KeyboardKey.Left);
            KeyboardInputService.SetKeyAlias("Right", KeyboardKey.Right);
            KeyboardInputService.SetKeyAlias("Up",    KeyboardKey.Up);
            KeyboardInputService.SetKeyAlias("Down",  KeyboardKey.Down);
            KeyboardInputService.SetKeyAlias("Shoot", KeyboardKey.Z);

            MainWindow = WindowService.CreateWindow("Space Invader", new Vec2i(100, 30), new Vec2i(1024, 768));
            Camera.SetCanvas(Scenes.Canvas);
        }
        
        protected void InternalCleanup()
        {
            base.Cleanup();
        }
    }
}
