using System.Globalization;
using TypeOEngine.Typedeaf.Core.Entities;

namespace SpaceInvader
{
    internal partial class HighScoreStore : EntityData
    {
        private readonly string FilePath;

        public HighScoreStore() : this(Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "TypeO", "SpaceInvader", "highscore.txt"))
        {
        }

        public HighScoreStore(string filePath)
        {
            FilePath = filePath;
        }

        public int Load()
        {
            string value;
            try
            {
                value = File.ReadAllText(FilePath);
            }
            catch (FileNotFoundException)
            {
                return 0;
            }
            catch (DirectoryNotFoundException)
            {
                return 0;
            }

            if (!int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var score) || score < 0)
                throw new FormatException($"Invalid high score in '{FilePath}'.");

            return score;
        }

        public void Save(int score)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(score);
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            File.WriteAllText(FilePath, score.ToString(CultureInfo.InvariantCulture));
        }

        protected virtual void InternalInitialize() { }
    }
}
