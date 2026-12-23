using TypeOEngine.Typedeaf.Core.Attributes;
using TypeOEngine.Typedeaf.Core.Entities;

namespace SpaceInvader.Data.Scenes
{
    partial class PlanetSceneData : EntityData
    {
        [TypeOProperty]
        public int AlienSpawns { get; set; } = 100;
        public double AlienSpawnTimer { get; set; } = 0;
        [TypeOProperty]
        public double AlienSpawnTime { get; set; } = 0.25;

        protected virtual void InternalInitialize() { }
    }
}
