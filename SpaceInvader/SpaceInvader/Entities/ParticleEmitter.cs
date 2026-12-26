using TypeOEngine.Typedeaf.Basic2d.Engine.Graphics;
using TypeOEngine.Typedeaf.Core;
using TypeOEngine.Typedeaf.Core.Common;
using TypeOEngine.Typedeaf.Core.Engine.Graphics.Interfaces;
using TypeOEngine.Typedeaf.TypeOBasic2d.Entities;

namespace SpaceInvader.Entities
{
    partial class ParticleEmitter : Entity2d
    {
        private const int MaxParticles = 512;
        private readonly List<Particle> Particles = new();
        private double EmissionRemainder;

        public Anchor2d? FollowAnchor { get; set; }
        public int ParticleCount => Particles.Count;

        private struct Particle
        {
            public Vec2 Position;
            public Vec2 Velocity;
            public double Age;
            public double Lifetime;
            public double Size;
            public Color StartColor;
            public Color EndColor;
        }

        protected virtual void InternalInitialize()
        {
            SizeMode = SizeMode.None;
        }

        private void UpdatePosition()
        {
            if (FollowAnchor == null) return;

            if (FollowAnchor.Parent.WillBeDeleted)
            {
                FollowAnchor = null;
                Emitting = false;
                AutoRemove = true;
                return;
            }

            Position = FollowAnchor.ScreenBounds.Pos;
        }

        public void Emit(int count)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(count);
            if (!double.IsFinite(Lifetime) || Lifetime <= 0 ||
                !double.IsFinite(Speed) || Speed < 0 ||
                !double.IsFinite(ParticleSize) || ParticleSize <= 0 ||
                !double.IsFinite(Direction) ||
                !double.IsFinite(Spread) || Spread < 0 || Spread > 360)
                throw new InvalidOperationException("Particle lifetime and size must be positive; speed must be non-negative, and spread must be between 0 and 360 degrees. All particle settings must be finite.");

            UpdatePosition();
            count = Math.Min(count, MaxParticles - Particles.Count);
            for (int i = 0; i < count; i++)
            {
                var angle = (Direction + (Random.Shared.NextDouble() - 0.5) * Spread) * Math.PI / 180;
                var speed = Speed * (0.6 + Random.Shared.NextDouble() * 0.4);
                Particles.Add(new Particle
                {
                    Position = Position,
                    Velocity = new Vec2(Math.Cos(angle), Math.Sin(angle)) * speed,
                    Lifetime = Lifetime * (0.7 + Random.Shared.NextDouble() * 0.3),
                    Size = ParticleSize * (0.7 + Random.Shared.NextDouble() * 0.3),
                    StartColor = StartColor,
                    EndColor = EndColor
                });
            }
        }

        public virtual void Update(double dt)
        {
            if (!double.IsFinite(dt) || dt < 0)
                throw new ArgumentOutOfRangeException(nameof(dt));
            if (!double.IsFinite(EmissionRate) || EmissionRate < 0)
                throw new InvalidOperationException("Particle emission rate must be finite and non-negative.");

            UpdatePosition();
            for (int i = Particles.Count - 1; i >= 0; i--)
            {
                var particle = Particles[i];
                particle.Age += dt;
                if (particle.Age >= particle.Lifetime)
                {
                    Particles.RemoveAt(i);
                    continue;
                }

                particle.Position += particle.Velocity * dt;
                Particles[i] = particle;
            }

            if (Emitting)
            {
                var amount = EmissionRemainder + EmissionRate * dt;
                // Drop excess emission at capacity instead of accumulating a catch-up burst.
                Emit((int)Math.Min(MaxParticles, Math.Floor(amount)));
                EmissionRemainder = double.IsFinite(amount) ? amount % 1 : 0;
            }
            else
            {
                EmissionRemainder = 0;
            }

            if (AutoRemove && !Emitting && Particles.Count == 0)
                Remove();
        }

        public virtual void Draw(ICanvas canvas)
        {
            foreach (var particle in Particles)
            {
                var progress = particle.Age / particle.Lifetime;
                var color = Color.Lerp(particle.StartColor, particle.EndColor, progress);
                var size = new Vec2(particle.Size * (1 - progress * 0.8));
                canvas.DrawRectangle(particle.Position - size * 0.5, size, true, color);
            }
        }

        protected override void Cleanup()
        {
            Particles.Clear();
            FollowAnchor = null;
            base.Cleanup();
        }

        public static ParticleEmitter Burst(Scene scene, Vec2 position, int count, Color startColor, Color endColor,
            double speed = 150, double lifetime = 0.6, double size = 8)
        {
            var emitter = scene.Entities.Create<ParticleEmitter>();
            emitter.Position = position;
            emitter.Emitting = false;
            emitter.AutoRemove = true;
            emitter.Speed = speed;
            emitter.Lifetime = lifetime;
            emitter.ParticleSize = size;
            emitter.StartColor = startColor;
            emitter.EndColor = endColor;
            emitter.Emit(count);
            return emitter;
        }
    }
}
