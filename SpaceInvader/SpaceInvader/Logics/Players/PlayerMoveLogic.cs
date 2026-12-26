using TypeOEngine.Typedeaf.Core.Attributes;
using SpaceInvader.Data;
using SpaceInvader.Entities;
using TypeOEngine.Typedeaf.Core;
using TypeOEngine.Typedeaf.Core.Entities.Interfaces;
using TypeOEngine.Typedeaf.Core.Interfaces;
using TypeOEngine.Typedeaf.Desktop.Engine.Services;
using TypeOEngine.Typedeaf.Core.Engine.Events;

namespace SpaceInvader.Logics.Players
{
    partial class PlayerMoveLogic : Logic
    {
        [TypeOInject]
        private KeyboardInputService KeyboardInputService { get; set; }

        public Player Entity { get => (Player)Parent; }
        public IMovementData EntityData => Entity.EntityData;
        public Scene Scene => Entity.Scene;

        public double ShootTimer { get; set; } = 0;
        [TypeOProperty]
        public double ShootTime { get; set; } = 0.25;

        public override void Update(double dt)
        {
            Entity.SetEngineThrust(KeyboardInputService.IsDown("Up"));
            if(KeyboardInputService.IsDown("Left") && Entity.Position.X > 0)
            {
                Entity.Position = Entity.Position.TransformX(-EntityData.Speed * dt);
            }
            else if(KeyboardInputService.IsDown("Right") && Entity.Position.X + Entity.Size.X < Scene.Window.Size.X)
            {
                Entity.Position = Entity.Position.TransformX(EntityData.Speed * dt);
            }
            if(KeyboardInputService.IsDown("Up") && Entity.Position.Y > 0)
            {
                Entity.Position = Entity.Position.TransformY(-EntityData.Speed * dt);
            }
            else if(KeyboardInputService.IsDown("Down") && Entity.Position.Y + Entity.Size.Y < Scene.Window.Size.Y)
            {
                Entity.Position = Entity.Position.TransformY(EntityData.Speed * dt);
            }

            if(Entity.Position.X < 0) Entity.Position = Entity.Position.SetX(0);
            if(Entity.Position.X > Scene.Window.Size.X - Entity.Size.X) Entity.Position = Entity.Position.SetX(Scene.Window.Size.X - Entity.Size.X);
            if(Entity.Position.Y < 0) Entity.Position = Entity.Position.SetY(0);
            if(Entity.Position.Y > Scene.Window.Size.Y - Entity.Size.Y) Entity.Position = Entity.Position.SetY(Scene.Window.Size.Y - Entity.Size.Y);

            ShootTimer += dt;
            if(KeyboardInputService.IsDown("Shoot"))
            {
                if(ShootTimer >= ShootTime)
                {
                    ShootTimer = 0;

                    Entity.Shoot();
                    OnShoot.Emit(new TypeOEvent());
                }
            }
        }

        protected virtual void InternalInitialize()
        {
        }

        protected override void Cleanup()
        {
        }

    }
}
