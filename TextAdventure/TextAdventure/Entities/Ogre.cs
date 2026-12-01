using TypeOEngine.Typedeaf.Core.Engine.Graphics.Interfaces;
using TypeOEngine.Typedeaf.Core.Entities;

namespace TextAdventure.Entities
{
    partial class Ogre : Entity
    {
        public int X { get; private set; }
        public int Y { get; private set; }
        public int Health { get; private set; }
        public bool IsAlive { get { return Health > 0; } }

        // Functions
        protected virtual void InternalInitialize()
        {
        }
        
        protected override void Cleanup()
        {
        }
        
        public virtual void Update(double dt)
        {
        }
        
        public virtual void Draw(ICanvas canvas)
        {
        }

        public void Reset(int x, int y)
        {
            X = x;
            Y = y;
            Health = 3;
        }

        public void MoveTo(int x, int y)
        {
            X = x;
            Y = y;
        }

        public void TakeDamage(int amount)
        {
            Health = Math.Max(0, Health - amount);
        }
    }
}
