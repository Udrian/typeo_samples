using TypeOEngine.Typedeaf.Core.Attributes;
using TypeOEngine.Typedeaf.Core;
using TypeOEngine.Typedeaf.Core.Common;
using TypeOEngine.Typedeaf.Core.Engine.Graphics.Interfaces;
using TypeOEngine.Typedeaf.Core.Entities;
using TypeOEngine.Typedeaf.Core.Interfaces;

namespace Particles.Entities
{
    partial class ParticleManager : Entity
    {
        public Random Random { get; set; }
        [TypeOInject]
        public Scene Scene { get ; set; }
        public bool ParticleSpawned { get; set; } = false;

        public List<GravityPoint> GravityPoints { get; set; } = new List<GravityPoint>();
        public List<RepellingPoint> RepellingPoints { get; set; } = new List<RepellingPoint>();
        public List<Particle> Particles { get; set; } = new List<Particle>();

        // Functions
        protected virtual void InternalInitialize()
        {
            Random = new Random();
        }
        
        protected override void Cleanup()
        {
            foreach(var particle in Particles)
            {
                particle.Remove();
            }
        }
        
        public virtual void Update(double dt)
        {
            GravityPoints = Scene.Entities.List<GravityPoint>();
            RepellingPoints = Scene.Entities.List<RepellingPoint>();
            Particles = Entities.List<Particle>();

            if(Particles.Count != ParticlesAmount)
                ParticleSpawned = false;
            if(!ParticleSpawned)
            {
                foreach(var particle in Particles)
                {
                    particle.Remove();
                }

                for (int i = 0; i < ParticlesAmount; i++)
                {
                    var particle = Entities.Create<Particle>();
                    particle.Position = new Vec2(Random.Next(0, Scene.Window.Size.X), Random.Next(0, Scene.Window.Size.Y));
                    //particle.Position = new Vec2(Random.Next(0, 250), Random.Next(0, 250));
                }
                ParticleSpawned = true;
            }
        }
        
        public virtual void Draw(ICanvas canvas)
        {
        }
    }
}
