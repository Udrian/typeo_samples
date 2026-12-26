using TypeOEngine.Typedeaf.Core.Entities;

namespace SpaceInvader.Data.Scenes
{
    partial class PlanetSceneData : EntityData
    {
        public double AlienSpawnTimer { get; set; } = 0;

        protected virtual void InternalInitialize() { }
    }
}
