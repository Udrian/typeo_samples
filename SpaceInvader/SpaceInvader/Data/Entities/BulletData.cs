using TypeOEngine.Typedeaf.Core.Attributes;
using TypeOEngine.Typedeaf.Core.Entities;

namespace SpaceInvader.Data.Entities
{
    partial class BulletData : EntityData, IMovementData
    {
        [TypeOProperty]
        public double Speed { get; set; } = 500;

        protected virtual void InternalInitialize() { }
    }
}
