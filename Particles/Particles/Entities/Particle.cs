using TypeOEngine.Typedeaf.Basic2d.Engine.Graphics;
using TypeOEngine.Typedeaf.Core.Common;
using TypeOEngine.Typedeaf.Core.Engine.Graphics.Interfaces;
using TypeOEngine.Typedeaf.TypeOBasic2d.Entities;

namespace Particles.Entities
{
    partial class Particle : Entity2d
    {
        private ParticleManager ParticleManager { get; set; }

        // Functions
        protected virtual void InternalInitialize()
        {
            ParticleManager = Parent as ParticleManager;
            SizeMode = SizeMode.None;
        }
        
        protected override void Cleanup()
        {
        }
        
        public virtual void Update(double dt)
        {
            if(ParticleManager == null) return;

             for (int j = 0; j < ParticleManager.GravityPoints.Count; j++)
            {
                var normDir = Vec2.Direction(Position, ParticleManager.GravityPoints[j].Position).Normalize();
                Velocity += normDir * Speed * dt * ParticleManager.GravityPoints[j].Strength;
            }
            for (int j = 0; j < ParticleManager.RepellingPoints.Count; j++)
            {
                var normDir = Vec2.Direction(Position, ParticleManager.RepellingPoints[j].Position).Normalize();
                Velocity += normDir * -(Speed * (0.25f * ParticleManager.RepellingPoints[j].Strength) ) * dt;
            }
            
            Position += Velocity * dt;
        }
        
        public virtual void Draw(ICanvas canvas)
        {
            Color color = Color.Cyan;
            if(ParticleManager != null)
            {
                color = Color.Lerp(color, Color.DarkCyan, Velocity.LengthSquared() / 1000);
                Vec2? closestGravityPoint = null;
                foreach (var gravityPoint in ParticleManager.GravityPoints)
                {
                    if (closestGravityPoint is null)
                        closestGravityPoint = gravityPoint.Position;
                    else if (closestGravityPoint?.DistanceSquared(Position) > gravityPoint.Position.DistanceSquared(Position))
                    {
                        closestGravityPoint = gravityPoint.Position;
                    }
                }
                Vec2? closestRepellingPoint = null;
                foreach (var repellingPoint in ParticleManager.RepellingPoints)
                {
                    if (closestRepellingPoint is null)
                        closestRepellingPoint = repellingPoint.Position;
                    else if (closestRepellingPoint?.DistanceSquared(Position) > repellingPoint.Position.DistanceSquared(Position))
                    {
                        closestRepellingPoint = repellingPoint.Position;
                    }
                }
                if(closestGravityPoint != null)
                    color = Color.Lerp(Color.Red, color, Vec2.Distance(Position, closestGravityPoint.Value) / 100);
                if(closestRepellingPoint != null)
                    color = Color.Lerp(Color.Blue, color, Vec2.Distance(Position, closestRepellingPoint.Value) / 100);
            }
            canvas.DrawRectangle(Position, Size, true, color);
        }
    }
}
