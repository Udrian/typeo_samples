using TypeOEngine.Typedeaf.Core.Attributes;
using SpaceInvader.Data;
using SpaceInvader.Entities;
using TypeOEngine.Typedeaf.Basic2d.Engine;
using TypeOEngine.Typedeaf.Core;
using TypeOEngine.Typedeaf.Core.Common;
using TypeOEngine.Typedeaf.Core.Entities.Interfaces;
using TypeOEngine.Typedeaf.Core.Interfaces;
using TypeOEngine.Typedeaf.Desktop.Engine.Services;
using TypeOEngine.Typedeaf.Core.Engine.Events;

namespace SpaceInvader.Logics.Players
{
    partial class PlayerPowerUpLogic : Logic
    {
        [TypeOInject]
        private KeyboardInputService KeyboardInputService { get; set; }
        public IMovementData EntityData => Entity.EntityData;
        public Player Entity { get => (Player)Parent; }
        public Scene Scene => Entity.Scene;

        private readonly List<(double ShootTimer, double PowerUpTimer)> ActivePowerUps = new();

        [TypeOProperty]
        public double ShootTime { get; set; } = 0.1;

        [TypeOProperty]
        public double PowerUpTime { get; set; } = 10;

        public void Activate()
        {
            ActivePowerUps.Add((0, 0));
            Pause = false;
        }

        public override void Update(double dt)
        {
            for (var index = 0; index < ActivePowerUps.Count;)
            {
                var timers = ActivePowerUps[index];
                timers.ShootTimer += dt;
                if(KeyboardInputService.IsDown("Shoot") && timers.ShootTimer >= ShootTime)
                {
                    timers.ShootTimer = 0;
                    OnShoot.Emit(new TypeOEvent());
                    Scene.Entities.Create<Bullet>(new Vec2(Entity.Position.X + Entity.Size.X / 2 - 2, Entity.Position.Y)).EntityData.Speed += EntityData.Speed;
                }

                timers.PowerUpTimer += dt;
                if (timers.PowerUpTimer >= PowerUpTime)
                    ActivePowerUps.RemoveAt(index);
                else
                    ActivePowerUps[index++] = timers;
            }
            Pause = ActivePowerUps.Count == 0;
        }

        protected virtual void InternalInitialize()
        {
        }

        protected override void Cleanup()
        {
        }
    }
}
