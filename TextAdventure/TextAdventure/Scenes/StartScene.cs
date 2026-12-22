using TypeOEngine.Typedeaf.Core.Attributes;
using TextAdventure.Entities;
using TypeOEngine.Typedeaf.Core;
using TypeOEngine.Typedeaf.Core.Engine.Graphics.Interfaces;
using TypeOEngine.Typedeaf.Core.Interfaces;

namespace TextAdventure.Scenes
{
    partial class StartScene : Scene
    {
        private const int RoomWidth = 13;
        private const int RoomHeight = 7;
        private List<Ogre> Ogres { get; set; } = null!;
        private bool HasStarted { get; set; }
        [TypeOInject]
        public Game Game { get; set; } = null!;

        protected virtual void InternalInitialize()
        {
            Entities.Update(0);
            Player = Entities.List<Player>().Single();
            Ogres = Entities.List<Ogre>();
            if (Ogres.Count == 0 || Ogres.Count > RoomHeight - 2)
                throw new InvalidOperationException("The scene must contain between one and five ogres.");
        }

        protected virtual void InternalUpdate(double dt)
        {
        }

        protected virtual void InternalDraw(ICanvas canvas)
        {
        }

        protected override void Cleanup()
        {
        }

        public override void OnEnter(Scene from)
        {
            if (HasStarted)
                return;

            HasStarted = true;
            ResetRound();
            var message = "Defeat every ogre!";
            while (true)
            {
                DrawRoom(message);
                var input = ReadCommand();
                if (input == null || input == 'q')
                {
                    Console.WriteLine("You leave the dungeon.");
                    StopGame();
                    return;
                }

                if (input == 'f')
                    message = Attack();
                else if (input == 'w' || input == 'a' || input == 's' || input == 'd')
                    message = Move(input.Value);
                else
                {
                    message = "Use W/A/S/D to move, F to attack, or Q to quit.";
                    continue;
                }

                if (Ogres.All(ogre => !ogre.IsAlive))
                {
                    if (!RestartRound("All ogres defeated. You win!"))
                        return;
                    message = "Defeat every ogre!";
                    continue;
                }

                var hits = OgreTurn();
                if (hits > 0)
                    message += $" Ogres hit you {hits} time(s).";

                if (!Player.IsAlive)
                {
                    if (!RestartRound("The ogres defeated you. You lose!"))
                        return;
                    message = "Defeat every ogre!";
                }
            }
        }

        public override void OnExit(Scene to)
        {
        }

        private char? ReadCommand()
        {
            if (Console.IsInputRedirected)
            {
                var input = Console.Read();
                return input < 0 ? null : char.ToLowerInvariant((char)input);
            }

            return char.ToLowerInvariant(Console.ReadKey(intercept: true).KeyChar);
        }

        private void ResetRound()
        {
            Player.Reset(2, RoomHeight / 2);
            for (var i = 0; i < Ogres.Count; i++)
                Ogres[i].Reset(RoomWidth - 3, 1 + i * (RoomHeight - 3) / Math.Max(1, Ogres.Count - 1));
        }

        private bool RestartRound(string result)
        {
            DrawRoom(result, gameOver: true);
            var input = ReadCommand();
            if (input == null || input == 'q')
            {
                StopGame();
                return false;
            }

            ResetRound();
            return true;
        }

        private void DrawRoom(string message, bool gameOver = false)
        {
            if (!Console.IsOutputRedirected)
                Console.Clear();

            Console.WriteLine("THE LITTLE ASCII ROGUELITE");
            Console.WriteLine($"Health: {Player.Health}/{Player.MaxHealth}   Ogres: {Ogres.Count(ogre => ogre.IsAlive)}");
            for (var y = 0; y < RoomHeight; y++)
            {
                for (var x = 0; x < RoomWidth; x++)
                {
                    var tile = x == 0 || y == 0 || x == RoomWidth - 1 || y == RoomHeight - 1
                        ? '#'
                        : '.';
                    if (x == Player.X && y == Player.Y)
                        tile = '@';
                    else if (OgreAt(x, y) != null)
                        tile = 'M';
                    Console.Write(tile);
                }
                Console.WriteLine();
            }

            Console.WriteLine(message);
            Console.WriteLine(gameOver
                ? "Press any key to restart, or Q to quit."
                : "W/A/S/D: move  F: attack adjacent ogre  Q: quit");
        }

        private string Move(char command)
        {
            var x = Player.X;
            var y = Player.Y;
            if (command == 'w') y--;
            if (command == 'a') x--;
            if (command == 's') y++;
            if (command == 'd') x++;

            if (!IsWalkable(x, y))
                return "A wall blocks your way.";
            if (OgreAt(x, y) != null)
                return "An ogre blocks your path. Press F to attack.";

            Player.MoveTo(x, y);
            return "";
        }

        private string Attack()
        {
            var ogre = Ogres.FirstOrDefault(enemy => enemy.IsAlive && DistanceToPlayer(enemy) == 1);
            if (ogre == null)
                return "There is nothing in reach.";

            ogre.TakeDamage(1);
            return ogre.IsAlive ? "You hit an ogre." : "You defeated an ogre.";
        }

        private int OgreTurn()
        {
            var hits = 0;
            foreach (var ogre in Ogres.Where(enemy => enemy.IsAlive))
            {
                if (DistanceToPlayer(ogre) == 1)
                {
                    Player.TakeDamage(1);
                    hits++;
                    if (!Player.IsAlive)
                        break;
                    continue;
                }

                var dx = Math.Sign(Player.X - ogre.X);
                var dy = Math.Sign(Player.Y - ogre.Y);
                if (dx != 0 && CanOgreMoveTo(ogre.X + dx, ogre.Y))
                    ogre.MoveTo(ogre.X + dx, ogre.Y);
                else if (dy != 0 && CanOgreMoveTo(ogre.X, ogre.Y + dy))
                    ogre.MoveTo(ogre.X, ogre.Y + dy);
            }
            return hits;
        }

        private bool CanOgreMoveTo(int x, int y)
        {
            return IsWalkable(x, y) && (x != Player.X || y != Player.Y) && OgreAt(x, y) == null;
        }

        private Ogre? OgreAt(int x, int y)
        {
            return Ogres.FirstOrDefault(ogre => ogre.IsAlive && ogre.X == x && ogre.Y == y);
        }

        private int DistanceToPlayer(Ogre ogre)
        {
            return Math.Abs(Player.X - ogre.X) + Math.Abs(Player.Y - ogre.Y);
        }

        private bool IsWalkable(int x, int y)
        {
            return x > 0 && x < RoomWidth - 1 && y > 0 && y < RoomHeight - 1;
        }

        private void StopGame()
        {
            Game?.Exit();
        }
    }
}
