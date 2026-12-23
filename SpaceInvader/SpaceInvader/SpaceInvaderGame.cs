using TypeOEngine.Typedeaf.Core.Attributes;
using TypeOEngine.Typedeaf.Basic2d.Engine.Services;
using TypeOEngine.Typedeaf.Core;
using TypeOEngine.Typedeaf.Core.Common;
using TypeOEngine.Typedeaf.Core.Engine.Contents;
using TypeOEngine.Typedeaf.Desktop.Engine.Hardwares;
using TypeOEngine.Typedeaf.Desktop.Engine.Services;
using SpaceInvader.Scenes;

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

        public Texture ShipTexture { get; private set; }
        public Texture PlayerGroundTexture { get; private set; }
        public Texture AlienTexture { get; private set; }
        public Texture AlienGroundTexture { get; private set; }
        public Texture AlienSpeederTexture { get; private set; }
        public Texture PlanetTexture { get; private set; }
        public Texture PowerUpTexture { get; private set; }
        public Font SpaceFont { get; private set; }
        public Font PlanetFont { get; private set; }
        public Font ScoreFont { get; private set; }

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

            ShipTexture = LoadAsset<Texture>("ship.png");
            PlayerGroundTexture = LoadAsset<Texture>("player_ground.png");
            AlienTexture = LoadAsset<Texture>("alien.png");
            AlienGroundTexture = LoadAsset<Texture>("alien_ground.png");
            AlienSpeederTexture = LoadAsset<Texture>("alien_speeder.png");
            PlanetTexture = LoadAsset<Texture>("planet.png");
            PowerUpTexture = LoadAsset<Texture>("powerup.png");
            SpaceFont = LoadAsset<Font>("Awesome.ttf");
            SpaceFont.FontSize = 24;
            PlanetFont = LoadAsset<Font>("Awesome.ttf");
            PlanetFont.FontSize = 48;
            ScoreFont = LoadAsset<Font>("Awesome.ttf");
            ScoreFont.FontSize = 54;

            Scenes.SetScene<SpaceScene>();
        }

        private T LoadAsset<T>(string path) where T : Content
        {
            return ContentLoader.LoadContent<T>(path)
                ?? throw new InvalidOperationException($"Could not load content '{path}'.");
        }
        
        protected void InternalCleanup()
        {
            base.Cleanup();
        }
    }

    static class GameAssets
    {
        public static Texture Texture(Game game, string path)
        {
            if (game is SpaceInvaderGame spaceGame)
                return path switch
                {
                    "ship.png" => spaceGame.ShipTexture,
                    "player_ground.png" => spaceGame.PlayerGroundTexture,
                    "alien.png" => spaceGame.AlienTexture,
                    "alien_ground.png" => spaceGame.AlienGroundTexture,
                    "alien_speeder.png" => spaceGame.AlienSpeederTexture,
                    "planet.png" => spaceGame.PlanetTexture,
                    "powerup.png" => spaceGame.PowerUpTexture,
                    _ => throw new ArgumentException($"Unknown texture '{path}'.", nameof(path))
                };

            return game.ContentLoader.LoadContent<Texture>(path)
                ?? throw new InvalidOperationException($"Could not load content '{path}'.");
        }

        public static Font Font(Game game, int size)
        {
            if (game is SpaceInvaderGame spaceGame)
                return size switch
                {
                    24 => spaceGame.SpaceFont,
                    48 => spaceGame.PlanetFont,
                    54 => spaceGame.ScoreFont,
                    _ => throw new ArgumentOutOfRangeException(nameof(size))
                };

            var font = game.ContentLoader.LoadContent<Font>("Awesome.ttf")
                ?? throw new InvalidOperationException("Could not load content 'Awesome.ttf'.");
            font.FontSize = size;
            return font;
        }
    }
}
