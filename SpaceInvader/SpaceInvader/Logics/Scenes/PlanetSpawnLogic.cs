using TypeOEngine.Typedeaf.Core.Attributes;
using SpaceInvader.Data.Scenes;
using SpaceInvader.Entities;
using SpaceInvader.Entities.Aliens;
using SpaceInvader.Scenes;
using TypeOEngine.Typedeaf.Core;
using TypeOEngine.Typedeaf.Core.Entities;

namespace SpaceInvader.Logics.Scenes
{
    partial class PlanetSpawnLogic : Logic
    {
        public PlanetSceneData EntityData { get => Scene?.PlanetSceneData; }
        public PlanetScene Scene => ((Entity)Parent)?.Parent as PlanetScene;

        public override void Update(double dt)
        {
            if(Scene == null)
                return;

            if(EntityData.AlienSpawns > 0)
            {
                EntityData.AlienSpawnTimer += dt;
                if(EntityData.AlienSpawnTimer >= EntityData.AlienSpawnTime)
                {
                    EntityData.AlienSpawnTimer -= EntityData.AlienSpawnTime;
                    Scene.Entities.CreateFromStub<AlienRunner>();
                    EntityData.AlienSpawns--;
                }
            }
            if(EntityData.AlienSpawns == 0 && Scene.Entities.List<Alien>().Count == 0)
            {
                Scene.Scenes.SetScene<SpaceScene>();
            }
        }

        protected override void Cleanup()
        {
        }

        protected virtual void InternalInitialize()
        {
        }

    }
}
