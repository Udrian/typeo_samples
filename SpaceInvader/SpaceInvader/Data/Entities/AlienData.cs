using TypeOEngine.Typedeaf.Core.Attributes;
using TypeOEngine.Typedeaf.Core.Entities;

namespace SpaceInvader.Data.Entities
{
    partial class AlienData : EntityData, IMovementData
    {
        [TypeOProperty]
        public double Speed { get; set; }
        [TypeOProperty]
        public int Health { get; set; }

        protected virtual void InternalInitialize() { }
    }
}
