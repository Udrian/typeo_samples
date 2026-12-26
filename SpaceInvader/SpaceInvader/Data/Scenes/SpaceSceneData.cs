using TypeOEngine.Typedeaf.Core.Entities;

namespace SpaceInvader.Data.Scenes
{
    partial class SpaceSceneData : EntityData
    {
        public double AlienSpawnTimer { get; set; } = 0;
        public double AlienSpawnFrequencyTimer { get; set; } = 0;
        public int AlienSpawns { get; set; } = 0;
        public bool AlienSpawning { get; set; } = false;
        public double AlienSpawnPhase { get; set; } = 0;

        public double AlienRunnerSpawnTimer { get; set; } = 0;
        public double AlienRunnerSpawnFrequencyTimer { get; set; } = 0;
        public int AlienRunnerSpawns { get; set; } = 0;
        public bool AlienRunnerSpawning { get; set; } = false;

        public double PlanetSpawnTimer { get; set; } = 0;
        public bool PlanetSpawned { get; set; }

        public double PowerUpSpawnTimer { get; set; } = 0;

        protected virtual void InternalInitialize() { }
    }
}
