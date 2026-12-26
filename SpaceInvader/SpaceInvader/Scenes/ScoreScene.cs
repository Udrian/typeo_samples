using TypeOEngine.Typedeaf.Core.Attributes;
using TypeOEngine.Typedeaf.Core;
using TypeOEngine.Typedeaf.Core.Engine;
using TypeOEngine.Typedeaf.Core.Engine.Graphics.Interfaces;
using TypeOEngine.Typedeaf.Core.Engine.Interfaces;
using TypeOEngine.Typedeaf.Desktop.Engine.Hardwares;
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

        [TypeOInject]
        private ILogger Logger { get; set; }

        private static int HighScore;
        protected virtual void InternalInitialize() { }

        protected virtual void InternalUpdate(double dt)
        {
            if(KeyboardInputService.IsDown("Quit"))
            {
                Game.Exit();
            }
            else if (KeyboardInputService.IsPressed(KeyboardKey.Enter))
            {
                Score = 0;
                Scenes.ClearScenes();
                Scenes.SetScene<SpaceScene>();
            }
        }

        protected virtual void InternalDraw(ICanvas canvas)
        {
        }
        
        protected override void Cleanup()
        {
        }
        
        public override void OnEnter(Scene from)
        {
            SaveWarning.Hidden = true;
            try
            {
                var savedHighScore = HighScoreStore.Load();
                HighScore = Math.Max(Math.Max(HighScore, savedHighScore), Score);
                if (HighScore > savedHighScore)
                    HighScoreStore.Save(HighScore);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or FormatException)
            {
                HighScore = Math.Max(HighScore, Score);
                SaveWarning.Hidden = false;
                Logger.Log(LogLevel.Warning, $"Unable to load or save the high score: {ex.Message}");
            }
            ScoreValue.Text = Score.ToString();
            HighScoreValue.Text = HighScore.ToString();
        }
        
        public override void OnExit(Scene to)
        {
        }
    }
}
