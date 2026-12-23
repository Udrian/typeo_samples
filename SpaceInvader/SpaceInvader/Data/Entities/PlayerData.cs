using TypeOEngine.Typedeaf.Core.Attributes;
using TypeOEngine.Typedeaf.Core.Entities;

namespace SpaceInvader.Data.Entities
{
    partial class PlayerData : EntityData, IMovementData
    {
        [TypeOProperty]
        public double Speed { get; set; } = 500;
        [TypeOProperty]
        public int Health { get; set; } = 3;

        protected virtual void InternalInitialize() { }
    }
}
