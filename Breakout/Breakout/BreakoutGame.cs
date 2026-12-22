using TypeOEngine.Typedeaf.Core.Attributes;
using TypeOEngine.Typedeaf.Core;
using TypeOEngine.Typedeaf.Core.Common;
using TypeOEngine.Typedeaf.Desktop.Engine.Hardwares;
using TypeOEngine.Typedeaf.Desktop.Engine.Services;

namespace Breakout
{
    partial class BreakoutGame : Game
    {
        [TypeOInject]
        public KeyboardInputService KeyboardInputService { get; set; }
        
        // Functions
        protected void InternalInitialize()
        {
            KeyboardInputService.SetKeyAlias("Quit", KeyboardKey.Escape);
                        KeyboardInputService.SetKeyAlias("Left", KeyboardKey.Left);
                        KeyboardInputService.SetKeyAlias("Right", KeyboardKey.Right);        }
        
        protected void InternalCleanup()
        {
        }
    }
}
